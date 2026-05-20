using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Application.Interfaces
{
	public interface ICampaignRepository
	{
	Task AddAsync(Campaign campaign);
	Task<List<Campaign>> GetAllAsync();
	Task<List<Campaign>> GetAllScopedAsync(List<int>? studyIds);
	Task<Campaign?> GetByIdAsync(int id);
	Task UpdateAsync(Campaign campaign);
	Task DeleteAsync(Campaign campaign);
	}
}
