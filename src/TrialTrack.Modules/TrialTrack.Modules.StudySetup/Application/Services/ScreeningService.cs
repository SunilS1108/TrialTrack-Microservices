using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TrialTrack.Contracts;
using TrialTrack.Modules.StudySetup.Application.DTOs;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Domain.Entities;
using TrialTrack.Modules.StudySetup.Infrastructure.HttpClients;

namespace TrialTrack.Modules.StudySetup.Application.Services
{
	public class ScreeningService : IScreeningService
	{
		private readonly IScreeningRepository _repository;
		private readonly IMapper _mapper;
		private readonly StudyScreeningHttpClient _screeningHttpClient;
		private readonly RecruitmentHttpClient _recruitmentClient;

		public ScreeningService(IScreeningRepository repository, IMapper mapper, StudyScreeningHttpClient studyScreeningHttpClient, RecruitmentHttpClient recruitmentHttpClient)
		{
			_repository = repository;
			_mapper = mapper;
			_screeningHttpClient = studyScreeningHttpClient;
			_recruitmentClient = recruitmentHttpClient;
		}

		public async Task<IEnumerable<ScreeningDto>> GetAllAsync()
		{
			var screenings = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<ScreeningDto>>(screenings);
		}

		public async Task<IEnumerable<ScreeningDto>> GetByStudyIDAsync(int studyId)
		{
			var screenings = await _repository.GetByStudyIDAsync(studyId);
			return _mapper.Map<IEnumerable<ScreeningDto>>(screenings);
		}

		public async Task<IEnumerable<ScreeningDto>> GetBySiteIDAsync(int siteId)
		{
			var screenings = await _repository.GetBySiteIDAsync(siteId);
			return _mapper.Map<IEnumerable<ScreeningDto>>(screenings);
		}

		public async Task<IEnumerable<ScreeningDto>> GetByCandidateIDAsync(int candidateId)
		{
			var screenings = await _repository.GetByCandidateIDAsync(candidateId);
			return _mapper.Map<IEnumerable<ScreeningDto>>(screenings);
		}

		public async Task<ScreeningDto?> GetByIdAsync(int id)
		{
			var screening = await _repository.GetByIdAsync(id);
			if (screening == null) return null;
			return _mapper.Map<ScreeningDto>(screening);
		}

		public async Task<ScreeningDto> CreateAsync(CreateScreeningDto dto)
		{
			var screening = _mapper.Map<Screening>(dto);
			screening.CreatedAt = DateTime.UtcNow;
			var created = await _repository.CreateAsync(screening);
			return _mapper.Map<ScreeningDto>(created);
		}

		public async Task<ScreeningDto?> UpdateAsync(int id, UpdateScreeningDto dto)
		{
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null) return null;
			_mapper.Map(dto, existing);
			existing.UpdatedAt = DateTime.UtcNow;
			var updated = await _repository.UpdateAsync(existing);
			return _mapper.Map<ScreeningDto>(updated);
		}

		public async Task<bool> DeleteAsync(int id)
		{
			return await _repository.DeleteAsync(id);
		}

		public async Task<ScreeningWithStudySiteDto?>
			GetScreeningWithStudySiteAsync(
				int screeningId)
		{
			var screening = await _repository
				.GetByIdAsync(screeningId);

			if (screening == null)
				return null;


			var study = await _screeningHttpClient
				.GetStudyByIdAsync(screening.StudyID);


			var site = await _screeningHttpClient
				.GetSiteByIdAsync(screening.SiteID);


			return new ScreeningWithStudySiteDto
			{
				ScreeningID = screening.Id,
				CandidateID = screening.CandidateID,
				StudyID = screening.StudyID,
				SiteID = screening.SiteID,
				VisitDate = screening.VisitDate,
				AssessorUserID = screening.AssessorUserID,
				Status = screening.Status
								.ToString(),

				ProtocolNo = study?.ProtocolNo
								 ?? string.Empty,
				StudyTitle = study?.Title
								 ?? string.Empty,
				StudyPhase = study?.Phase
								 ?? string.Empty,
				StudyIndication = study?.Indication
								 ?? string.Empty,
				StudyStatus = study?.Status
								 ?? string.Empty,

				SiteCode = site?.SiteCode
								 ?? string.Empty,
				SiteName = site?.Name
								 ?? string.Empty,
				SiteStatus = site?.Status
								 ?? string.Empty
			};
		}


		public async Task<ScreeningWithCandidateResponseDto?>GetScreeningWithCandidateAsync(int screeningId)
		{
			var screening = await _repository
				.GetByIdAsync(screeningId);

			if (screening == null)
				return null;

			var candidate = await _recruitmentClient
				.GetCandidateByIdAsync(
					screening.CandidateID);

			if (candidate == null)
				return null;

			return new ScreeningWithCandidateResponseDto
			{
				
				ScreeningID = screening.Id,
				CandidateID = screening.CandidateID,
				StudyID = screening.StudyID,
				SiteID = screening.SiteID,
				VisitDate = screening.VisitDate,
				AssessorUserID = screening.AssessorUserID,
				ScreeningStatus = screening.Status
								 .ToString(),

				
				CandidateName = candidate.Name,
				CandidateDOB = candidate.DOB,
				CandidateGender = candidate.Gender,
				CandidateContactInfo = candidate.ContactInfo,
				ReferralSource = candidate.ReferralSource,
				ConsentToContact = candidate.ConsentToContact,
				CandidateStatus = candidate.Status
			};
		}

		public async Task<IEnumerable<ScreeningListItemDto>>GetScreeningListByStudyAsync(int studyId)
		{
			var screenings = await _repository
				.GetByStudyIDAsync(studyId);

			var screeningList = screenings.ToList();

			if (screeningList.Count == 0)
				return Enumerable
					.Empty<ScreeningListItemDto>();

			var candidates = await _recruitmentClient
				.GetCandidatesForScreeningAsync(
					studyId);

			var candidateLookup = candidates
				.Where(c => c.CandidateID > 0)
				.GroupBy(c => c.CandidateID)
				.ToDictionary(
					g => g.Key,
					g => g.First());

			return screeningList.Select(s =>
			{
				candidateLookup.TryGetValue(
					s.CandidateID, out var candidate);

				return new ScreeningListItemDto
				{
					ScreeningID = s.Id,
					CandidateID = s.CandidateID,
					StudyID = s.StudyID,
					SiteID = s.SiteID,
					VisitDate = s.VisitDate,
					ScreeningStatus = s.Status
									  .ToString(),
					CandidateName = candidate?.Name
									  ?? string.Empty,
					CandidateStatus = candidate?.Status
									  ?? string.Empty
				};
			});
		}

	}
}
