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
	[Route("api/prescreen")]
	[Authorize]
	public class PreScreenController : ControllerBase
	{
		private readonly IPreScreenService _service;
		private readonly ICandidateService _candidateService;

		public PreScreenController(
			IPreScreenService service,
			ICandidateService candidateService)
		{
			_service = service;
			_candidateService = candidateService;
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Recruiter")]
		public async Task<IActionResult> AddPreScreen([FromBody] CreatePreScreenRequest request)
		{
			try
			{
				var candidate = await _candidateService.GetCandidateById(request.CandidateID);
				if (!User.HasStudyAccess(candidate.StudyId)) return Forbid();
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}

			try
			{
				await _service.AddPreScreen(request);
				return Ok(new { message = "PreScreen saved" });
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpGet("{candidateId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> Get(int candidateId)
		{
			try
			{
				var candidate = await _candidateService.GetCandidateById(candidateId);
				if (!User.HasStudyAccess(candidate.StudyId)) return Forbid();
			}
			catch (Exception ex)
			{
				return NotFound(new { message = ex.Message });
			}

			var data = await _service.GetPreScreens(candidateId);
			return Ok(data);
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> GetAll()
		{
			var scopedStudyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
			var data = await _service.GetAllPreScreens(scopedStudyIds);
			return Ok(data);
		}
	}
}
