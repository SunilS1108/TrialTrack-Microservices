using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.StudySetup.Controllers
{
    [ApiController]
    [Route("api/study-arms")]
    [Authorize]
    public class StudyArmController : ControllerBase
    {
        private readonly IStudyArmService _service;

        public StudyArmController(IStudyArmService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<StudyArmDto>>> GetAll()
        {
            List<int>? studyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
            return Ok(await _service.GetAllScopedAsync(studyIds));
        }

        [HttpGet("study/{studyId}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<StudyArmDto>>> GetByStudyID(int studyId)
        {
            if (!User.HasStudyAccess(studyId)) return Forbid();
            return Ok(await _service.GetByStudyIDAsync(studyId));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<StudyArmDto>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            if (!User.HasStudyAccess(result.StudyID)) return Forbid();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StudyArmDto>> Create([FromBody] CreateStudyArmDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.ArmID }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StudyArmDto>> Update(int id, [FromBody] UpdateStudyArmDto dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, dto);
                if (updated == null) return NotFound();
                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
