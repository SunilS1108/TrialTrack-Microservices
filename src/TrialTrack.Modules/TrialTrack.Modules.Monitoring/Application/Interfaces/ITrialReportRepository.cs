using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Monitoring.Domain.Entities;

namespace TrialTrack.Modules.Monitoring.Application.Interfaces
{
	public interface ITrialReportRepository
	{
		Task<IEnumerable<TrialReport>> GetAllAsync();
		Task<IEnumerable<TrialReport>> GetByScopeAsync(string scope);
		Task<TrialReport?> GetByIdAsync(int id);
		Task<TrialReport> CreateAsync(TrialReport report);
		Task<TrialReport> UpdateAsync(TrialReport report);
		Task<bool> DeleteAsync(int id);
	}
}
