using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Application.Interfaces
{
	public interface IContactAttemptRepository
	{
		Task AddAsync(ContactAttempt attempt);
		Task<List<ContactAttempt>> GetByCandidateIdAsync(int candidateId);
		Task<List<ContactAttempt>> GetAllAsync();
		Task<List<ContactAttempt>> GetAllByCandidateIdsAsync(List<int> candidateIds);
	}
}
