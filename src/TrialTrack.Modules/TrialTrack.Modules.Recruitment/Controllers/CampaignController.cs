using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Recruitment.Application.DTOs;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.Recruitment.Controllers
{
	[ApiController]
	[Route("api/campaigns")]
	[Authorize]
	public class CampaignController : ControllerBase
	{
		private readonly ICampaignService _service;

		public CampaignController(ICampaignService service)
		{
			_service = service;
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Recruiter")]
		public async Task<IActionResult> Create([FromBody] CreateCampaignRequest request)
		{
			try
			{
				if (!User.HasStudyAccess(request.StudyId))
					return Forbid();

				await _service.CreateCampaignAsync(request);
				return Ok(new { message = "Campaign created" });
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> Get()
		{
			var scopedStudyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
			var data = await _service.GetCampaigns(scopedStudyIds);
			return Ok(data);
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var campaign = await _service.GetCampaignByIdAsync(id);
				if (!User.HasStudyAccess(campaign.StudyId)) return Forbid();
				return Ok(campaign);
			}
			catch (Exception ex) { return NotFound(new { message = ex.Message }); }
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Recruiter")]
		public async Task<IActionResult> Update(int id, [FromBody] UpdateCampaignRequest request)
		{
			try
			{
				var campaign = await _service.GetCampaignByIdAsync(id);
				if (!User.HasStudyAccess(campaign.StudyId)) return Forbid();
				await _service.UpdateCampaignAsync(id, request);
				return NoContent();
			}
			catch (Exception ex) { return NotFound(new { message = ex.Message }); }
		}

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Delete(int id)
		{
			try { await _service.DeleteCampaignAsync(id); return NoContent(); }
			catch (Exception ex) { return NotFound(new { message = ex.Message }); }
		}


		[HttpGet("for-notifications")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager,Recruiter")]
		public async Task<ActionResult<IEnumerable<CampaignNotificationDto>>> GetForNotifications()
		{
			var campaigns = await _service.GetForNotificationsAsync();
			return Ok(campaigns);
		}
	}

}
