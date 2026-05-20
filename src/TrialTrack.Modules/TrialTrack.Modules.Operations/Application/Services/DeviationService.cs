using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;

namespace TrialTrack.Modules.Operations.Application.Services
{
	public class DeviationService : IDeviationService
	{
		private readonly IDeviationRepository _repository;
		private readonly StudySetupHttpClient _studySetupClient;
		private readonly IMapper _mapper;

		public DeviationService(IDeviationRepository repository, StudySetupHttpClient studySetupHttpClient, IMapper mapper)
		{
			_repository = repository;
			_studySetupClient = studySetupHttpClient;
			_mapper = mapper;
		}

		public async Task<IEnumerable<DeviationDto>> GetAllAsync()
		{
			var deviations = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<DeviationDto>>(deviations);
		}

		public async Task<IEnumerable<DeviationDto>> GetBySubjectIDAsync(int subjectId)
		{
			var deviations = await _repository.GetBySubjectIDAsync(subjectId);
			return _mapper.Map<IEnumerable<DeviationDto>>(deviations);
		}

		public async Task<IEnumerable<DeviationDto>> GetByVisitIDAsync(int visitId)
		{
			var deviations = await _repository.GetByVisitIDAsync(visitId);
			return _mapper.Map<IEnumerable<DeviationDto>>(deviations);
		}

		public async Task<DeviationDto?> GetByIdAsync(int id)
		{
			var deviation = await _repository.GetByIdAsync(id);
			if (deviation == null) return null;
			return _mapper.Map<DeviationDto>(deviation);
		}

		public async Task<DeviationDto> CreateAsync(CreateDeviationDto dto)
		{
			var deviation = _mapper.Map<Deviation>(dto);
			deviation.CreatedAt = DateTime.UtcNow;
			var created = await _repository.CreateAsync(deviation);
			return _mapper.Map<DeviationDto>(created);
		}

		public async Task<DeviationDto?> UpdateAsync(int id, UpdateDeviationDto dto)
		{
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null) return null;
			_mapper.Map(dto, existing);
			existing.UpdatedAt = DateTime.UtcNow;
			var updated = await _repository.UpdateAsync(existing);
			return _mapper.Map<DeviationDto>(updated);
		}

		public async Task<bool> DeleteAsync(int id)
		{
			return await _repository.DeleteAsync(id);
		}
		// ── new — interservice communication ─────────────────────────────────

		// GET /api/deviations/with-subject
		// calls GetAllSubjectsAsync → GET /api/subjects
		public async Task<IEnumerable<DeviationSubjectDto>> GetAllWithSubjectAsync()
		{
			// 1. get all deviations from OperationsDb
			var deviations = await _repository.GetAllAsync();

			// 2. GET /api/subjects → all subjects as dictionary
			var subjects = await _studySetupClient.GetAllSubjectsAsync();

			// 3. merge
			return deviations.Select(d =>
			{
				var subject = subjects.GetValueOrDefault(d.SubjectID);
				return new DeviationSubjectDto
				{
					DeviationID = d.Id,
					SubjectID = d.SubjectID,
					VisitID = d.VisitID,
					SubjectCode = subject?.SubjectCode ?? "Unknown",
					Type = d.Type.ToString(),
					Description = d.Description,
					Impact = d.Impact.ToString(),
					Date = d.Date,
					ReportedBy = d.ReportedBy,
					Status = d.Status.ToString(),
					CreatedAt = d.CreatedAt,
					UpdatedAt = d.UpdatedAt
				};
			});
		}

		// GET /api/deviations/{id}/with-subject
		// calls GetSubjectByIdAsync → GET /api/Subject/detail/{subjectId}
		public async Task<DeviationSubjectDto?> GetByIdWithSubjectAsync(int id)
		{
			// 1. get single deviation from OperationsDb
			var deviation = await _repository.GetByIdAsync(id);
			if (deviation == null) return null;

			// 2. GET /api/Subject/detail/{subjectId} → single subject
			var subject = await _studySetupClient
				.GetSubjectByDetailIdAsync(deviation.SubjectID);

			// 3. return enriched
			return new DeviationSubjectDto
			{
				DeviationID = deviation.Id,
				SubjectID = deviation.SubjectID,
				VisitID = deviation.VisitID,
				SubjectCode = subject?.SubjectCode ?? "Unknown",
				Type = deviation.Type.ToString(),
				Description = deviation.Description,
				Impact = deviation.Impact.ToString(),
				Date = deviation.Date,
				ReportedBy = deviation.ReportedBy,
				Status = deviation.Status.ToString(),
				CreatedAt = deviation.CreatedAt,
				UpdatedAt = deviation.UpdatedAt
			};
		}
		// uses GetAllWithVisitAsync from repo
		public async Task<IEnumerable<DeviationVisitDto>> GetAllWithVisitAsync()
		{
			var deviations = await _repository.GetAllWithVisitAsync();
			var subjects = await _studySetupClient.GetAllSubjectsAsync();

			return deviations.Select(d =>
			{
				var subject = subjects.GetValueOrDefault(d.SubjectID);
				return new DeviationVisitDto
				{
					DeviationID = d.Id,
					SubjectID = d.SubjectID,
					VisitID = d.VisitID,
					SubjectCode = subject?.SubjectCode ?? "Unknown",
					VisitScheduledDate = d.Visit?.ScheduledDate,
					VisitActualDate = d.Visit?.ActualDate,
					VisitOutcome = d.Visit?.Outcome.ToString() ?? "Unknown",
					VisitStatus = d.Visit?.Status.ToString() ?? "Unknown",
					Type = d.Type.ToString(),
					Description = d.Description,
					Impact = d.Impact.ToString(),
					Date = d.Date,
					ReportedBy = d.ReportedBy,
					Status = d.Status.ToString(),
					CreatedAt = d.CreatedAt,
					UpdatedAt = d.UpdatedAt
				};
			});
		}

		public async Task<DeviationVisitDto?> GetByIdWithVisitAsync(int id)
		{
			var deviation = await _repository.GetByIdWithVisitAsync(id);
			if (deviation == null) return null;

			var subject = await _studySetupClient
				.GetSubjectByIdAsync(deviation.SubjectID);

			return new DeviationVisitDto
			{
				DeviationID = deviation.Id,
				SubjectID = deviation.SubjectID,
				VisitID = deviation.VisitID,
				SubjectCode = subject?.SubjectCode ?? "Unknown",
				VisitScheduledDate = deviation.Visit?.ScheduledDate,
				VisitActualDate = deviation.Visit?.ActualDate,
				VisitOutcome = deviation.Visit?.Outcome.ToString() ?? "Unknown",
				VisitStatus = deviation.Visit?.Status.ToString() ?? "Unknown",
				Type = deviation.Type.ToString(),
				Description = deviation.Description,
				Impact = deviation.Impact.ToString(),
				Date = deviation.Date,
				ReportedBy = deviation.ReportedBy,
				Status = deviation.Status.ToString(),
				CreatedAt = deviation.CreatedAt,
				UpdatedAt = deviation.UpdatedAt
			};
		}
	}	
}
