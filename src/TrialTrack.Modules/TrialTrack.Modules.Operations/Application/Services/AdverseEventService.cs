using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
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
	public class AdverseEventService : IAdverseEventService
	{
		private readonly IAdverseEventRepository _repo;
		private readonly EnrollmentHttpClient _enrollmentHttpClient;
		private readonly VisitHttpClient _visitHttpClient;
		private readonly HttpClient _http;
		private readonly IHttpContextAccessor _httpContext;

		public AdverseEventService(
			IAdverseEventRepository repo,
			EnrollmentHttpClient enrollmentHttpClient,
			VisitHttpClient visitHttpClient,
			HttpClient http,
			IHttpContextAccessor httpContext)
		{
			_repo = repo;
			_enrollmentHttpClient = enrollmentHttpClient;
			_visitHttpClient = visitHttpClient;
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

		public async Task<AdverseEvent> CreateAsync(AdverseEventDTO.AdverseEventCreateRequest request)
		{
			var entity = new AdverseEvent
			{
				SubjectID = request.SubjectID,
				OnsetDate = request.OnsetDate,
				EventTerm = request.EventTerm,
				Severity = request.Severity,
				Serious = request.Serious,
				Causality = request.Causality,
				Outcome = request.Outcome,
				Narrative = request.Narrative,
				Status = request.Status
			};

			var created = await _repo.AddAsync(entity);

			// Notify Monitoring instantly after AE is created
			await NotifyMonitoringAsync(created.Id, request.SubjectID, request.EventTerm, request.Severity, request.Serious);

			return created;
		}

		private async Task NotifyMonitoringAsync(
			int aeId, int subjectId, string eventTerm,
			AESeverity severity, EventYesNo serious)
		{
			try
			{
				// Investigator(3,4,5) + CRA(15,16,17)
				var userIds = new[] { 3, 4, 5, 15, 16, 17 };

				var isSAE = serious == EventYesNo.Yes;
				var message = isSAE
					? $"🚨 Serious AE reported for Subject {subjectId} — {eventTerm} ({severity})"
					: $"New AE reported for Subject {subjectId} — {eventTerm} ({severity})";

				var notifications = userIds.Select(userId => new
				{
					UserID = userId,
					SubjectID = (int?)subjectId,
					Message = message,
					Category = "AE",
					Status = "Unread",
					CreatedDate = DateTime.UtcNow
				}).ToArray();

				AttachAuthHeader();
				await _http.PostAsJsonAsync("/api/notifications/bulk-create", notifications);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"[AENotification] Failed: {ex.Message}");
			}
		}

		public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

		public Task<IEnumerable<AdverseEvent>> GetAllAsync() => _repo.GetAllAsync();

		public Task<AdverseEvent?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

		public Task<IEnumerable<AdverseEvent>> GetBySubjectAsync(int subjectId)
			=> _repo.GetBySubjectAsync(subjectId);

		public async Task UpdateAsync(int id, AdverseEventDTO.AdverseEventUpdateRequest request)
		{
			var ent = await _repo.GetByIdAsync(id);
			if (ent == null) return;

			ent.SubjectID = request.SubjectID;
			ent.OnsetDate = request.OnsetDate;
			ent.EventTerm = request.EventTerm;
			ent.Severity = request.Severity;
			ent.Serious = request.Serious;
			ent.Causality = request.Causality;
			ent.Outcome = request.Outcome;
			ent.Narrative = request.Narrative;
			ent.Status = request.Status;
			ent.UpdatedAt = DateTime.UtcNow;

			await _repo.UpdateAsync(ent);
		}

		public async Task<IEnumerable<AEFollowUpNotificationDto>> GetFollowUpDueAsync()
		{
			var aes = await _repo.GetAllAsync();
			return aes
				.Where(ae => ae.Status == AEStatus.Open || ae.Status == AEStatus.FollowUp)
				.Select(ae => new AEFollowUpNotificationDto
				{
					AEID = ae.Id,
					SubjectID = ae.SubjectID,
					EventTerm = ae.EventTerm,
					Severity = ae.Severity,
					Serious = ae.Serious,
					Status = ae.Status.ToString()
				}).ToList();
		}

		public async Task<IEnumerable<AdverseEventSubjectDto>> GetAllWithSubjectAsync()
		{
			var adverseEvents = await _repo.GetAllAsync();
			var subjectIds = adverseEvents.Select(ae => ae.SubjectID).Distinct();
			var subjects = await _enrollmentHttpClient.GetSubjectsForIdsAsync(subjectIds);

			return adverseEvents.Select(ae =>
			{
				subjects.TryGetValue(ae.SubjectID, out var subject);
				return new AdverseEventSubjectDto
				{
					AdverseEventID = ae.Id,
					SubjectID = ae.SubjectID,
					SubjectCode = subject?.SubjectCode ?? "Unknown",
					SubjectStatus = subject?.Status ?? "Unknown",
					OnsetDate = ae.OnsetDate,
					EventTerm = ae.EventTerm,
					Severity = ae.Severity.ToString(),
					Serious = ae.Serious.ToString(),
					Causality = ae.Causality.ToString(),
					Outcome = ae.Outcome.ToString(),
					Narrative = ae.Narrative,
					Status = ae.Status.ToString(),
					CreatedAt = ae.CreatedAt,
					UpdatedAt = ae.UpdatedAt
				};
			});
		}

		public async Task<AEWithVisitValidationDto?> GetWithVisitValidationAsync(int aeId)
		{
			var ae = await _repo.GetByIdAsync(aeId);
			if (ae == null) return null;

			var completedVisits = await _visitHttpClient.GetCompletedVisitsBySubjectAsync(ae.SubjectID);
			var upcomingVisits = await _visitHttpClient.GetUpcomingVisitsBySubjectAsync(ae.SubjectID);
			var firstVisit = completedVisits.OrderBy(v => v.ScheduledDate).FirstOrDefault();

			var isOnsetDateValid = true;
			var validationMessage = "AE onset date is valid.";

			if (firstVisit != null && ae.OnsetDate.Date < firstVisit.ScheduledDate.Date)
			{
				isOnsetDateValid = false;
				validationMessage = $"AE onset date {ae.OnsetDate:yyyy-MM-dd} is before the first visit date {firstVisit.ScheduledDate:yyyy-MM-dd}. Possible data entry error.";
			}
			else if (firstVisit == null && completedVisits.Count == 0)
			{
				validationMessage = "No completed visits found for this subject.";
			}

			return new AEWithVisitValidationDto
			{
				AEID = ae.Id,
				SubjectID = ae.SubjectID,
				OnsetDate = ae.OnsetDate,
				EventTerm = ae.EventTerm,
				Severity = ae.Severity.ToString(),
				Causality = ae.Causality.ToString(),
				Outcome = ae.Outcome.ToString(),
				Narrative = ae.Narrative ?? string.Empty,
				Status = ae.Status.ToString(),
				FirstVisitDate = firstVisit?.ScheduledDate,
				CompletedVisitCount = completedVisits.Count,
				UpcomingVisitCount = upcomingVisits.Count,
				IsOnsetDateValid = isOnsetDateValid,
				ValidationMessage = validationMessage
			};
		}
	}
}