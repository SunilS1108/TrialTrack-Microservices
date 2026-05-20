using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Contracts;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.StudySetup.Controllers
{
	[ApiController]
	[Route("api/criterion-checks")]
	[Authorize]
	public class CriterionCheckController : ControllerBase
	{
		private readonly ICriterionCheckService _service;
		private readonly IScreeningRepository _screeningRepo;

		public CriterionCheckController(ICriterionCheckService service, IScreeningRepository screeningRepo)
		{
			_service = service;
			_screeningRepo = screeningRepo;
		}

		// Verify caller can access the parent Screening's StudyID + SiteID.
		// Returns null when access is allowed; otherwise an IActionResult to return.
		private async Task<IActionResult?> CheckScreeningScopeAsync(int screeningId)
		{
			var screening = await _screeningRepo.GetByIdAsync(screeningId);
			if (screening == null) return NotFound();
			if (!User.HasStudyAccess(screening.StudyID)) return Forbid();
			if (!User.HasSiteAccess(screening.SiteID)) return Forbid();
			return null;
		}

		private async Task<IEnumerable<CriterionCheckDto>> ApplyScopeAsync(IEnumerable<CriterionCheckDto> all)
		{
			if (User.SeesAllScopes()) return all;

			var list = all.ToList();
			var screeningIds = list.Select(c => c.ScreeningID).Distinct().ToList();

			var allowed = new HashSet<int>();
			foreach (var sid in screeningIds)
			{
				var s = await _screeningRepo.GetByIdAsync(sid);
				if (s != null && User.HasStudyAccess(s.StudyID) && User.HasSiteAccess(s.SiteID))
					allowed.Add(sid);
			}
			return list.Where(c => allowed.Contains(c.ScreeningID));
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<CriterionCheckDto>>> GetAll()
		{
			var result = await _service.GetAllAsync();
			return Ok(await ApplyScopeAsync(result));
		}

		[HttpGet("screening/{screeningId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByScreeningID(int screeningId)
		{
			var gate = await CheckScreeningScopeAsync(screeningId);
			if (gate != null) return gate;

			var result = await _service.GetByScreeningIDAsync(screeningId);
			return Ok(result);
		}

		[HttpGet("rule/{ruleId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<CriterionCheckDto>>> GetByRuleID(int ruleId)
		{
			var result = await _service.GetByRuleIDAsync(ruleId);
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

		[HttpGet("by-screening/{screeningId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetCriterionChecksWithRulesAsync(int screeningId)
		{
			if (screeningId <= 0) return BadRequest("screeningId must be positive.");

			var gate = await CheckScreeningScopeAsync(screeningId);
			if (gate != null) return gate;

			var result = await _service.GetCriterionChecksWithRulesAsync(screeningId);
			return Ok(result);
		}

		[HttpGet("by-check/{checkId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetCriterionCheckWithRuleAsync(int checkId)
		{
			if (checkId <= 0) return BadRequest("checkId must be positive.");

			var result = await _service.GetCriterionCheckWithRuleAsync(checkId);
			if (result == null) return NotFound($"CriterionCheck {checkId} not found.");

			var gate = await CheckScreeningScopeAsync(result.ScreeningID);
			if (gate != null) return gate;

			return Ok(result);
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Nurse,SiteCoordinator")]
		public async Task<IActionResult> Create([FromBody] CreateCriterionCheckDto dto)
		{
			var gate = await CheckScreeningScopeAsync(dto.ScreeningID);
			if (gate != null) return gate;

			var created = await _service.CreateAsync(dto);
			return CreatedAtAction(nameof(GetById), new { id = created.CheckID }, created);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Nurse,SiteCoordinator")]
		public async Task<IActionResult> Update(int id, [FromBody] UpdateCriterionCheckDto dto)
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
