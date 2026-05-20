using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.Operations.Controllers
{
    [ApiController]
    [Route("api/visits")]
    [Authorize]
    public class VisitController : ControllerBase
    {
        private readonly IVisitService _service;

        public VisitController(IVisitService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<VisitDto>>> GetAll()
        {
            List<int>? studyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
            List<int>? siteIds  = User.SeesAllScopes() ? null : User.GetSiteIds();
            return Ok(await _service.GetAllScopedAsync(studyIds, siteIds));
        }

        [HttpGet("subject/{subjectId}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<VisitDto>>> GetBySubjectID(int subjectId)
            => Ok(await _service.GetBySubjectIDAsync(subjectId));

        [HttpPost("filter")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<VisitDto>>> GetFiltered(
            [FromBody] VisitFilterDto filter)
            => Ok(await _service.GetFilteredAsync(filter));

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<VisitDto>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator")]
        public async Task<ActionResult<VisitDto>> Create([FromBody] CreateVisitDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.VisitID }, created);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator")]
        public async Task<ActionResult<VisitDto>> Update(int id, [FromBody] UpdateVisitDto dto)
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
        [Authorize(Roles = "Admin,Investigator,CRA")]
        public async Task<ActionResult<VisitDto>> UpdateStatus(
            int id, [FromBody] VisitStatusTransitionDto dto)
        {
            try
            {
                var result = await _service.UpdateStatusAsync(id, dto);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (ValidationException ex)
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

        [HttpGet("for-notifications")]
        [Authorize(Roles = "Admin,Investigator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<VisitNotificationDto>>> GetForNotifications()
        {
            var visits = await _service.GetForNotificationsAsync();
            return Ok(visits);
        }
    }
}
