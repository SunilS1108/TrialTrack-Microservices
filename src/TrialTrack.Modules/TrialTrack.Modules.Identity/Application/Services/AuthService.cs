using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TrialTrack.Modules.Identity.Application.DTOs;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Domain.Entities;
using TrialTrack.Modules.Identity.Infrastructure;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IConfiguration _config;
        private readonly IAuditLogRepository _auditLog;
        private readonly IdentityDbContext _identityDb;

        public AuthService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IConfiguration config,
            IAuditLogRepository auditLog,
            IdentityDbContext identityDb)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
            _auditLog = auditLog;
            _identityDb = identityDb;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return null;

            var result = await _signInManager.CheckPasswordSignInAsync(
                user, dto.Password, lockoutOnFailure: true);
            if (!result.Succeeded) return null;

            await _auditLog.CreateAsync(new AuditLog
            {
                UserID = user.Id,
                Action = "LOGIN",
                Resource = "System",
                Metadata = "Success"
            });

            var accessToken = await GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                Name = user.Name,
                Role = user.Role.ToString()
            };
        }

        public async Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken)
        {
            var user = _userManager.Users.FirstOrDefault(u =>
                u.RefreshToken == refreshToken &&
                u.RefreshTokenExpiry > DateTime.UtcNow);

            if (user == null) return null;

            var inactivityLimit = TimeSpan.FromMinutes(30);
            if (user.LastActiveAt.HasValue &&
                DateTime.UtcNow - user.LastActiveAt.Value > inactivityLimit)
            {
                user.RefreshToken = null;
                user.RefreshTokenExpiry = null;
                await _userManager.UpdateAsync(user);

                await _auditLog.CreateAsync(new AuditLog
                {
                    UserID = user.Id,
                    Action = "SESSION_EXPIRED",
                    Resource = "System",
                    Metadata = "Refresh rejected due to inactivity"
                });

                return null;
            }

            var newAccessToken = await GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            user.LastActiveAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                Name = user.Name,
                Role = user.Role.ToString()
            };
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return false;

            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _userManager.UpdateAsync(user);

            await _auditLog.CreateAsync(new AuditLog
            {
                UserID = userId,
                Action = "LOGOUT",
                Resource = "System",
                Metadata = "Success"
            });

            return true;
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return false;

            await _userManager.GeneratePasswordResetTokenAsync(user);

            await _auditLog.CreateAsync(new AuditLog
            {
                UserID = user.Id,
                Action = "FORGOT_PASSWORD",
                Resource = "System",
                Metadata = "Token generated"
            });

            return true;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == dto.UserId);
            if (user == null) return false;

            var result = await _userManager.ResetPasswordAsync(
                user, dto.Token, dto.NewPassword);

            if (result.Succeeded)
            {
                await _auditLog.CreateAsync(new AuditLog
                {
                    UserID = user.Id,
                    Action = "RESET_PASSWORD",
                    Resource = "System",
                    Metadata = "Success"
                });
            }

            return result.Succeeded;
        }

        // --- Private Helpers ---

        private async Task<string> GenerateJwtToken(AppUser user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
                new("name",           user.Name),
                new(ClaimTypes.Role,  user.Role.ToString()),
                new("role",           user.Role.ToString()),
                new("userId",         user.Id.ToString())
            };

            // Bypass roles see everything — no need to look up assignments
            var role = user.Role.ToString();
            var bypass = role is "Admin" or "CRA" or "DataManager";

            List<int> studyIds = new();
            List<int> siteIds  = new();

            if (!bypass)
            {
                var assignments = await _identityDb.UserStudySites
                    .Where(x => x.UserID == user.Id
                             && x.Status == UserStudySiteStatus.Active)
                    .ToListAsync();

                studyIds = assignments.Select(x => x.StudyID).Distinct().ToList();
                siteIds  = assignments.Select(x => x.SiteID).Distinct().ToList();
            }

            // Always add — empty lists are valid (means "user has no assignments yet")
            claims.Add(new Claim("studyIds", JsonSerializer.Serialize(studyIds)));
            claims.Add(new Claim("siteIds",  JsonSerializer.Serialize(siteIds)));

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
