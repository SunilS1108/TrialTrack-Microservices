using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Contracts.Dashboard;
using TrialTrack.Modules.Monitoring.Application.DTOs;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{
	public interface ITrialReportService
	{
		Task<IEnumerable<TrialReportDto>> GetAllAsync();
		Task<IEnumerable<TrialReportDto>> GetByScopeAsync(string scope);
		Task<TrialReportDto?> GetByIdAsync(int id);
		Task<TrialReportDto> CreateAsync(CreateTrialReportDto dto);
		Task<TrialReportDto?> UpdateAsync(int id, UpdateTrialReportDto dto);
		Task<bool> DeleteAsync(int id);
		Task<DashboardReportDto> GetDashboardAsync();
	}
}
