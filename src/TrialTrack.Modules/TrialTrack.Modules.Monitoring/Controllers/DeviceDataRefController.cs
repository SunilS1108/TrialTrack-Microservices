using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using TrialTrack.Modules.Monitoring.Infrastructure.HttpClients;
using TrialTrack.SharedKernel.Auth;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class DeviceDataRefController : ControllerBase
	{
		private readonly IDeviceDataRefService _service;
		private readonly StudySetupHttpClient _studySetupClient;

		public DeviceDataRefController(
			IDeviceDataRefService service,
			StudySetupHttpClient studySetupClient)
		{
			_service = service;
			_studySetupClient = studySetupClient;
		}

		private async Task<HashSet<int>?> GetAllowedSubjectIdsAsync()
		{
			if (User.SeesAllScopes()) return null;
			var studyIds = User.GetStudyIds();
			var siteIds = User.GetSiteIds();
			if (studyIds.Count == 0 || siteIds.Count == 0) return new HashSet<int>();
			var allowed = await _studySetupClient.GetAccessibleSubjectIdsAsync(studyIds, siteIds);
			return allowed == null ? null : new HashSet<int>(allowed);
		}

		[HttpGet("subject/{subjectId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetBySubject(int subjectId)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(subjectId)) return Forbid();

			var devices = await _service.GetDevicesBySubjectAsync(subjectId);
			return Ok(devices);
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetDetails(int id)
		{
			try
			{
				var device = await _service.GetDeviceDetailsAsync(id);
				var allowed = await GetAllowedSubjectIdsAsync();
				if (allowed != null && !allowed.Contains(device.SubjectID)) return Forbid();
				return Ok(device);
			}
			catch (ArgumentException ex)
			{
				return NotFound(ex.Message);
			}
		}

		[HttpPost]
		[Authorize(Roles = "Admin,DataManager,Nurse")]
		public async Task<IActionResult> Create(
			[FromQuery] int subjectId,
			[FromQuery] DeviceTypeEnum type,
			[FromQuery] DateTime periodStart,
			[FromQuery] int durationDays)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(subjectId)) return Forbid();

			var id = await _service.CreateDeviceReferenceAsync(subjectId, type, periodStart, durationDays);
			return CreatedAtAction(nameof(GetDetails), new { id = id }, id);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Nurse,DataManager")]
		public async Task<IActionResult> Update(
			int id, [FromBody] UpdateDeviceDataRefDto request)
		{
			try
			{
				var device = await _service.GetDeviceDetailsAsync(id);
				var allowed = await GetAllowedSubjectIdsAsync();
				if (allowed != null && !allowed.Contains(device.SubjectID)) return Forbid();

				await _service.UpdateDeviceAsync(id, request);
				return NoContent();
			}
			catch (ArgumentException ex) { return NotFound(ex.Message); }
			catch (Exception ex) { return BadRequest(ex.Message); }
		}

		[HttpDelete("{id}")]
		[Authorize(Roles = "Nurse")]
		public async Task<IActionResult> Delete(int id)
		{
			await _service.DeleteDeviceReferenceAsync(id);
			return NoContent();
		}
	}
}
