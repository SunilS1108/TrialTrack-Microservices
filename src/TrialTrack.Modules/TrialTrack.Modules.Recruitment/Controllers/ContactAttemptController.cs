using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Recruitment.Application.DTOs;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.Recruitment.Controllers
{
	[ApiController]
	[Route("api/contact-attempts")]
	[Authorize]
	public class ContactAttemptController : ControllerBase
	{
		private readonly IContactAttemptService _service;
		private readonly ICandidateService _candidateService;

		public ContactAttemptController(
			IContactAttemptService service,
			ICandidateService candidateService)
		{
			_service = service;
			_candidateService = candidateService;
		}

		[HttpPost("attempt")]
		[Authorize(Roles = "Admin,Recruiter")]
		public async Task<IActionResult> AddAttempt([FromBody] CreateContactAttemptRequest request)
		{
			// Verify caller can access the candidate's study
			try
			{
				var candidate = await _candidateService.GetCandidateById(request.CandidateID);
				if (!User.HasStudyAccess(candidate.StudyId)) return Forbid();
			}
			catch (Exception ex)
			{
				return NotFound(new { message = ex.Message });
			}

			await _service.AddAttempt(request);
			return NoContent();
		}

		[HttpGet("candidate/{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> GetAttempts(int id)
		{
			try
			{
				var candidate = await _candidateService.GetCandidateById(id);
				if (!User.HasStudyAccess(candidate.StudyId)) return Forbid();
			}
			catch (Exception ex)
			{
				return NotFound(new { message = ex.Message });
			}

			var data = await _service.GetAttempts(id);
			return Ok(data);
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> GetAll()
		{
			var scopedStudyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
			var data = await _service.GetAllAttempts(scopedStudyIds);
			return Ok(data);
		}
	}
}
