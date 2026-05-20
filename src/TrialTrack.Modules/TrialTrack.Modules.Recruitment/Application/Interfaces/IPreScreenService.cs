using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.Recruitment.Application.DTOs;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Application.Interfaces
{
	public interface IPreScreenService
	{
	Task AddPreScreen(CreatePreScreenRequest request);
	Task<List<PreScreen>> GetPreScreens(int candidateId);
	Task<List<PreScreen>> GetAllPreScreens(List<int>? scopedStudyIds);
	}
}
