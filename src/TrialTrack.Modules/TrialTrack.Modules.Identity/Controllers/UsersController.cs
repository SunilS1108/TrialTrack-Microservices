using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Identity.Application.DTOs;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Infrastructure;

namespace TrialTrack.Modules.Identity.Controllers
{
	[ApiController]
	[Route("api/users")]
	[Authorize] // ← All endpoints require login by default
	[ServiceFilter(typeof(AuditReadFilter))]
	public class UsersController : ControllerBase
	{
		private readonly IUserService _userService;
		private readonly IAuditLogRepository _auditLogRepo;

		public UsersController(
			IUserService userService,
			IAuditLogRepository auditLogRepo)
		{
			_userService = userService;
			_auditLogRepo = auditLogRepo;
		}

		
		// GET api/users
		// Who can access: Admin, CRA, DataManager, Sponsor
		// Why: They need to see all users for monitoring
		
		[HttpGet]
		[Authorize(Policy = "AdminOrCRA")]
		public async Task<IActionResult> GetAll()
		{
			var users = await _userService.GetAllUsersAsync();
			return Ok(users);
		}

		
		// GET api/users/{id}
		// Who can access: Admin, CRA, or the user themselves
		// Why: View specific user profile
		
		[HttpGet("{id:int}")]
		[Authorize(Policy = "AdminOrCRA")]
		public async Task<IActionResult> GetById(int id)
		{
			// ✅ Allow user to view their own profile too
			var currentUserId = User.FindFirst("userId")?.Value;
			if (currentUserId != id.ToString()
				&& !User.IsInRole("Admin")
				&& !User.IsInRole("CRA")
				&& !User.IsInRole("DataManager"))
			{
				return Forbid();
			}

			var user = await _userService.GetUserByIdAsync(id);
			if (user == null) return NotFound();
			return Ok(user);
		}

		
		// POST api/users/register
		// Who can access: Admin only
		// Why: Only admin can create new user accounts
		// Note: AllowAnonymous removed — only Admin registers users
		
		[HttpPost("register")]
		[Authorize(Policy = "CanManageUsers")]
		public async Task<IActionResult> Register([FromBody] RegisterDto dto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var user = await _userService.RegisterUserAsync(dto);
			if (user == null)
				return BadRequest(new
				{
					message = "Registration failed. Email may already be in use."
				});

			return CreatedAtAction(nameof(GetById),
				new { id = user.Id }, user);
		}

		
		// PUT api/users/{id}
		// Who can access: Admin, or user updating their own profile
		// Why: Update name, phone or role
		
		[HttpPut("{id:int}")]
		public async Task<IActionResult> Update(
			int id, [FromBody] UpdateUserDto dto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			//  Allow user to update their own profile
			// But only Admin can change roles
			var currentUserId = User.FindFirst("userId")?.Value;
			var isAdmin = User.IsInRole("Admin");

			if (currentUserId != id.ToString() && !isAdmin)
				return Forbid();

			//  Non-admin cannot change their own role
			if (!isAdmin && dto.Role.HasValue)
				return Forbid();

			var result = await _userService.UpdateUserAsync(id, dto);
			if (!result) return NotFound();
			return NoContent();
		}

		
		// POST api/users/{id}/lock
		// Who can access: Admin only
		// Why: Only admin can lock accounts
		
		[HttpPost("{id:int}/lock")]
		[Authorize(Policy = "AdminOnly")]
		public async Task<IActionResult> Lock(int id)
		{
			var result = await _userService.LockUserAsync(id);
			if (!result) return NotFound();
			return Ok(new { message = "User locked successfully." });
		}

		
		// POST api/users/{id}/unlock
		// Who can access: Admin only
		// Why: Only admin can unlock accounts
		
		[HttpPost("{id:int}/unlock")]
		[Authorize(Policy = "AdminOnly")]
		public async Task<IActionResult> Unlock(int id)
		{
			var result = await _userService.UnlockUserAsync(id);
			if (!result) return NotFound();
			return Ok(new { message = "User unlocked successfully." });
		}

		
		// POST api/users/{id}/deactivate
		// Who can access: Admin only
		// Why: Only admin can deactivate accounts
		
		[HttpPost("{id:int}/deactivate")]
		[Authorize(Policy = "AdminOnly")]
		public async Task<IActionResult> Deactivate(int id)
		{
			var result = await _userService.DeactivateUserAsync(id);
			if (!result) return NotFound();
			return Ok(new { message = "User deactivated successfully." });
		}

		
		// GET api/users/{id}/audit-logs
		// Who can access: Admin, CRA, DataManager
		// Why: Only compliance team can view audit trails
		
		[HttpGet("{id:int}/audit-logs")]
		[Authorize(Policy = "AdminOrCRA")]
		public async Task<IActionResult> GetAuditLogs(int id)
		{
			var logs = await _auditLogRepo.GetByUserIdAsync(id);
			return Ok(logs);
		}
	}
}