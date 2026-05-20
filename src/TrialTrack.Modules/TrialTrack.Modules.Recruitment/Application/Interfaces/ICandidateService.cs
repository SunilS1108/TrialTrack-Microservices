using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Contracts;
using TrialTrack.Modules.Recruitment.Application.DTOs;
using TrialTrack.Modules.Recruitment.Domain.Entities;

namespace TrialTrack.Modules.Recruitment.Application.Interfaces
{
	public interface ICandidateService
	{
		Task<int> CreateCandidate(CreateCandidateRequest request);

		Task<List<CandidateResponseDto>> GetCandidates(List<int>? scopedStudyIds);
		Task<CandidateResponseDto> GetCandidateById(int id);
		Task UpdateConsent(int id, bool consent);
		Task<IEnumerable<CandidateStudyDto>> GetCandidatesWithStudyAsync(List<int>? scopedStudyIds);

		Task UpdateCandidate(int id, UpdateCandidateRequest request);
		Task DeleteCandidate(int id);
		Task UpdateStatus(int id, string status);
		Task<RecruitmentStatsDto> GetStats(List<int>? scopedStudyIds);
	}
}
