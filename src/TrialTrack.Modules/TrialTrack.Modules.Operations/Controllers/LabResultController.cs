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
	[Route("api/lab-results")]
	[Authorize]
	public class LabResultController : ControllerBase
	{
		private readonly ILabResultService _service;
		private readonly StudySetupHttpClient _studySetupClient;

		public LabResultController(
			ILabResultService service,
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
			if (studyIds.Count == 0 || siteIds.Count == 0)
				return new HashSet<int>();
			var allowed = await _studySetupClient.GetAccessibleSubjectIdsAsync(studyIds, siteIds);
			return allowed == null ? null : new HashSet<int>(allowed);
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByIdAsync(int id)
		{
			var result = await _service.GetByIdAsync(id);
			if (result == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(result.SubjectID)) return Forbid();

			return Ok(LabResultDTO.FromEntity(result));
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Investigator,Nurse,DataManager")]
		public async Task<IActionResult> CreateAsync(LabResultDTO.LabResultCreateRequest request)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(request.SubjectID)) return Forbid();

			var result = await _service.CreateAsync(request);
			var dto = LabResultDTO.FromEntity(result);
			return CreatedAtAction("GetById", new { id = dto.Id }, dto);
		}

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAllAsync()
		{
			var results = await _service.GetAllAsync();
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) results = results.Where(e => allowed.Contains(e.SubjectID));
			return Ok(results.Select(LabResultDTO.FromEntity));
		}

		[HttpGet("subject/{subjectId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetBySubjectAsync(int subjectId)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(subjectId)) return Forbid();

			var results = await _service.GetBySubjectAsync(subjectId);
			return Ok(results.Select(LabResultDTO.FromEntity));
		}

		[HttpGet("with-subject")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAllWithSubjectAsync()
		{
			var result = await _service.GetAllWithSubjectAsync();
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) result = result.Where(e => allowed.Contains(e.SubjectID));
			return Ok(result);
		}

		[HttpGet("{id}/with-visit")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByIdWithVisitAsync(int id)
		{
			var entity = await _service.GetByIdAsync(id);
			if (entity == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(entity.SubjectID)) return Forbid();

			var result = await _service.GetByIdWithVisitAsync(id);
			if (result == null) return NotFound();
			return Ok(result);
		}

		[HttpGet("by-study-site")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByStudyAndSiteAsync([FromQuery] int studyId, [FromQuery] int siteId)
		{
			if (studyId <= 0) return BadRequest("studyId must be a positive integer.");
			if (siteId <= 0) return BadRequest("siteId must be a positive integer.");

			if (!User.HasStudyAccess(studyId)) return Forbid();
			if (!User.HasSiteAccess(siteId)) return Forbid();

			var result = await _service.GetByStudyAndSiteAsync(studyId, siteId);
			return Ok(result);
		}

		[HttpGet("{labResId}/visit-validation")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetWithVisitValidationAsync(int labResId)
		{
			if (labResId <= 0) return BadRequest("labResId must be positive.");

			var existing = await _service.GetByIdAsync(labResId);
			if (existing == null) return NotFound($"Lab result {labResId} not found.");

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(existing.SubjectID)) return Forbid();

			var result = await _service.GetWithVisitValidationAsync(labResId);
			if (result == null) return NotFound($"Lab result {labResId} not found.");
			return Ok(result);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,DataManager")]
		public async Task<IActionResult> UpdateAsync(int id, LabResultDTO.LabResultUpdateRequest request)
		{
			var existing = await _service.GetByIdAsync(id);
			if (existing == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(existing.SubjectID)) return Forbid();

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
