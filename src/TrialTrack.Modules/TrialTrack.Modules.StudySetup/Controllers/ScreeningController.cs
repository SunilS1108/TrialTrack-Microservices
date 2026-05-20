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
	[Route("api/screenings")]
	[Authorize]
	public class ScreeningController : ControllerBase
	{
		private readonly IScreeningService _service;

		public ScreeningController(IScreeningService service)
		{
			_service = service;
		}

		private IEnumerable<ScreeningDto> ApplyScope(IEnumerable<ScreeningDto> all)
		{
			if (User.SeesAllScopes()) return all;
			return all.Where(s => User.HasStudyAccess(s.StudyID) && User.HasSiteAccess(s.SiteID));
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<ScreeningDto>>> GetAll()
		{
			var result = await _service.GetAllAsync();
			return Ok(ApplyScope(result));
		}

		[HttpGet("study/{studyId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<ScreeningDto>>> GetByStudyID(int studyId)
		{
			if (!User.HasStudyAccess(studyId)) return Forbid();
			var result = await _service.GetByStudyIDAsync(studyId);
			return Ok(ApplyScope(result));
		}

		[HttpGet("site/{siteId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<ScreeningDto>>> GetBySiteID(int siteId)
		{
			if (!User.HasSiteAccess(siteId)) return Forbid();
			var result = await _service.GetBySiteIDAsync(siteId);
			return Ok(ApplyScope(result));
		}

		[HttpGet("candidate/{candidateId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<ScreeningDto>>> GetByCandidateID(int candidateId)
		{
			var result = await _service.GetByCandidateIDAsync(candidateId);
			return Ok(ApplyScope(result));
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<ScreeningDto>> GetById(int id)
		{
			var result = await _service.GetByIdAsync(id);
			if (result == null) return NotFound();
			if (!User.HasStudyAccess(result.StudyID)) return Forbid();
			if (!User.HasSiteAccess(result.SiteID)) return Forbid();
			return Ok(result);
		}

		[HttpGet("{screeningId}/with-study-site")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<ScreeningWithStudySiteDto>> GetScreeningWithStudySiteAsync(int screeningId)
		{
			if (screeningId <= 0) return BadRequest("screeningId must be positive.");

			var result = await _service.GetScreeningWithStudySiteAsync(screeningId);
			if (result == null) return NotFound($"Screening {screeningId} not found.");
			if (!User.HasStudyAccess(result.StudyID)) return Forbid();
			if (!User.HasSiteAccess(result.SiteID)) return Forbid();
			return Ok(result);
		}

		[HttpGet("{screeningId}/with-candidate")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<ScreeningWithCandidateResponseDto>> GetScreeningWithCandidateAsync(int screeningId)
		{
			if (screeningId <= 0) return BadRequest("screeningId must be positive.");

			var result = await _service.GetScreeningWithCandidateAsync(screeningId);
			if (result == null) return NotFound($"Screening {screeningId} not found.");
			if (!User.HasStudyAccess(result.StudyID)) return Forbid();
			if (!User.HasSiteAccess(result.SiteID)) return Forbid();
			return Ok(result);
		}

		[HttpGet("by-study/{studyId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<ScreeningListItemDto>>> GetScreeningListByStudyAsync(int studyId)
		{
			if (studyId <= 0) return BadRequest("studyId must be positive.");
			if (!User.HasStudyAccess(studyId)) return Forbid();

			var result = await _service.GetScreeningListByStudyAsync(studyId);
			if (User.SeesAllScopes()) return Ok(result);
			return Ok(result.Where(s => User.HasSiteAccess(s.SiteID)));
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Nurse,SiteCoordinator")]
		public async Task<ActionResult<ScreeningDto>> Create([FromBody] CreateScreeningDto dto)
		{
			if (!User.HasStudyAccess(dto.StudyID)) return Forbid();
			if (!User.HasSiteAccess(dto.SiteID)) return Forbid();

			var created = await _service.CreateAsync(dto);
			return CreatedAtAction(nameof(GetById), new { id = created.ScreeningID }, created);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Nurse,SiteCoordinator")]
		public async Task<ActionResult<ScreeningDto>> Update(int id, [FromBody] UpdateScreeningDto dto)
		{
			var existing = await _service.GetByIdAsync(id);
			if (existing == null) return NotFound();
			if (!User.HasStudyAccess(existing.StudyID)) return Forbid();
			if (!User.HasSiteAccess(existing.SiteID)) return Forbid();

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
