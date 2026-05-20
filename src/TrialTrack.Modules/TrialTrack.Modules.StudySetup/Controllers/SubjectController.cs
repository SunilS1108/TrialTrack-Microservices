using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.SharedKernel.Auth;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.StudySetup.Controllers
{
    [ApiController]
    [Route("api/subjects")]
    [Authorize]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _service;

        public SubjectController(ISubjectService service)
        {
            _service = service;
        }

        // GET /api/subjects/{studyId}
        [HttpGet("{studyId}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<IActionResult> GetSubjects(int studyId)
        {
            if (!User.HasStudyAccess(studyId)) return Forbid();

            var subjects = (await _service.GetSubjects(studyId)).ToList();

            if (!User.SeesAllScopes())
            {
                var allowedSiteIds = User.GetSiteIds();
                subjects = subjects.Where(s => allowedSiteIds.Contains(s.SiteID)).ToList();
            }

            var dtos = subjects.Select(s => new SubjectDto
            {
                Id             = s.Id,
                SubjectID      = s.Id,
                StudyID        = s.StudyID,
                SiteID         = s.SiteID,
                CandidateID    = s.CandidateID,
                SubjectCode    = s.SubjectCode,
                EnrollmentDate = s.EnrollmentDate,
                Status         = s.Status.ToString()
            });

            return Ok(dtos);
        }

        // GET /api/subjects?studyId=X&siteId=Y
        [HttpGet]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<IActionResult> GetByStudyAndSite(
            [FromQuery] int studyId,
            [FromQuery] int siteId)
        {
            if (!User.HasStudyAccess(studyId)) return Forbid();
            if (!User.HasSiteAccess(siteId))   return Forbid();

            var subjects = await _service.GetSubjects(studyId, siteId);
            var dtos = subjects.Select(s => new SubjectDto
            {
                Id             = s.Id,
                SubjectID      = s.Id,
                StudyID        = s.StudyID,
                SiteID         = s.SiteID,
                CandidateID    = s.CandidateID,
                SubjectCode    = s.SubjectCode,
                EnrollmentDate = s.EnrollmentDate,
                Status         = s.Status.ToString()
            });

            return Ok(dtos);
        }

        // GET /api/subjects/detail/{subjectId}
        [HttpGet("detail/{subjectId}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<IActionResult> GetSubject(int subjectId)
        {
            var result = await _service.GetSubject(subjectId);
            if (result == null) return NotFound();
            if (!User.HasStudyAccess(result.StudyID)) return Forbid();
            if (!User.HasSiteAccess(result.SiteID))   return Forbid();
            return Ok(result);
        }

        // GET /api/subjects/with-candidate/{subjectId}
        [HttpGet("with-candidate/{subjectId}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<IActionResult> GetSubjectWithCandidate(int subjectId)
        {
            var subject = await _service.GetSubject(subjectId);
            if (subject == null) return NotFound();
            if (!User.HasStudyAccess(subject.StudyID)) return Forbid();
            if (!User.HasSiteAccess(subject.SiteID))   return Forbid();

            var result = await _service.GetSubjectWithCandidateAsync(subjectId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // POST /api/subjects
        [HttpPost]
        [Authorize(Roles = "Admin,Investigator,SiteCoordinator")]
        public async Task<IActionResult> AddSubject([FromBody] CreateSubjectDto dto)
        {
            if (!User.HasStudyAccess(dto.StudyID))
                return Forbid();
            if (!User.HasSiteAccess(dto.SiteID))
                return Forbid();

            try
            {
                var subject = new Subject
                {
                    StudyID        = dto.StudyID,
                    SiteID         = dto.SiteID,
                    CandidateID    = dto.CandidateID,
                    SubjectCode    = dto.SubjectCode,
                    EnrollmentDate = dto.EnrollmentDate,
                    Status         = (SubjectStatus)dto.Status
                };
                await _service.Add(subject);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT /api/subjects/{subjectId}
        [HttpPut("{subjectId}")]
        [Authorize(Roles = "Admin,Investigator,SiteCoordinator,CRA")]
        public async Task<IActionResult> UpdateSubject(
            int subjectId, [FromBody] UpdateSubjectDto dto)
        {
            var existing = await _service.GetSubject(subjectId);
            if (existing == null) return NotFound();
            if (!User.HasStudyAccess(existing.StudyID)) return Forbid();
            if (!User.HasSiteAccess(existing.SiteID))   return Forbid();

            try
            {
                var subject = new Subject
                {
                    Id             = subjectId,
                    SiteID         = dto.SiteID,
                    SubjectCode    = dto.SubjectCode,
                    EnrollmentDate = dto.EnrollmentDate,
                    Status         = (SubjectStatus)dto.Status
                };
                await _service.Update(subject);
                return Ok();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE /api/subjects/{subjectId}
        [HttpDelete("{subjectId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteSubject(int subjectId)
        {
            var existing = await _service.GetSubject(subjectId);
            if (existing == null) return NotFound();
            if (!User.HasStudyAccess(existing.StudyID)) return Forbid();
            if (!User.HasSiteAccess(existing.SiteID))   return Forbid();

            try
            {
                await _service.Delete(subjectId);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST /api/subjects/lookup-pi-users
        [HttpPost("lookup-pi-users")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<IActionResult> GetPiUserIds([FromBody] List<int> subjectIds)
        {
            var mapping = await _service.GetPiUserIdsForSubjectsAsync(subjectIds);
            return Ok(mapping);
        }

        // GET /api/subjects/all — bypass roles only (flat list for cross-study use)
        [HttpGet("all")]
        [Authorize(Roles = "Admin,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetAll()
            => Ok(await _service.GetAllAsync());
    }
}
