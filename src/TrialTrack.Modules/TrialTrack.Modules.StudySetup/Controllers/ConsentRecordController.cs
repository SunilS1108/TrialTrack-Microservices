using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Contracts.Consent;
using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.SharedKernel.Auth;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Controllers
{
	[ApiController]
	[Route("api/consent-records")]
	[Authorize]
	public class ConsentRecordController : ControllerBase
	{
		private readonly IConsentRecordService _consentRecordService;

		public ConsentRecordController(IConsentRecordService consentRecordService)
		{
			_consentRecordService = consentRecordService;
		}

		[HttpGet("{studyId}/{candidateId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetConsentRecords(int studyId, int candidateId)
		{
			if (!User.HasStudyAccess(studyId)) return Forbid();
			return Ok(await _consentRecordService.GetConsentRecords(studyId, candidateId));
		}

		[HttpPost]
		[Authorize(Roles = "Admin,Nurse,SiteCoordinator")]
		public async Task<IActionResult> AddConsentRecord([FromBody] ConsentRecordDtos dto)
		{
			if (!User.HasStudyAccess(dto.StudyID)) return Forbid();

			try
			{
				if (!System.Enum.TryParse<ConsentMethod>(dto.Method, ignoreCase: true, out var method))
					return BadRequest(new { message = $"Invalid Method '{dto.Method}'. Allowed: Paper, eConsentRef." });

				if (!System.Enum.TryParse<SignerRole>(dto.Signer, ignoreCase: true, out var signer))
					return BadRequest(new { message = $"Invalid Signer '{dto.Signer}'. Allowed: Participant, LegallyAuthorizedRepresentative." });

				var record = new ConsentRecord
				{
					CandidateID  = dto.CandidateID,
					StudyID      = dto.StudyID,
					ConsentVerID = dto.ConsentVerID,
					Method       = method,
					SignedDate   = dto.SignedDate,
					Signer       = signer,
					DocumentURI  = dto.DocumentURI
					// Status is set by the service on Add (defaults to Valid)
				};
				await _consentRecordService.AddConsentRecord(record);
				return Ok();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpPut("{consentId}")]
		[Authorize(Roles = "Admin,Nurse,SiteCoordinator")]
		public async Task<IActionResult> UpdateConsentRecord(
			int consentId, [FromBody] ConsentRecordDtos dto)
		{
			if (!User.HasStudyAccess(dto.StudyID)) return Forbid();

			try
			{
				if (!System.Enum.TryParse<ConsentMethod>(dto.Method, ignoreCase: true, out var method))
					return BadRequest(new { message = $"Invalid Method '{dto.Method}'. Allowed: Paper, eConsentRef." });

				if (!System.Enum.TryParse<SignerRole>(dto.Signer, ignoreCase: true, out var signer))
					return BadRequest(new { message = $"Invalid Signer '{dto.Signer}'. Allowed: Participant, LegallyAuthorizedRepresentative." });

				ConsentStatus? newStatus = null;
				if (!string.IsNullOrWhiteSpace(dto.Status))
				{
					if (!System.Enum.TryParse<ConsentStatus>(dto.Status, ignoreCase: true, out var parsedStatus))
						return BadRequest(new { message = $"Invalid Status '{dto.Status}'. Allowed: Valid, Withdrawn, Expired." });
					newStatus = parsedStatus;
				}

				var record = new ConsentRecord
				{
					Id           = consentId,
					CandidateID  = dto.CandidateID,
					StudyID      = dto.StudyID,
					ConsentVerID = dto.ConsentVerID,
					Method       = method,
					SignedDate   = dto.SignedDate,
					Signer       = signer,
					DocumentURI  = dto.DocumentURI,
					Status       = newStatus ?? ConsentStatus.Valid // placeholder, service applies override
				};
				await _consentRecordService.UpdateConsentRecord(record, statusOverride: newStatus);
				return Ok();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpDelete("{consentId}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> WithdrawConsentRecord(int consentId)
		{
			try
			{
				await _consentRecordService.WithdrawConsentRecord(consentId);
				return NoContent();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpGet("with-candidate/{studyId}/{candidateId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetConsentRecordWithCandidate(int studyId, int candidateId)
		{
			if (!User.HasStudyAccess(studyId)) return Forbid();
			var result = await _consentRecordService.GetConsentRecordWithCandidateAsync(studyId, candidateId);
			if (result == null) return NotFound();
			return Ok(result);
		}

		[HttpGet("study/{studyId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetConsentRecordsByStudy(int studyId)
		{
			if (!User.HasStudyAccess(studyId)) return Forbid();
			var records = await _consentRecordService.GetConsentRecordsByStudy(studyId);
			return Ok(records);
		}
	}
}
