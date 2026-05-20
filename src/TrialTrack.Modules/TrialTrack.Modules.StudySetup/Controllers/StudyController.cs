using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.StudySetup.Controllers
{
    [ApiController]
    [Route("api/studies")]
    [Authorize]
    public class StudyController : ControllerBase
    {
        private readonly IStudyService _service;

        public StudyController(IStudyService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<StudyDto>>> GetAll()
        {
            List<int>? studyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
            return Ok(await _service.GetAllScopedAsync(studyIds));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<StudyDto>> GetById(int id)
        {
            if (!User.HasStudyAccess(id)) return Forbid();
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("{id}/detail")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<StudyDetailDto>> GetDetail(int id)
        {
            if (!User.HasStudyAccess(id)) return Forbid();
            var result = await _service.GetDetailByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("protocol/{protocolNo}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<StudyDto>> GetByProtocolNo(string protocolNo)
        {
            var result = await _service.GetByProtocolNoAsync(protocolNo);
            if (result == null) return NotFound();
            if (!User.HasStudyAccess(result.StudyID)) return Forbid();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StudyDto>> Create([FromBody] CreateStudyDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.StudyID }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StudyDto>> Update(int id, [FromBody] UpdateStudyDto dto)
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
