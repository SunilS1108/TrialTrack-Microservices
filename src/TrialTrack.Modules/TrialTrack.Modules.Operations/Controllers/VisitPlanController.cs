using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.Operations.Controllers
{
    [ApiController]
    [Route("api/visit-plans")]
    [Authorize]
    public class VisitPlanController : ControllerBase
    {
        private readonly IVisitPlanService _service;

        public VisitPlanController(IVisitPlanService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<VisitPlanDto>>> GetAll()
        {
            List<int>? studyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
            return Ok(await _service.GetAllScopedAsync(studyIds));
        }

        [HttpGet("study/{studyId}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<VisitPlanDto>>> GetByStudyID(int studyId)
        {
            if (!User.HasStudyAccess(studyId)) return Forbid();
            return Ok(await _service.GetByStudyIDAsync(studyId));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<VisitPlanDto>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            if (!User.HasStudyAccess(result.StudyID)) return Forbid();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<VisitPlanDto>> Create([FromBody] CreateVisitPlanDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.VisitPlanID }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<VisitPlanDto>> Update(int id, [FromBody] UpdateVisitPlanDto dto)
        {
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
    }
}
