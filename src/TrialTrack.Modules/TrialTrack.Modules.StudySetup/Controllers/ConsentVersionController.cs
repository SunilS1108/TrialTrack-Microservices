using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.StudySetup.Controllers
{
	[ApiController]
	[Route("api/consent-versions")]
	[Authorize]
	public class ConsentVersionController : ControllerBase
	{
		private readonly IConsentVersionService _consentVersionService;

		public ConsentVersionController(IConsentVersionService consentVersionService)
		{
			_consentVersionService = consentVersionService;
		}

		[HttpGet("{studyId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetConsentVersions(int studyId)
		{
			if (!User.HasStudyAccess(studyId)) return Forbid();
			return Ok(await _consentVersionService.GetConsentVersions(studyId));
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> AddConsentVersion([FromBody] ConsentVersionDtos dto)
		{
			if (!User.HasStudyAccess(dto.StudyID)) return Forbid();

			try
			{
				var entity = new ConsentVersion
				{
					StudyID = dto.StudyID,
					VersionNo = dto.VersionNo,
					EffectiveFrom = dto.EffectiveFrom,
					EffectiveTo = dto.EffectiveTo,
					Language = dto.Language,
					Status = dto.Status
				};
				await _consentVersionService.AddConsentVersion(entity);
				return Ok();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpPut("{versionId}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> UpdateConsentVersion(
			int versionId, [FromBody] ConsentVersionDtos dto)
		{
			if (!User.HasStudyAccess(dto.StudyID)) return Forbid();

			try
			{
				var entity = new ConsentVersion
				{
					Id = versionId,
					StudyID = dto.StudyID,
					VersionNo = dto.VersionNo,
					EffectiveFrom = dto.EffectiveFrom,
					EffectiveTo = dto.EffectiveTo,
					Language = dto.Language,
					Status = dto.Status
				};
				await _consentVersionService.UpdateConsentVersion(entity);
				return Ok();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpDelete("{versionId}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> RetireConsentVersion(int versionId)
		{
			try
			{
				await _consentVersionService.RetireConsentVersion(versionId);
				return NoContent();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}
	}
}
