using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Recruitment.Domain.Entities;
using TrialTrack.Modules.Recruitment.Application.DTOs;

namespace TrialTrack.Modules.Recruitment.Application.Interfaces
{
	public interface IContactAttemptService
	{
		Task AddAttempt(CreateContactAttemptRequest request);
		Task<List<ContactAttempt>> GetAttempts(int candidateId);
		Task<List<ContactAttempt>> GetAllAttempts(List<int>? scopedStudyIds);
	}
}
