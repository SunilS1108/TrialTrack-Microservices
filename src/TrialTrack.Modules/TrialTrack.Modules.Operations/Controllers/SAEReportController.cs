using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.Operations.Controller
{
	[ApiController]
	[Route("api/sae-reports")]
	[Authorize]
	public class SAEReportController : ControllerBase
	{
		private readonly ISAEReportService _service;
		private readonly IAdverseEventService _aeService;
		private readonly StudySetupHttpClient _studySetupClient;

		public SAEReportController(
			ISAEReportService service,
			IAdverseEventService aeService,
			StudySetupHttpClient studySetupClient)
		{
			_service = service;
			_aeService = aeService;
			_studySetupClient = studySetupClient;
		}

		private async Task<HashSet<int>?> GetAllowedSubjectIdsAsync()
		{
			if (User.SeesAllScopes()) return null;
			var studyIds = User.GetStudyIds();
			var siteIds = User.GetSiteIds();
			if (studyIds.Count == 0 || siteIds.Count == 0)
				return new HashSet<int>();
			var allowed = await _studySetupClient.GetAccessibleSubjectIdsAsync(studyIds, siteIds);
			return allowed == null ? null : new HashSet<int>(allowed);
		}

		// Look up the AE → SubjectID and check it's in the allowed set.
		// Returns true when access is allowed (including bypass).
		private async Task<bool> CanAccessAEAsync(int aeId, HashSet<int>? allowed)
		{
			if (allowed == null) return true; // bypass
			var ae = await _aeService.GetByIdAsync(aeId);
			if (ae == null) return false;
			return allowed.Contains(ae.SubjectID);
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByIdAsync(int id)
		{
			var result = await _service.GetByIdAsync(id);
			if (result == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (!await CanAccessAEAsync(result.AEID, allowed)) return Forbid();

			return Ok(SAEReportDTO.FromEntity(result));
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Investigator")]
		public async Task<IActionResult> CreateAsync(SAEReportDTO.SAEReportCreateRequest request)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (!await CanAccessAEAsync(request.AEID, allowed)) return Forbid();

			var result = await _service.CreateAsync(request);
			var dto = SAEReportDTO.FromEntity(result);
			return CreatedAtAction("GetById", new { id = dto.Id }, dto);
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAllAsync()
		{
			var results = await _service.GetAllAsync();
			var allowed = await GetAllowedSubjectIdsAsync();

			if (allowed != null)
			{
				// Look up SubjectID for each SAE's AE (in-memory join — fine at this scale)
				var aeIds = results.Select(s => s.AEID).Distinct().ToList();
				var aeToSubject = new Dictionary<int, int>();
				foreach (var aeId in aeIds)
				{
					var ae = await _aeService.GetByIdAsync(aeId);
					if (ae != null) aeToSubject[aeId] = ae.SubjectID;
				}
				results = results.Where(s =>
					aeToSubject.TryGetValue(s.AEID, out var subjId) &&
					allowed.Contains(subjId));
			}

			return Ok(results.Select(SAEReportDTO.FromEntity));
		}

		[HttpGet("with-subject")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAllWithSubjectAsync()
		{
			var result = await _service.GetAllWithSubjectAsync();
			var allowed = await GetAllowedSubjectIdsAsync();

			if (allowed != null)
			{
				// SAEReportSubjectDto should carry SubjectID (it's enriched with subject info).
				// Filter through the AE → SubjectID mapping in case the DTO doesn't expose it.
				var filtered = new List<SAEReportSubjectDto>();
				foreach (var item in result)
				{
					var ae = await _aeService.GetByIdAsync(item.AEID);
					if (ae != null && allowed.Contains(ae.SubjectID))
						filtered.Add(item);
				}
				result = filtered;
			}
			return Ok(result);
		}

		[HttpGet("with-study-site/{aeId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAllWithStudyAndSiteAsync(int aeId)
		{
			if (aeId <= 0) return BadRequest("aeId must be a positive integer.");

			var allowed = await GetAllowedSubjectIdsAsync();
			if (!await CanAccessAEAsync(aeId, allowed)) return Forbid();

			var result = await _service.GetAllWithStudyAndSiteAsync(aeId);
			return Ok(result);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Investigator")]
		public async Task<IActionResult> UpdateAsync(int id, SAEReportDTO.SAEReportUpdateRequest request)
		{
			var existing = await _service.GetByIdAsync(id);
			if (existing == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (!await CanAccessAEAsync(existing.AEID, allowed)) return Forbid();

			await _service.UpdateAsync(id, request);
			return NoContent();
		}

		[HttpDelete("{id}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> DeleteAsync(int id)
		{
			await _service.DeleteAsync(id);
			return NoContent();
		}
	}
}
