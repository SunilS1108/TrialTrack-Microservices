using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.StudySetup.Controllers
{
	[ApiController]
	[Route("api/eligibility-decisions")]
	[Authorize]
	public class EligibilityDecisionController : ControllerBase
	{
		private readonly IEligibilityDecisionService _service;
		private readonly IScreeningRepository _screeningRepo;

		public EligibilityDecisionController(
			IEligibilityDecisionService service,
			IScreeningRepository screeningRepo)
		{
			_service = service;
			_screeningRepo = screeningRepo;
		}

		private async Task<IActionResult?> CheckScreeningScopeAsync(int screeningId)
		{
			var screening = await _screeningRepo.GetByIdAsync(screeningId);
			if (screening == null) return NotFound();
			if (!User.HasStudyAccess(screening.StudyID)) return Forbid();
			if (!User.HasSiteAccess(screening.SiteID)) return Forbid();
			return null;
		}

		private async Task<IEnumerable<EligibilityDecisionDto>> ApplyScopeAsync(IEnumerable<EligibilityDecisionDto> all)
		{
			if (User.SeesAllScopes()) return all;

			var list = all.ToList();
			var screeningIds = list.Select(d => d.ScreeningID).Distinct().ToList();

			var allowed = new HashSet<int>();
			foreach (var sid in screeningIds)
			{
				var s = await _screeningRepo.GetByIdAsync(sid);
				if (s != null && User.HasStudyAccess(s.StudyID) && User.HasSiteAccess(s.SiteID))
					allowed.Add(sid);
			}
			return list.Where(d => allowed.Contains(d.ScreeningID));
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<EligibilityDecisionDto>>> GetAll()
		{
			var result = await _service.GetAllAsync();
			return Ok(await ApplyScopeAsync(result));
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _service.GetByIdAsync(id);
			if (result == null) return NotFound();

			var gate = await CheckScreeningScopeAsync(result.ScreeningID);
			if (gate != null) return gate;
			return Ok(result);
		}

		[HttpGet("screening/{screeningId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByScreeningID(int screeningId)
		{
			var gate = await CheckScreeningScopeAsync(screeningId);
			if (gate != null) return gate;

			var result = await _service.GetByScreeningIDAsync(screeningId);
			if (result == null) return NotFound();
			return Ok(result);
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Investigator")]
		public async Task<IActionResult> Create([FromBody] CreateEligibilityDecisionDto dto)
		{
			var gate = await CheckScreeningScopeAsync(dto.ScreeningID);
			if (gate != null) return gate;

			var created = await _service.CreateAsync(dto);
			return CreatedAtAction(nameof(GetById), new { id = created.DecisionID }, created);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Investigator")]
		public async Task<IActionResult> Update(int id, [FromBody] UpdateEligibilityDecisionDto dto)
		{
			var existing = await _service.GetByIdAsync(id);
			if (existing == null) return NotFound();

			var gate = await CheckScreeningScopeAsync(existing.ScreeningID);
			if (gate != null) return gate;

			var updated = await _service.UpdateAsync(id, dto);
			if (updated == null) return NotFound();
			return Ok(updated);
		}

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Delete(int id)
		{
			var deleted = await _service.DeleteAsync(id);
			if (!deleted) return NotFound();
			return NoContent();
		}
	}
}
