using Microsoft.AspNetCore.Identity;
using TrialTrack.Modules.Identity.Application.DTOs;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Application.Mappings;
using TrialTrack.Modules.Identity.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Identity.Application.Services
{
	public class UserService : IUserService
	{
		private readonly UserManager<AppUser> _userManager;
		private readonly IUserRepository _userRepo;
		private readonly IAuditLogRepository _auditLog;

		//  
		public UserService(
			UserManager<AppUser> userManager,
			IUserRepository userRepo,
			IAuditLogRepository auditLog)
		{
			_userManager = userManager;
			_userRepo = userRepo;
			_auditLog = auditLog;
		}

		public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
		{
			var users = await _userRepo.GetAllAsync();
			return IdentityMapper.ToDtoList(users);  //  manual mapping
		}

		public async Task<UserDto?> GetUserByIdAsync(int id)
		{
			var user = await _userRepo.GetByIdAsync(id);
			return user == null ? null : IdentityMapper.ToDto(user);  //  manual mapping
		}

		public async Task<UserDto?> RegisterUserAsync(RegisterDto dto)
		{
			//  Manual mapping 
			var appUser = IdentityMapper.ToEntity(dto);

			var result = await _userManager.CreateAsync(appUser, dto.Password);
			if (!result.Succeeded) return null;

			await _userManager.AddToRoleAsync(appUser, dto.Role.ToString());

			await _auditLog.CreateAsync(new AuditLog
			{
				UserID = appUser.Id,
				Action = "REGISTER",
				Resource = "User",
				Metadata = $"Role: {dto.Role}"
			});

			return IdentityMapper.ToDto(appUser);  //  manual mapping
		}

		public async Task<bool> UpdateUserAsync(int id, UpdateUserDto dto)
		{
			var user = await _userRepo.GetByIdAsync(id);
			if (user == null) return false;

			if (dto.Name != null) user.Name = dto.Name;
			if (dto.Phone != null) user.PhoneNumber = dto.Phone;
			if (dto.Role.HasValue) user.Role = dto.Role.Value;

			user.UpdatedAt = DateTime.UtcNow;

			var result = await _userRepo.UpdateAsync(user);

			if (result)
			{
				await _auditLog.CreateAsync(new AuditLog
				{
					UserID = id,
					Action = "UPDATE",
					Resource = "User",
					Metadata = "Updated profile"
				});
			}

			return result;
		}

		public async Task<bool> LockUserAsync(int id)
		{
			var user = await _userRepo.GetByIdAsync(id);
			if (user == null) return false;

			await _userManager.SetLockoutEnabledAsync(user, true);
			await _userManager.SetLockoutEndDateAsync(
				user, DateTimeOffset.UtcNow.AddYears(100));

			user.Status = UserStatus.Locked;
			user.UpdatedAt = DateTime.UtcNow;
			await _userRepo.UpdateAsync(user);

			await _auditLog.CreateAsync(new AuditLog
			{
				UserID = id,
				Action = "LOCK",
				Resource = "User",
				Metadata = "Account locked"
			});

			return true;
		}

		public async Task<bool> UnlockUserAsync(int id)
		{
			var user = await _userRepo.GetByIdAsync(id);
			if (user == null) return false;

			await _userManager.SetLockoutEndDateAsync(user, null);
			await _userManager.ResetAccessFailedCountAsync(user);

			user.Status = UserStatus.Active;
			user.UpdatedAt = DateTime.UtcNow;
			await _userRepo.UpdateAsync(user);

			await _auditLog.CreateAsync(new AuditLog
			{
				UserID = id,
				Action = "UNLOCK",
				Resource = "User",
				Metadata = "Account unlocked"
			});

			return true;
		}

		public async Task<bool> DeactivateUserAsync(int id)
		{
			var user = await _userRepo.GetByIdAsync(id);
			if (user == null) return false;

			user.Status = UserStatus.Inactive;
			user.UpdatedAt = DateTime.UtcNow;
			var result = await _userRepo.UpdateAsync(user);

			if (result)
			{
				await _auditLog.CreateAsync(new AuditLog
				{
					UserID = id,
					Action = "DEACTIVATE",
					Resource = "User",
					Metadata = "Account deactivated"
				});
			}

			return result;
		}
	}
}