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

namespace TrialTrack.Modules.Monitoring.Controllers
{
	[ApiController]
	[Route("api/pro")]
	
	[Authorize]
	public class PROEntryRefController : ControllerBase
	{
		private readonly IPROEntryRefService _service;
		private readonly IPROScheduleRepository _scheduleRepo;
		private readonly StudySetupHttpClient _studySetupClient;

		public PROEntryRefController(
			IPROEntryRefService service,
			IPROScheduleRepository scheduleRepo,
			StudySetupHttpClient studySetupClient)
		{
			_service = service;
			_scheduleRepo = scheduleRepo;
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

		// Resolve parent schedule's SubjectID, then check access.
		// Returns null when access is allowed; otherwise an IActionResult.
		private async Task<IActionResult?> CheckScheduleScopeAsync(int proSchedId, HashSet<int>? allowed)
		{
			if (allowed == null) return null;
			var schedule = await _scheduleRepo.GetByIdAsync(proSchedId);
			if (schedule == null) return NotFound();
			return allowed.Contains(schedule.SubjectID) ? null : Forbid();
		}

		[HttpPost("submit")]
		[Authorize(Roles = "Admin,Investigator,Nurse")]
		public async Task<IActionResult> SubmitEntry(
			[FromQuery] int proSchedId,
			[FromQuery] string instrument,
			[FromQuery] ProFrequency frequency,
			[FromBody] string rawDataJson)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			var gate = await CheckScheduleScopeAsync(proSchedId, allowed);
			if (gate != null) return gate;

			try
			{
				var entryId = await _service.SubmitProEntryAsync(
					proSchedId, instrument, frequency, rawDataJson);
				return Ok(new { Message = "Entry submitted successfully", EntryId = entryId });
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpGet("subject/{subjectId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetBySubject(int subjectId)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(subjectId)) return Forbid();

			var entries = await _service.GetEntriesBySubjectAsync(subjectId);
			return Ok(entries);
		}

		[HttpGet("schedule/{proSchedId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetBySchedule(int proSchedId)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			var gate = await CheckScheduleScopeAsync(proSchedId, allowed);
			if (gate != null) return gate;

			var entries = await _service.GetEntriesByScheduleAsync(proSchedId);
			var result = entries.Select(e => new ProEntryRefDto(
				e.Id, e.ProSchedID, e.OccurrenceDate, e.PayloadURI, e.ScoreJSON, e.Status));
			return Ok(result);
		}

		[HttpGet("entry/{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetDetails(int id)
		{
			try
			{
				var entry = await _service.GetEntryDetailsAsync(id);
				var allowed = await GetAllowedSubjectIdsAsync();
				var gate = await CheckScheduleScopeAsync(entry.ProSchedID, allowed);
				if (gate != null) return gate;
				return Ok(entry);
			}
			catch (ArgumentException ex)
			{
				return NotFound(ex.Message);
			}
		}

		[HttpPut("entry/{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse")]
		public async Task<IActionResult> Update(int id, [FromBody] UpdateProEntryRefDto request)
		{
			try
			{
				var entry = await _service.GetEntryDetailsAsync(id);
				var allowed = await GetAllowedSubjectIdsAsync();
				var gate = await CheckScheduleScopeAsync(entry.ProSchedID, allowed);
				if (gate != null) return gate;

				await _service.UpdateEntryAsync(id, request);
				return NoContent();
			}
			catch (ArgumentException ex) { return NotFound(ex.Message); }
			catch (Exception ex) { return BadRequest(ex.Message); }
		
		}
		[HttpDelete("entry/{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse")]
		public async Task<IActionResult> Delete(int id)
		{
			var entry = await _service.GetEntryDetailsAsync(id);
			var allowed = await GetAllowedSubjectIdsAsync();
			var gate = await CheckScheduleScopeAsync(entry.ProSchedID, allowed);
			if (gate != null) return gate;

			await _service.DeleteEntryAsync(id);
			return NoContent();
		}

		[HttpGet("dashboard/status/{status}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByStatus(ProEntryStatus status)
		{
			var entries = await _service.GetEntriesByStatusAsync(status);

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null)
			{
				// Resolve each entry's parent schedule SubjectID and filter
				var schedIds = entries.Select(e => e.ProSchedID).Distinct().ToList();
				var schedToSubject = new Dictionary<int, int>();
				foreach (var sid in schedIds)
				{
					var sched = await _scheduleRepo.GetByIdAsync(sid);
					if (sched != null) schedToSubject[sid] = sched.SubjectID;
				}
				entries = entries.Where(e =>
					schedToSubject.TryGetValue(e.ProSchedID, out var subjId) &&
					allowed.Contains(subjId));
			}

			return Ok(entries);
		}

		[HttpGet("schedule/{proSchedId}/compliance")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetCompliance(int proSchedId)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			var gate = await CheckScheduleScopeAsync(proSchedId, allowed);
			if (gate != null) return gate;

			var rate = await _service.GetComplianceRateAsync(proSchedId);
			return Ok(new { ScheduleId = proSchedId, CompliancePercent = rate });
		}

		[HttpGet("schedule/{proSchedId}/reconciliation")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetReconciliationReport(int proSchedId)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			var gate = await CheckScheduleScopeAsync(proSchedId, allowed);
			if (gate != null) return gate;

			var missingDates = await _service.GetMissingDatesAsync(proSchedId);
			return Ok(new
			{
				ScheduleId = proSchedId,
				MissingDates = missingDates,
				TotalMissing = missingDates.Count
			});
		}
	}
}
