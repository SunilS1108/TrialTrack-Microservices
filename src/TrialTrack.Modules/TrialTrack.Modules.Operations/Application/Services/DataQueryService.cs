using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.Contracts;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.Services
{
	public class DataQueryService : IDataQueryService
	{
		private readonly IDataQueryRepository _repository;
		private readonly IMapper _mapper;
		private readonly StudySetupHttpClient _studySetupHttpClient;
		private readonly HttpClient _http;
		private readonly IHttpContextAccessor _httpContext;

		public DataQueryService(
			IDataQueryRepository repository,
			IMapper mapper,
			StudySetupHttpClient studySetupHttpClient,
			HttpClient http,
			IHttpContextAccessor httpContext)
		{
			_repository = repository;
			_mapper = mapper;
			_studySetupHttpClient = studySetupHttpClient;
			_http = http;
			_httpContext = httpContext;
		}

		private void AttachAuthHeader()
		{
			var auth = _httpContext.HttpContext?.Request.Headers["Authorization"]
				.ToString();
			if (!string.IsNullOrWhiteSpace(auth) && auth.StartsWith("Bearer "))
			{
				var token = auth.Substring("Bearer ".Length).Trim();
				_http.DefaultRequestHeaders.Authorization =
					new AuthenticationHeaderValue("Bearer", token);
			}
		}

		public async Task<IEnumerable<DataQueryDto>> GetAllAsync()
		{
			var queries = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<DataQueryDto>>(queries);
		}

		public async Task<IEnumerable<DataQueryDto>> GetBySubjectIDAsync(int subjectId)
		{
			var queries = await _repository.GetBySubjectIDAsync(subjectId);
			return _mapper.Map<IEnumerable<DataQueryDto>>(queries);
		}

		public async Task<IEnumerable<DataQueryDto>> GetByVisitIDAsync(int visitId)
		{
			var queries = await _repository.GetByVisitIDAsync(visitId);
			return _mapper.Map<IEnumerable<DataQueryDto>>(queries);
		}

		public async Task<DataQueryDto?> GetByIdAsync(int id)
		{
			var query = await _repository.GetByIdAsync(id);
			if (query == null) return null;
			return _mapper.Map<DataQueryDto>(query);
		}

		public async Task<DataQueryDto> CreateAsync(CreateDataQueryDto dto)
		{
			var query = _mapper.Map<DataQuery>(dto);
			query.CreatedAt = DateTime.UtcNow;
			var created = await _repository.CreateAsync(query);

			// Notify Monitoring instantly after query is created
			await NotifyMonitoringAsync(created.Id, dto.SubjectID, dto.Question, dto.RaisedBy);

			return _mapper.Map<DataQueryDto>(created);
		}

		private async Task NotifyMonitoringAsync(
			int queryId, int subjectId, string question, string raisedBy)
		{
			try
			{
				// Investigator(3,4,5) + CRA(15,16,17) + DataManager(18,19,20)
				var userIds = new[] { 3, 4, 5, 15, 16, 17, 18, 19, 20 };

				var message = $"New data query raised for Subject {subjectId} — \"{question}\" by {raisedBy}";

				var notifications = userIds.Select(userId => new
				{
					UserID = userId,
					SubjectID = (int?)subjectId,
					Message = message,
					Category = "Query",
					Status = "Unread",
					CreatedDate = DateTime.UtcNow
				}).ToArray();

				AttachAuthHeader();
				await _http.PostAsJsonAsync("/api/notifications/bulk-create", notifications);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[QueryNotification] Failed: {ex.Message}");
			}
		}

		public async Task<DataQueryDto?> UpdateAsync(int id, UpdateDataQueryDto dto)
		{
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null) return null;
			_mapper.Map(dto, existing);
			existing.UpdatedAt = DateTime.UtcNow;
			var updated = await _repository.UpdateAsync(existing);
			return _mapper.Map<DataQueryDto>(updated);
		}

		public async Task<bool> DeleteAsync(int id)
			=> await _repository.DeleteAsync(id);

		public async Task<IEnumerable<QueryNotificationDto>> GetForNotificationsAsync()
		{
			var queries = await _repository.GetAllAsync();
			return queries
				.Where(q => q.Status == QueryStatus.Open || q.Status == QueryStatus.Answered)
				.Select(q => new QueryNotificationDto
				{
					QueryID = q.Id,
					SubjectID = q.SubjectID,
					RaisedBy = q.RaisedBy,
					RaisedDate = q.RaisedDate,
					Status = q.Status,
					AssignedPerson = q.Status == QueryStatus.Open
						? "DataManager"
						: q.RaisedBy
				}).ToList();
		}

		public async Task<IEnumerable<DataQuerySubjectDto>> GetAllWithSubjectAsync()
		{
			var queries = await _repository.GetAllAsync();
			var subjects = await _studySetupHttpClient.GetAllSubjectsAsync();

			return queries.Select(q =>
			{
				var subject = subjects.GetValueOrDefault(q.SubjectID);
				return new DataQuerySubjectDto
				{
					QueryID = q.Id,
					SubjectID = q.SubjectID,
					VisitID = q.VisitID,
					SubjectCode = subject?.SubjectCode ?? "Unknown",
					FieldRef = q.FieldRef,
					Question = q.Question,
					RaisedBy = q.RaisedBy,
					RaisedDate = q.RaisedDate,
					Response = q.Response,
					RespondedBy = q.RespondedBy,
					RespondedDate = q.RespondedDate,
					Status = q.Status.ToString(),
					CreatedAt = q.CreatedAt,
					UpdatedAt = q.UpdatedAt
				};
			});
		}

		public async Task<DataQuerySubjectDto?> GetByIdWithSubjectAsync(int id)
		{
			var query = await _repository.GetByIdAsync(id);
			if (query == null) return null;

			var subject = await _studySetupHttpClient.GetSubjectByIdAsync(query.SubjectID);
			return new DataQuerySubjectDto
			{
				QueryID = query.Id,
				SubjectID = query.SubjectID,
				VisitID = query.VisitID,
				SubjectCode = subject?.SubjectCode ?? "Unknown",
				FieldRef = query.FieldRef,
				Question = query.Question,
				RaisedBy = query.RaisedBy,
				RaisedDate = query.RaisedDate,
				Response = query.Response,
				RespondedBy = query.RespondedBy,
				RespondedDate = query.RespondedDate,
				Status = query.Status.ToString(),
				CreatedAt = query.CreatedAt,
				UpdatedAt = query.UpdatedAt
			};
		}

		public async Task<IEnumerable<DataQueryVisitDto>> GetAllWithVisitAsync()
		{
			var queries = await _repository.GetAllWithVisitAsync();
			var subjects = await _studySetupHttpClient.GetAllSubjectsAsync();

			return queries.Select(q =>
			{
				var subject = subjects.GetValueOrDefault(q.SubjectID);
				return new DataQueryVisitDto
				{
					QueryID = q.Id,
					SubjectID = q.SubjectID,
					VisitID = q.VisitID,
					SubjectCode = subject?.SubjectCode ?? "Unknown",
					VisitScheduledDate = q.Visit?.ScheduledDate,
					VisitActualDate = q.Visit?.ActualDate,
					VisitOutcome = q.Visit?.Outcome.ToString() ?? "Unknown",
					VisitStatus = q.Visit?.Status.ToString() ?? "Unknown",
					FieldRef = q.FieldRef,
					Question = q.Question,
					RaisedBy = q.RaisedBy,
					RaisedDate = q.RaisedDate,
					Response = q.Response,
					RespondedBy = q.RespondedBy,
					RespondedDate = q.RespondedDate,
					Status = q.Status.ToString(),
					CreatedAt = q.CreatedAt,
					UpdatedAt = q.UpdatedAt
				};
			});
		}

		public async Task<DataQueryVisitDto?> GetByIdWithVisitAsync(int id)
		{
			var query = await _repository.GetByIdWithVisitAsync(id);
			if (query == null) return null;

			var subject = await _studySetupHttpClient.GetSubjectByIdAsync(query.SubjectID);
			return new DataQueryVisitDto
			{
				QueryID = query.Id,
				SubjectID = query.SubjectID,
				VisitID = query.VisitID,
				SubjectCode = subject?.SubjectCode ?? "Unknown",
				VisitScheduledDate = query.Visit?.ScheduledDate,
				VisitActualDate = query.Visit?.ActualDate,
				VisitOutcome = query.Visit?.Outcome.ToString() ?? "Unknown",
				VisitStatus = query.Visit?.Status.ToString() ?? "Unknown",
				FieldRef = query.FieldRef,
				Question = query.Question,
				RaisedBy = query.RaisedBy,
				RaisedDate = query.RaisedDate,
				Response = query.Response,
				RespondedBy = query.RespondedBy,
				RespondedDate = query.RespondedDate,
				Status = query.Status.ToString(),
				CreatedAt = query.CreatedAt,
				UpdatedAt = query.UpdatedAt
			};
		}
	}
}