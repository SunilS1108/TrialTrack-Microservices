using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Application.Interfaces
{
	public interface IPreScreenRepository
	{
		Task AddAsync(PreScreen preScreen);
		Task<List<PreScreen>> GetByCandidateIdAsync(int candidateId);
		Task<List<PreScreen>> GetAllAsync();
		Task<List<PreScreen>> GetAllByCandidateIdsAsync(List<int> candidateIds);
	}
}
