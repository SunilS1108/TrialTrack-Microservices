using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Contracts;
using TrialTrack.Modules.Recruitment.Application.DTOs;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Modules.Recruitment.Domain.Entities;
using TrialTrack.Modules.Recruitment.Infrastructure.HttpClients;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Recruitment.Application.Services
{
	public class CandidateService : ICandidateService
	{
		private readonly ICandidateRepository _repository;
		private readonly StudySetupHttpClient _studySetupHttpClient;

		public CandidateService(ICandidateRepository repository, StudySetupHttpClient studySetupHttpClient)
		{
			_repository = repository;
			_studySetupHttpClient = studySetupHttpClient;
		}

		public async Task<int> CreateCandidate(CreateCandidateRequest request)
		{
			var candidate = new Candidate
			{
				StudyID = request.StudyID,
				CampaignID = request.CampaignID,
				Name = request.Name,
				DOB = request.DOB,
				Gender = request.Gender,
				ContactInfo = request.ContactInfo,
				ReferralSource = request.ReferralSource,
				ConsentToContact = request.ConsentToContact,
				Status = CandidateStatus.New
			};
			await _repository.AddAsync(candidate);
			return candidate.Id;
		}
		public async Task<List<CandidateResponseDto>> GetCandidates(List<int>? scopedStudyIds)
		{
			var candidates = await _repository.GetAllScopedAsync(scopedStudyIds);
			return candidates.Select(ToDto).ToList();
		}

		public async Task<CandidateResponseDto> GetCandidateById(int id)
		{
			var candidate = await _repository.GetByIdAsync(id);
			if (candidate == null) throw new Exception("Candidate not found");
			return ToDto(candidate);
		}

		private static CandidateResponseDto ToDto(Candidate c) => new CandidateResponseDto
		{
			CandidateId      = c.Id,
			StudyId          = c.StudyID,
			CampaignId       = c.CampaignID,
			CampaignName     = c.Campaign?.Name,
			Name             = c.Name,
			Dob              = c.DOB,
			Gender           = c.Gender,
			ContactInfo      = c.ContactInfo,
			ReferralSource   = c.ReferralSource,
			ConsentToContact = c.ConsentToContact,
			Status           = c.Status.ToString(),
			CreatedDate      = c.CreatedAt
		};

		public async Task UpdateConsent(int id,bool consent)
		{
          var candidate = await _repository.GetByIdAsync(id);
		  if(candidate==null)
		  {
	     throw new Exception("Candidate not found");
			}
			candidate.ConsentToContact = consent;
			await _repository.UpdateAsync(candidate);
		}
		public async Task<IEnumerable<CandidateStudyDto>> GetCandidatesWithStudyAsync(List<int>? scopedStudyIds)
		{
			// 1. get all candidates from RecruitmentDb (filtered by scope)
			var candidates = await _repository.GetAllScopedAsync(scopedStudyIds);

			// 2. ONE call to get all studies from StudySetup
			// GET https://localhost:5002/api/studies
			var studies = await _studySetupHttpClient.GetAllStudiesAsync();

			// 3. merge candidates + studies
			return candidates.Select(c =>
			{
				var study = studies.GetValueOrDefault(c.StudyID);
				return new CandidateStudyDto
				{
					CandidateID = c.Id,
					StudyID = c.StudyID,
					StudyTitle = study?.Title ?? "Unknown",
					Name = c.Name,
					DOB = c.DOB,
					Gender = c.Gender,
					ContactInfo = c.ContactInfo,
					ReferralSource = c.ReferralSource,
					ConsentToContact = c.ConsentToContact,
					Status = c.Status.ToString()
				};
			});
		}

		public async Task UpdateCandidate(int id, UpdateCandidateRequest request)
		{
			var candidate = await _repository.GetByIdAsync(id);
			if (candidate == null) throw new Exception("Candidate not found");

			candidate.CampaignID = request.CampaignID;
			candidate.Name = request.Name;
			candidate.DOB = request.DOB;
			candidate.Gender = request.Gender;
			candidate.ContactInfo = request.ContactInfo;
			candidate.ReferralSource = request.ReferralSource;
			candidate.ConsentToContact = request.ConsentToContact;
			if (Enum.TryParse<CandidateStatus>(request.Status, out var status))
				candidate.Status = status;

			await _repository.UpdateAsync(candidate);
		}

		public async Task DeleteCandidate(int id)
		{
			var candidate = await _repository.GetByIdAsync(id);
			if (candidate == null) throw new Exception("Candidate not found");
			await _repository.DeleteAsync(candidate);
		}

		public async Task UpdateStatus(int id, string status)
		{
			var candidate = await _repository.GetByIdAsync(id);
			if (candidate == null) throw new Exception("Candidate not found");
			if (Enum.TryParse<CandidateStatus>(status, out var parsed))
				candidate.Status = parsed;
			await _repository.UpdateAsync(candidate);
		}

		public async Task<RecruitmentStatsDto> GetStats(List<int>? scopedStudyIds)
		{
			var all = await _repository.GetAllScopedAsync(scopedStudyIds);
			return new RecruitmentStatsDto
			{
				Total = all.Count,
				NewCount = all.Count(c => c.Status == CandidateStatus.New),
				PreScreenCount = all.Count(c => c.Status == CandidateStatus.PreScreen),
				ScreeningCount = all.Count(c => c.Status == CandidateStatus.Screening),
				EnrolledCount = all.Count(c => c.Status == CandidateStatus.Enrolled),
				ScreenFailCount = all.Count(c => c.Status == CandidateStatus.ScreenFail),
				WithdrawnCount = all.Count(c => c.Status == CandidateStatus.Withdrawn)
			};
		}

	}
}
