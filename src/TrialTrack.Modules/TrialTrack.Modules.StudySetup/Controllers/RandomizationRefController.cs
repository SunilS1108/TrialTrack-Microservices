using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.StudySetup.Controllers
{
	[ApiController]
	[Route("api/randomizations")]
	[Authorize]
	public class RandomizationRefController : ControllerBase
	{
		private readonly IRandomizationRefService _service;
		private readonly ISubjectRepository _subjectRepo;

		public RandomizationRefController(
			IRandomizationRefService service,
			ISubjectRepository subjectRepo)
		{
			_service = service;
			_subjectRepo = subjectRepo;
		}

		// Verify caller has access to the Subject's StudyID + SiteID
		private async Task<IActionResult?> CheckSubjectScopeAsync(int subjectId)
		{
			var subject = await _subjectRepo.GetById(subjectId);
			if (subject == null) return NotFound();
			if (!User.HasStudyAccess(subject.StudyID)) return Forbid();
			if (!User.HasSiteAccess(subject.SiteID)) return Forbid();
			return null;
		}

		[HttpGet("{studyId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetRandomizations(int studyId)
		{
			if (!User.HasStudyAccess(studyId)) return Forbid();

			var randomizations = (await _service.GetRandomizations(studyId)).ToList();
			if (User.SeesAllScopes()) return Ok(randomizations);

			// One DB call instead of N: pull all study subjects, build allowed-id set
			var allowedSiteIds = User.GetSiteIds();
			var studySubjects = await _subjectRepo.GetByStudy(studyId);
			var allowedSubjectIds = studySubjects
				.Where(s => allowedSiteIds.Contains(s.SiteID))
				.Select(s => s.Id)
				.ToHashSet();

			var filtered = randomizations
				.Where(r => allowedSubjectIds.Contains(r.SubjectID))
				.ToList();

			return Ok(filtered);
		}

		[HttpGet("detail/{randId}")]
		[Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
		public async Task<IActionResult> GetRandomization(int randId)
		{
			var result = await _service.GetRandomization(randId);
			if (result == null) return NotFound();
			if (!User.HasStudyAccess(result.StudyID)) return Forbid();

			var gate = await CheckSubjectScopeAsync(result.SubjectID);
			if (gate != null) return gate;

			return Ok(result);
		}

		[HttpPost("block")]
		[Authorize(Roles = "Admin,Investigator")]
		public async Task<IActionResult> BlockRandomize(
			[FromQuery] int studyId,
			[FromQuery] int subjectId,
			[FromQuery] int blockSize,
			[FromQuery] string performedBy,
			[FromBody] List<int> arms)
		{
			if (!User.HasStudyAccess(studyId)) return Forbid();
			var gate = await CheckSubjectScopeAsync(subjectId);
			if (gate != null) return gate;

			try
			{
				var result = await _service.RandomizeSubject(studyId, subjectId, blockSize, arms, performedBy);
				return Ok(result);
			}
			catch (ArgumentException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpPut("{randId}")]
		[Authorize(Roles = "Admin,Investigator")]
		public async Task<IActionResult> UpdateRandomization(
			int randId, [FromBody] RandomizationRef rand)
		{
			var existing = await _service.GetRandomization(randId);
			if (existing == null) return NotFound();
			if (!User.HasStudyAccess(existing.StudyID)) return Forbid();

			var gate = await CheckSubjectScopeAsync(existing.SubjectID);
			if (gate != null) return gate;

			try
			{
				rand.Id = randId;
				await _service.UpdateRandomization(rand);
				return Ok();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}

		[HttpDelete("{randId}")]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> DeleteRandomization(int randId)
		{
			try
			{
				await _service.DeleteRandomization(randId);
				return NoContent();
			}
			catch (InvalidOperationException ex)
			{
				return BadRequest(new { message = ex.Message });
			}
		}
	}
}
