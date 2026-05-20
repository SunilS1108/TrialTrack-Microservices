using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Application.Interfaces
{
	public interface ICandidateRepository
	{
		
			Task AddAsync(Candidate candidate);
		    Task<Candidate> GetByPhoneAndDob(string phone, DateTime dob);
		    Task<List<Candidate>> GetAllAsync();
		    Task<List<Candidate>> GetAllScopedAsync(List<int>? studyIds);

		    Task<Candidate> GetByIdAsync(int id);
		    Task UpdateAsync(Candidate candidate);

		    Task DeleteAsync(Candidate candidate);

	}
}
