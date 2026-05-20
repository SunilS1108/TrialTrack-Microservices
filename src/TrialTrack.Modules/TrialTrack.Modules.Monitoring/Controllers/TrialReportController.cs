using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrialTrack.Contracts.Dashboard;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Application.Interfaces;

namespace TrialTrack.Modules.Monitoring.Controllers
{
	[ApiController]
	[Route("api/trial-reports")]
	[Authorize]
	public class TrialReportController : ControllerBase
	{
		private readonly ITrialReportService _service;

		public TrialReportController(ITrialReportService service)
		{
			_service = service;
		}

		[HttpGet]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<TrialReportDto>>> GetAll()
		{
			var result = await _service.GetAllAsync();
			return Ok(result);
		}

		[HttpGet("scope/{scope}")]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<ActionResult<IEnumerable<TrialReportDto>>> GetByScope(string scope)
		{
			var result = await _service.GetByScopeAsync(scope);
			return Ok(result);
		}

		[HttpGet("{id}")]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<ActionResult<TrialReportDto>> GetById(int id)
		{
			var result = await _service.GetByIdAsync(id);
			if (result == null) return NotFound();
			return Ok(result);
		}

		[HttpPost]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<ActionResult<TrialReportDto>> Create([FromBody] CreateTrialReportDto dto)
		{
			var created = await _service.CreateAsync(dto);
			return CreatedAtAction(nameof(GetById), new { id = created.ReportID }, created);
		}

		[HttpPut("{id}")]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<ActionResult<TrialReportDto>> Update(int id, [FromBody] UpdateTrialReportDto dto)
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
		// new — full KPI dashboard
		[HttpGet("dashboard")]
		[Authorize(Roles = "Admin,CRA,DataManager")]
		public async Task<ActionResult<DashboardReportDto>> GetDashboard()
			=> Ok(await _service.GetDashboardAsync());
	}
}
