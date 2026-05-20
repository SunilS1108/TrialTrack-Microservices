using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Dashboard;
using TrialTrack.Modules.Monitoring.Application.DTOs;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using TrialTrack.Modules.Monitoring.Infrastructure.HttpClients;

namespace TrialTrack.Modules.Monitoring.Application.Services
{
	public class TrialReportService : ITrialReportService
	{
		private readonly ITrialReportRepository _repository;
		private readonly IMapper _mapper;
		private readonly OperationsHttpClient _operationsHttpClient;
		private readonly RecruitmentHttpClient _recruitmentHttpClient;
		private readonly StudySetupHttpClient _studySetupHttpClient;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public TrialReportService(
			ITrialReportRepository repository,
			IMapper mapper,
			OperationsHttpClient operationsHttpClient,
			RecruitmentHttpClient recruitmentHttpClient,
			StudySetupHttpClient studySetupHttpClient,
			IHttpContextAccessor httpContextAccessor)
		{
			_repository = repository;
			_mapper = mapper;
			_operationsHttpClient = operationsHttpClient;
			_recruitmentHttpClient = recruitmentHttpClient;
			_studySetupHttpClient = studySetupHttpClient;
			_httpContextAccessor = httpContextAccessor;
		}

		public async Task<IEnumerable<TrialReportDto>>
			GetAllAsync()
		{
			var reports = await _repository.GetAllAsync();
			return _mapper.Map<IEnumerable<TrialReportDto>>(reports);
		}

		public async Task<IEnumerable<TrialReportDto>>
			GetByScopeAsync(string scope)
		{
			var reports = await _repository
				.GetByScopeAsync(scope);
			return _mapper.Map<IEnumerable<TrialReportDto>>(reports);
		}

		public async Task<TrialReportDto?> GetByIdAsync(int id)
		{
			var report = await _repository.GetByIdAsync(id);
			if (report == null) return null;
			return _mapper.Map<TrialReportDto>(report);
		}

		public async Task<TrialReportDto> CreateAsync(
			CreateTrialReportDto dto)
		{
			var report = _mapper.Map<TrialReport>(dto);
			report.CreatedAt = DateTime.UtcNow;
			var created = await _repository.CreateAsync(report);
			return _mapper.Map<TrialReportDto>(created);
		}

		public async Task<TrialReportDto?> UpdateAsync(
			int id, UpdateTrialReportDto dto)
		{
			var existing = await _repository.GetByIdAsync(id);
			if (existing == null) return null;
			_mapper.Map(dto, existing);
			existing.UpdatedAt = DateTime.UtcNow;
			var updated = await _repository.UpdateAsync(existing);
			return _mapper.Map<TrialReportDto>(updated);
		}

		public async Task<bool> DeleteAsync(int id)
		{
			return await _repository.DeleteAsync(id);
		}

		public async Task<DashboardReportDto> GetDashboardAsync()
		{
			// ── Extract token from current request ──────
			var token = _httpContextAccessor
				.HttpContext?
				.Request
				.Headers["Authorization"]
				.ToString()
				.Replace("Bearer ", "");

			// ── Forward token to all HTTP clients ───────
			_operationsHttpClient.SetToken(token);
			_recruitmentHttpClient.SetToken(token);
			_studySetupHttpClient.SetToken(token);

			// ── Fire all HTTP calls in parallel ─────────
			var candidatesTask = _recruitmentHttpClient
				.GetAllCandidatesAsync();
			var preScreensTask = _recruitmentHttpClient
				.GetAllPreScreensAsync();
			var contactsTask = _recruitmentHttpClient
				.GetAllContactAttemptsAsync();
			var screeningsTask = _studySetupHttpClient
				.GetAllScreeningsAsync();
			var decisionsTask = _studySetupHttpClient
				.GetAllEligibilityDecisionsAsync();
			var subjectsTask = _studySetupHttpClient
				.GetAllSubjectsAsync();
			var visitsTask = _operationsHttpClient
				.GetAllVisitsAsync();
			var aesTask = _operationsHttpClient
				.GetAllAEsAsync();
			var saesTask = _operationsHttpClient
				.GetAllSAEsAsync();
			var queriesTask = _operationsHttpClient
				.GetAllQueriesAsync();
			var deviationsTask = _operationsHttpClient
				.GetAllDeviationsAsync();

			await Task.WhenAll(
				candidatesTask, preScreensTask, contactsTask,
				screeningsTask, decisionsTask, subjectsTask,
				visitsTask, aesTask, saesTask,
				queriesTask, deviationsTask);

			var candidates = candidatesTask.Result;
			var preScreens = preScreensTask.Result;
			var contacts = contactsTask.Result;
			var screenings = screeningsTask.Result;
			var decisions = decisionsTask.Result;
			var subjects = subjectsTask.Result;
			var visits = visitsTask.Result;
			var aes = aesTask.Result;
			var saes = saesTask.Result;
			var queries = queriesTask.Result;
			var deviations = deviationsTask.Result;

			var totalVisits = visits.Count;
			var completedVisits = visits
				.Count(v => v.Outcome == "Completed");
			var missedVisits = visits
				.Count(v => v.Outcome == "Missed");
			var completionRate = totalVisits > 0
				? $"{Math.Round((double)completedVisits / totalVisits * 100, 1)}%"
				: "0%";

			return new DashboardReportDto
			{
				Scope = "All",
				GeneratedDate = DateTime.UtcNow,

				RecruitmentFunnel = new RecruitmentFunnelDto
				{
					TotalContactAttempts = contacts.Count,
					TotalPreScreened = preScreens.Count,
					TotalScreened = screenings.Count,
					TotalEnrolled = subjects
						.Count(s => s.Status == "Enrolled"),
					ScreenFailCount = decisions
						.Count(d => d.Decision == "NotEligible")
				},

				VisitAdherence = new VisitAdherenceDto
				{
					TotalVisits = totalVisits,
					CompletedVisits = completedVisits,
					MissedVisits = missedVisits,
					CompletionRate = completionRate
				},

				SafetyMetrics = new SafetyMetricsDto
				{
					TotalAEs = aes.Count,
					TotalSAEs = saes.Count,
					MildAEs = aes
						.Count(a => a.Severity == "Mild"),
					ModerateAEs = aes
						.Count(a => a.Severity == "Moderate"),
					SevereAEs = aes
						.Count(a => a.Severity == "Severe")
				},

				QueryMetrics = new QueryMetricsDto
				{
					TotalQueries = queries.Count,
					OpenQueries = queries
						.Count(q => q.Status == "Open"),
					AnsweredQueries = queries
						.Count(q => q.Status == "Answered"),
					ClosedQueries = queries
						.Count(q => q.Status == "Closed")
				},

				DeviationMetrics = new DeviationMetricsDto
				{
					TotalDeviations = deviations.Count,
					OpenDeviations = deviations
						.Count(d => d.Status == "Open"),
					ResolvedDeviations = deviations
						.Count(d => d.Status == "Resolved"),
					MajorDeviations = deviations
						.Count(d => d.Type == "Major"),
					MinorDeviations = deviations
						.Count(d => d.Type == "Minor")
				}
			};
		}
	}
}