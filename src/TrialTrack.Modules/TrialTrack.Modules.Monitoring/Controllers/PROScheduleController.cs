using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using TrialTrack.Modules.Monitoring.Infrastructure.HttpClients;
using TrialTrack.SharedKernel.Auth;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.API.Controllers
{
	[ApiController]
	[Route("api/pro-schedules")]
	[Authorize]
	public class PROSchedulesController : ControllerBase
	{
		private readonly IPROScheduleService _service;
		private readonly StudySetupHttpClient _studySetupClient;

		public PROSchedulesController(
			IPROScheduleService service,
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

		private static ProScheduleDto MapToDto(PROSchedule s) =>
			new ProScheduleDto(
				ProSchedID: s.Id,
				SubjectID: s.SubjectID,
				Instrument: s.Instrument,
				Frequency: s.Frequency,
				StartDate: s.StartDate,
				EndDate: s.EndDate,
				Status: s.Status
			);

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAll()
		{
			var schedules = await _service.GetAllSchedulesAsync();
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) schedules = schedules.Where(s => allowed.Contains(s.SubjectID));

			var result = schedules.Select(MapToDto).OrderByDescending(s => s.ProSchedID);
			return Ok(result);
		}

		[HttpGet("{scheduleId:int}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByScheduleId(int scheduleId)
		{
			try
			{
				var schedule = await _service.GetScheduleDetailsAsync(scheduleId);
				var allowed = await GetAllowedSubjectIdsAsync();
				if (allowed != null && !allowed.Contains(schedule.SubjectID)) return Forbid();
				return Ok(MapToDto(schedule));
			}
			catch (ArgumentException ex)
			{
				return NotFound(ex.Message);
			}
		}

		[HttpGet("subject/{subjectId:int}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetBySubjectId(int subjectId)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(subjectId)) return Forbid();

			var schedules = await _service.GetSchedulesBySubjectAsync(subjectId);
			return Ok(schedules.Select(MapToDto));
		}

		[HttpGet("date/{date}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByDate(DateTime date)
		{
			var schedules = await _service.GetSchedulesByDateAsync(date);
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) schedules = schedules.Where(s => allowed.Contains(s.SubjectID));
			return Ok(schedules.Select(MapToDto));
		}

		[HttpGet("status/{status}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByStatus(ProScheduleStatus status)
		{
			var schedules = await _service.GetSchedulesByStatusAsync(status);
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) schedules = schedules.Where(s => allowed.Contains(s.SubjectID));
			return Ok(schedules.Select(MapToDto));
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Investigator,Nurse")]
		public async Task<IActionResult> Create([FromBody] CreateProScheduleDto request)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(request.SubjectID)) return Forbid();

			var id = await _service.CreateScheduleAsync(
				request.SubjectID,
				request.EnrollmentDate,
				request.Instrument,
				request.Frequency,
				request.DurationDays
			);

			return CreatedAtAction(nameof(GetByScheduleId), new { scheduleId = id }, null);
		}

		[HttpPut("{id:int}")]
		[Authorize(Roles = "Admin,Investigator,Nurse")]
		public async Task<IActionResult> Update(int id, [FromBody] UpdateProScheduleDto request)
		{
			try
			{
				var existing = await _service.GetScheduleDetailsAsync(id);
				var allowed = await GetAllowedSubjectIdsAsync();
				if (allowed != null && !allowed.Contains(existing.SubjectID)) return Forbid();

				await _service.UpdateScheduleAsync(id, request);
				return NoContent();
			}
			catch (ArgumentException ex) { return NotFound(ex.Message); }
			catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
		}

		[HttpDelete("{id:int}")]
		[Authorize(Roles = "Nurse")]
		public async Task<IActionResult> Delete(int id)
		{
			await _service.DeleteScheduleAsync(id);
			return NoContent();
		}
	}
}
