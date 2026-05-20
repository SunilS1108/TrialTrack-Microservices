using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.Operations.Controller
{
    [ApiController]
    [Route("api/data-logs")]
    [Authorize]
    public class DataLogController : ControllerBase
    {
        private readonly IDataLogService _service;

        public DataLogController(IDataLogService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<DataLogDto>>> GetAll()
        {
            List<int>? studyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
            List<int>? siteIds  = User.SeesAllScopes() ? null : User.GetSiteIds();
            return Ok(await _service.GetAllScopedAsync(studyIds, siteIds));
        }

        [HttpGet("visit/{visitId}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<DataLogDto>>> GetByVisitID(int visitId)
            => Ok(await _service.GetByVisitIDAsync(visitId));

        [HttpPost("filter")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<DataLogDto>>> GetFiltered(
            [FromBody] DataLogFilterDto filter)
            => Ok(await _service.GetFilteredAsync(filter));

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<DataLogDto>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator")]
        public async Task<ActionResult<DataLogDto>> Create([FromBody] CreateDataLogDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.DataLogID }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator")]
        public async Task<ActionResult<DataLogDto>> Update(int id, [FromBody] UpdateDataLogDto dto)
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

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin,Investigator,CRA,DataManager")]
        public async Task<ActionResult<DataLogDto>> UpdateStatus(
            int id, [FromBody] DataLogStatusTransitionDto dto)
        {
            try
            {
                var result = await _service.UpdateStatusAsync(id, dto);
                if (result == null) return NotFound();
                return Ok(result);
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
