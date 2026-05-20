using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using TrialTrack.Modules.Identity.Application.DTOs;
using TrialTrack.Modules.Identity.Application.Interfaces;

namespace TrialTrack.Modules.Identity.Controllers
{
	[ApiController]
	[Route("api/auth")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		 
		// POST api/auth/login
		// Who can access: Everyone (no login needed)
		// Why: Public endpoint to get token
		
		[HttpPost("login")]
		[AllowAnonymous]
		public async Task<IActionResult> Login([FromBody] LoginDto dto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var result = await _authService.LoginAsync(dto);
			if (result == null)
				return Unauthorized(new
				{
					message = "Invalid email or password."
				});

			return Ok(result);
		}

		 
		// POST api/auth/refresh
		// Who can access: Everyone with valid refresh token
		// Why: Public endpoint to renew token
		 
		[HttpPost("refresh")]
		[AllowAnonymous]
		public async Task<IActionResult> Refresh(
			[FromBody] string refreshToken)
		{
			var result = await _authService.RefreshTokenAsync(refreshToken);
			if (result == null)
				return Unauthorized(new
				{
					message = "Invalid or expired refresh token."
				});

			return Ok(result);
		}

		
		// POST api/auth/logout
		// Who can access: Any logged in user
		// Why: Every user should be able to logout
		
		[HttpPost("logout")]
		[Authorize]
		public async Task<IActionResult> Logout()
		{
			//  Read userId from JWT claim
			var userIdClaim = User.FindFirst("userId")?.Value;
			if (userIdClaim == null ||
				!int.TryParse(userIdClaim, out int userId))
				return Unauthorized();

			await _authService.LogoutAsync(userId);
			return Ok(new { message = "Logged out successfully." });
		}

		 
		// POST api/auth/forgot-password
		// Who can access: Everyone (no login needed)
		// Why: User is locked out, needs to reset
		
		[HttpPost("forgot-password")]
		[AllowAnonymous]
		public async Task<IActionResult> ForgotPassword(
			[FromBody] string email)
		{
			await _authService.ForgotPasswordAsync(email);
			return Ok(new
			{
				message = "If the email exists, a reset token has been generated."
			});
		}

		
		// POST api/auth/reset-password
		// Who can access: Everyone with valid reset token
		// Why: User needs to set new password
		
		[HttpPost("reset-password")]
		[AllowAnonymous]
		public async Task<IActionResult> ResetPassword(
			[FromBody] ResetPasswordDto dto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var result = await _authService.ResetPasswordAsync(dto);
			if (!result)
				return BadRequest(new
				{
					message = "Password reset failed. Token may be invalid or expired."
				});

			return Ok(new { message = "Password reset successfully." });
		}

		
		// GET api/auth/me
		// Who can access: Any logged in user
		// Why: Get current logged in user's details
		
		[HttpGet("me")]
		[Authorize]
		public IActionResult GetCurrentUser()
		{
			var userId = User.FindFirst("userId")?.Value;
			var email = User.FindFirst(ClaimTypes.Email)?.Value;
			var name = User.FindFirst("name")?.Value;
			var role = User.FindFirst(ClaimTypes.Role)?.Value;

			return Ok(new
			{
				userId = userId,
				email = email,
				name = name,
				role = role
			});
		}
	}
}



