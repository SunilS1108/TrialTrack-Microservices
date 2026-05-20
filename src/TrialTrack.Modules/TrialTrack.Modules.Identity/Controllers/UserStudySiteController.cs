using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Identity.Application.DTOs;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Infrastructure;

namespace TrialTrack.Modules.Identity.Controllers
{
	[ApiController]
	[Route("api/user-study-sites")]
	[Authorize]
	[ServiceFilter(typeof(AuditReadFilter))]
	public class UserStudySiteController : ControllerBase
	{
		private readonly IUserStudySiteService _service;

		public UserStudySiteController(IUserStudySiteService service)
		{
			_service = service;
		}

		
		// POST api/user-study-sites/assign
		// Who: Admin only
		// Why: Only admin assigns users to studies/sites
		
		[HttpPost("assign")]
		[Authorize(Policy = "AdminOnly")]
		public async Task<IActionResult> Assign([FromBody] AssignUserDto dto)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var result = await _service.AssignUserAsync(dto);
			if (result == null)
				return BadRequest(new
				{
					message = "User already assigned to this study and site."
				});

			return Ok(result);
		}

		
		// DELETE api/user-study-sites/{id}
		// Who: Admin only
		// Why: Only admin removes assignments
		
		[HttpDelete("{id:int}")]
		[Authorize(Policy = "AdminOnly")]
		public async Task<IActionResult> Remove(int id)
		{
			var result = await _service.RemoveUserAsync(id);
			if (!result) return NotFound();
			return Ok(new { message = "Assignment removed successfully." });
		}

		
		// GET api/user-study-sites/user/{userId}
		// Who: Admin, CRA, or the user themselves
		// Why: See which studies/sites a user is assigned to
		
		[HttpGet("user/{userId:int}")]
		[Authorize(Policy = "AdminOrCRA")]
		public async Task<IActionResult> GetUserAssignments(int userId)
		{
			var result = await _service.GetUserAssignmentsAsync(userId);
			return Ok(result);
		}

		
		// GET api/user-study-sites/study/{studyId}
		// Who: Admin, CRA, Sponsor
		// Why: See all users assigned to a study
		
		[HttpGet("study/{studyId:int}")]
		[Authorize(Policy = "CanViewReports")]
		public async Task<IActionResult> GetStudyUsers(int studyId)
		{
			var result = await _service.GetStudyUsersAsync(studyId);
			return Ok(result);
		}

		
		// GET api/user-study-sites/site/{siteId}
		// Who: Admin, CRA, Sponsor
		// Why: See all users assigned to a site
		
		[HttpGet("site/{siteId:int}")]
		[Authorize(Policy = "CanViewReports")]
		public async Task<IActionResult> GetSiteUsers(int siteId)
		{
			var result = await _service.GetSiteUsersAsync(siteId);
			return Ok(result);
		}

		
		// GET api/user-study-sites/check
		// Who: Any logged in user
		// Why: Check if current user has access to study+site
		
		[HttpGet("check")]
		public async Task<IActionResult> CheckAccess(
			[FromQuery] int studyId,
			[FromQuery] int siteId)
		{
			var userIdClaim = User.FindFirst("userId")?.Value;
			if (!int.TryParse(userIdClaim, out int userId))
				return Unauthorized();

			var hasAccess = await _service.HasAccessAsync(
				userId, studyId, siteId);

			return Ok(new
			{
				userId = userId,
				studyId = studyId,
				siteId = siteId,
				hasAccess = hasAccess
			});
		}
	}
}