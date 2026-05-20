using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.StudySetup.Controllers
{
    [ApiController]
    [Route("api/sites")]
    [Authorize]
    public class SiteController : ControllerBase
    {
        private readonly ISiteService _service;

        public SiteController(ISiteService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<SiteDto>>> GetAll()
        {
            List<int>? studyIds = User.SeesAllScopes() ? null : User.GetStudyIds();
            List<int>? siteIds  = User.SeesAllScopes() ? null : User.GetSiteIds();
            return Ok(await _service.GetAllScopedAsync(studyIds, siteIds));
        }

        [HttpGet("study/{studyId}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<IEnumerable<SiteDto>>> GetByStudyID(int studyId)
        {
            if (!User.HasStudyAccess(studyId)) return Forbid();

            var sites = await _service.GetByStudyIDAsync(studyId);

            // Non-bypass: filter result by siteIds claim
            if (!User.SeesAllScopes())
            {
                var allowedSiteIds = User.GetSiteIds();
                sites = sites.Where(s => allowedSiteIds.Contains(s.SiteID));
            }

            return Ok(sites);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Investigator,Nurse,SiteCoordinator,CRA,DataManager")]
        public async Task<ActionResult<SiteDto>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            if (!User.HasStudyAccess(result.StudyID)) return Forbid();
            if (!User.HasSiteAccess(result.SiteID))   return Forbid();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SiteDto>> Create([FromBody] CreateSiteDto dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.SiteID }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<SiteDto>> Update(int id, [FromBody] UpdateSiteDto dto)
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
