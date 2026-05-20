using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Contracts;
using TrialTrack.Modules.Recruitment.Application.DTOs;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;


namespace TrialTrack.Modules.Recruitment.Controllers
{
	[ApiController]
	[Route("api/candidates")]
	[Authorize]
	public class CandidateController : ControllerBase
	{
		private readonly ICandidateService _service;

		public CandidateController(ICandidateService service)
		{
			_service = service;
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Recruiter")]
		public async Task<IActionResult> CreateCandidate(CreateCandidateRequest request)
		{
			if (!User.HasStudyAccess(request.StudyID))
				return Forbid();

			var id = await _service.CreateCandidate(request);
			return Ok(new { Candidate = id });
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> GetCandidates()
		{
			var scopedStudyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
			var candidates = await _service.GetCandidates(scopedStudyIds);
			return Ok(candidates);
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> GetCandidateById(int id)
		{
			try
			{
				var candidate = await _service.GetCandidateById(id);
				if (!User.HasStudyAccess(candidate.StudyId)) return Forbid();
				return Ok(candidate);
			}
			catch (Exception ex)
			{
				return NotFound(new { message = ex.Message });
			}
		}

		[HttpPut("{id}/consent")]
		[Authorize(Roles = "Admin,Recruiter")]
		public async Task<IActionResult> UpdateConsent(int id, UpdateConsentRequest request)
		{
			try
			{
				var candidate = await _service.GetCandidateById(id);
				if (!User.HasStudyAccess(candidate.StudyId)) return Forbid();
			}
			catch (Exception ex)
			{
				return NotFound(new { message = ex.Message });
			}

			await _service.UpdateConsent(id, request.ConsentToContact);
			return NoContent();
		}

		// new — enriched with StudyTitle from StudySetup
		[HttpGet("with-study")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<ActionResult<IEnumerable<CandidateStudyDto>>>
			GetCandidatesWithStudy()
		{
			var scopedStudyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
			var result = await _service.GetCandidatesWithStudyAsync(scopedStudyIds);
			return Ok(result);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Recruiter")]
		public async Task<IActionResult> UpdateCandidate(int id, UpdateCandidateRequest request)
		{
			try
			{
				var candidate = await _service.GetCandidateById(id);
				if (!User.HasStudyAccess(candidate.StudyId)) return Forbid();
				await _service.UpdateCandidate(id, request);
				return NoContent();
			}
			catch (Exception ex)
			{
				return NotFound(new { message = ex.Message });
			}
		}

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> DeleteCandidate(int id)
		{
			try
			{
				await _service.DeleteCandidate(id);
				return NoContent();
			}
			catch (Exception ex)
			{
				return NotFound(new { message = ex.Message });
			}
		}

		[HttpPatch("{id}/status")]
		[Authorize(Roles = "Admin,Recruiter,SiteCoordinator")]
		public async Task<IActionResult> UpdateStatus(int id, [FromBody] StatusUpdateRequest request)
		{
			try
			{
				var candidate = await _service.GetCandidateById(id);
				if (!User.HasStudyAccess(candidate.StudyId)) return Forbid();
				await _service.UpdateStatus(id, request.Status);
				return NoContent();
			}
			catch (Exception ex)
			{
				return NotFound(new { message = ex.Message });
			}
		}

		[HttpGet("/api/recruitment/stats")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> GetStats()
		{
			var scopedStudyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
			var stats = await _service.GetStats(scopedStudyIds);
			return Ok(stats);
		}
	}
}
