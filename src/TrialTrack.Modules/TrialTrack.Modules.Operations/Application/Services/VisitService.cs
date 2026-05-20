using AutoMapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Operations.Visit;
using TrialTrack.Modules.Operations.Application.DTOs;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Application.Validators;
using TrialTrack.Modules.Operations.Domain.Entities;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Operations.Application.Services
{
	public class VisitService : IVisitService
	{
		private readonly IVisitRepository _repository;
		private readonly IVisitPlanRepository _planRepository;
		private readonly IMapper _mapper;
		private readonly StudySetupHttpClient _studySetupClient;
		private readonly HttpClient _http;
		private readonly IHttpContextAccessor _httpContext;

		public VisitService(
			IVisitRepository repository,
			IVisitPlanRepository planRepository,
			IMapper mapper,
			StudySetupHttpClient studySetupClient,
			HttpClient http,
			IHttpContextAccessor httpContext)
		{
			_repository = repository;
			_planRepository = planRepository;
			_mapper = mapper;
			_studySetupClient = studySetupClient;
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

		public async Task<IEnumerable<VisitDto>> GetAllAsync()
			=> _mapper.Map<IEnumerable<VisitDto>>(await _repository.GetAllAsync());

		public async Task<IEnumerable<VisitDto>> GetAllScopedAsync(
			List<int>? scopedStudyIds, List<int>? scopedSiteIds)
		{
			// null studyIds = bypass role — return everything
			if (scopedStudyIds == null)
				return _mapper.Map<IEnumerable<VisitDto>>(await _repository.GetAllAsync());

			var subjectIds = await _studySetupClient
				.GetAccessibleSubjectIdsAsync(scopedStudyIds, scopedSiteIds);

			if (subjectIds == null || subjectIds.Count == 0)
				return Enumerable.Empty<VisitDto>();

			return _mapper.Map<IEnumerable<VisitDto>>(
				await _repository.GetBySubjectIdsAsync(subjectIds));
		}

		public async Task<IEnumerable<VisitDto>> GetBySubjectIDAsync(int subjectId)
			=> _mapper.Map<IEnumerable<VisitDto>>(await _repository.GetBySubjectIDAsync(subjectId));

		public async Task<IEnumerable<VisitDto>> GetFilteredAsync(VisitFilterDto filter)
			=> _mapper.Map<IEnumerable<VisitDto>>(await _repository.GetFilteredAsync(filter));

		public async Task<VisitDto?> GetByIdAsync(int id)
		{
			var item = await _repository.GetByIdWithDetailsAsync(id);
			return item == null ? null : _mapper.Map<VisitDto>(item);
		}

		public async Task<VisitDto> CreateAsync(CreateVisitDto dto)
		{
			// 1. Validate Subject
			var subject = await _studySetupClient.GetSubjectByIdAsync(dto.SubjectID);
			if (subject == null)
				throw new InvalidOperationException(
					$"Subject {dto.SubjectID} not found (StudySetup unreachable or subject does not exist).");

			if (!string.Equals(subject.Status, "Active", StringComparison.OrdinalIgnoreCase)
				&& !string.Equals(subject.Status, "Enrolled", StringComparison.OrdinalIgnoreCase))
				throw new InvalidOperationException(
					$"Subject {dto.SubjectID} has status '{subject.Status}'. " +
					"Visits can only be created for subjects in 'Active' or 'Enrolled' status.");

			// 2. Validate VisitPlan
			var plan = await _planRepository.GetByIdAsync(dto.VisitPlanID);
			if (plan == null)
				throw new InvalidOperationException($"VisitPlan {dto.VisitPlanID} not found.");

			// 3. Window validation
			var validation = VisitValidator.ValidateVisitWindow(dto, plan, subject.EnrollmentDate);
			if (!validation.IsValid)
				throw new ValidationException(
					string.Join("; ", validation.Errors.Select(e => e.Message)));

			var visit = _mapper.Map<Visit>(dto);
			visit.CreatedAt = DateTime.UtcNow;
			var created = await _repository.CreateAsync(visit);

			// 4. Notify Monitoring instantly
			await NotifyMonitoringAsync(created.Id, dto.SubjectID, dto.ScheduledDate);

			return _mapper.Map<VisitDto>(created);
		}

		private async Task NotifyMonitoringAsync(int visitId, int subjectId, DateTime scheduledDate)
		{
			try
			{
				// SiteCoordinator(9,10,11) + Nurse(12,13,14)
				var userIds = new[] { 9, 10, 11, 12, 13, 14 };

				var notifications = userIds.Select(userId => new
				{
					UserID = userId,
					SubjectID = (int?)subjectId,
					Message = $"New visit scheduled for Subject {subjectId} on {scheduledDate:dd MMM yyyy}",
					Category = "Visit",
					Status = "Unread",
					CreatedDate = DateTime.UtcNow
				}).ToArray();

				AttachAuthHeader();
				await _http.PostAsJsonAsync("/api/notifications/bulk-create", notifications);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[VisitNotification] Failed: {ex.Message}");
			}
		}

		public async Task<VisitDto?> UpdateStatusAsync(int id, VisitStatusTransitionDto dto)
		{
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null) return null;

			var validation = VisitValidator.ValidateStatusTransition(existing.Status, dto);
			if (!validation.IsValid)
				throw new ValidationException(
					string.Join("; ", validation.Errors.Select(e => e.Message)));

			existing.Status = dto.NewStatus;
			existing.Outcome = dto.NewOutcome;
			existing.Notes = dto.Notes ?? existing.Notes;
			if (dto.NewOutcome == VisitOutcome.Completed && dto.ActualDate.HasValue)
				existing.ActualDate = dto.ActualDate;
			existing.UpdatedAt = DateTime.UtcNow;

			return _mapper.Map<VisitDto>(await _repository.UpdateAsync(existing));
		}

		public async Task<VisitDto?> UpdateAsync(int id, UpdateVisitDto dto)
		{
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null) return null;

			if (existing.Status == VisitStatus.Locked)
				throw new InvalidOperationException($"Visit {id} is Locked and cannot be updated.");

			_mapper.Map(dto, existing);
			existing.UpdatedAt = DateTime.UtcNow;
			return _mapper.Map<VisitDto>(await _repository.UpdateAsync(existing));
		}

		public async Task<bool> DeleteAsync(int id)
			=> await _repository.DeleteAsync(id);

		public async Task<IEnumerable<VisitNotificationDto>> GetForNotificationsAsync()
		{
			var visits = await _repository.GetAllAsync();
			return visits
				.Where(v => v.Status == VisitStatus.Open)
				.Select(v => new VisitNotificationDto
				{
					VisitID = v.Id,
					SubjectID = v.SubjectID,
					ScheduledDate = v.ScheduledDate,
					Status = v.Status.ToString()
				});
		}
	}
}