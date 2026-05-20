using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.Operations.Controllers
{
	[ApiController]
	[Route("api/deviations")]
	[Authorize]
	public class DeviationController : ControllerBase
	{
		private readonly IDeviationService _service;
		private readonly StudySetupHttpClient _studySetupClient;

		public DeviationController(
			IDeviationService service,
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

		[HttpGet]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAll()
		{
			var result = await _service.GetAllAsync();
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) result = result.Where(d => allowed.Contains(d.SubjectID));
			return Ok(result);
		}

		[HttpGet("subject/{subjectId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetBySubjectID(int subjectId)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(subjectId)) return Forbid();

			var result = await _service.GetBySubjectIDAsync(subjectId);
			return Ok(result);
		}

		[HttpGet("visit/{visitId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByVisitID(int visitId)
		{
			var result = await _service.GetByVisitIDAsync(visitId);
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) result = result.Where(d => allowed.Contains(d.SubjectID));
			return Ok(result);
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _service.GetByIdAsync(id);
			if (result == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(result.SubjectID)) return Forbid();

			return Ok(result);
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Investigator,CRA")]
		public async Task<IActionResult> Create([FromBody] CreateDeviationDto dto)
		{
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(dto.SubjectID)) return Forbid();

			var created = await _service.CreateAsync(dto);
			return CreatedAtAction(nameof(GetById), new { id = created.DeviationID }, created);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,Investigator,CRA")]
		public async Task<IActionResult> Update(int id, [FromBody] UpdateDeviationDto dto)
		{
			var existing = await _service.GetByIdAsync(id);
			if (existing == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(existing.SubjectID)) return Forbid();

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

		[HttpGet("with-subject")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAllWithSubject()
		{
			var result = await _service.GetAllWithSubjectAsync();
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) result = result.Where(d => allowed.Contains(d.SubjectID));
			return Ok(result);
		}

		[HttpGet("{id}/with-subject")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByIdWithSubject(int id)
		{
			var result = await _service.GetByIdWithSubjectAsync(id);
			if (result == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(result.SubjectID)) return Forbid();

			return Ok(result);
		}

		[HttpGet("with-visit")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetAllWithVisit()
		{
			var result = await _service.GetAllWithVisitAsync();
			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null) result = result.Where(d => allowed.Contains(d.SubjectID));
			return Ok(result);
		}

		[HttpGet("{id}/with-visit")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetByIdWithVisit(int id)
		{
			var result = await _service.GetByIdWithVisitAsync(id);
			if (result == null) return NotFound();

			var allowed = await GetAllowedSubjectIdsAsync();
			if (allowed != null && !allowed.Contains(result.SubjectID)) return Forbid();

			return Ok(result);
		}
	}
}
