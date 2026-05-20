using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TrialTrack.Contracts;
using TrialTrack.Contracts.Dashboard;
using TrialTrack.Contracts.Subjects;

namespace TrialTrack.Modules.Monitoring.Infrastructure.HttpClients
{
	public class StudySetupHttpClient
	{
		private readonly HttpClient _http;
		private readonly ILogger<StudySetupHttpClient> _logger;
		private readonly IHttpContextAccessor _httpContext;

		public StudySetupHttpClient(
			HttpClient http,
			ILogger<StudySetupHttpClient> logger,
			IHttpContextAccessor httpContext)
		{
			_http = http;
			_logger = logger;
			_httpContext = httpContext;
		}

		// ── Set JWT token (legacy explicit setter, kept for compatibility) ──
		public void SetToken(string? token)
		{
			if (string.IsNullOrEmpty(token)) return;
			_http.DefaultRequestHeaders.Authorization =
				new AuthenticationHeaderValue("Bearer", token);
		}

		// ── Forward caller's JWT to StudySetup ─────────────────────────────
		private void AttachAuthHeader()
		{
			var auth = _httpContext.HttpContext?.Request.Headers["Authorization"].ToString();
			if (!string.IsNullOrWhiteSpace(auth) && auth.StartsWith("Bearer "))
			{
				var token = auth.Substring("Bearer ".Length).Trim();
				_http.DefaultRequestHeaders.Authorization =
					new AuthenticationHeaderValue("Bearer", token);
			}
		}

		// ── Subject-scope filter for RBAC chain queries ────────────────────
		// Returns list of SubjectIDs the caller is allowed to see.
		// studyIds==null → caller is bypass; method returns null.
		public async Task<List<int>?> GetAccessibleSubjectIdsAsync(
			List<int>? studyIds, List<int>? siteIds)
		{
			if (studyIds == null) return null;
			if (studyIds.Count == 0) return new List<int>();

			var result = new HashSet<int>();
			foreach (var studyId in studyIds)
			{
				var subjects = await GetSubjectsByStudyIdAsync(studyId);
				foreach (var s in subjects)
				{
					int actualId = s.SubjectID > 0 ? s.SubjectID : s.Id;
					if (actualId == 0) continue;
					if (siteIds == null || siteIds.Count == 0 || siteIds.Contains(s.SiteID))
						result.Add(actualId);
				}
			}
			return result.ToList();
		}

		private async Task<List<SubjectPublicDto>> GetSubjectsByStudyIdAsync(int studyId)
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.GetAsync($"/api/subjects/{studyId}");
				if (!response.IsSuccessStatusCode) return new List<SubjectPublicDto>();

				var raw = await response.Content.ReadAsStringAsync();
				if (string.IsNullOrWhiteSpace(raw) || raw.Trim() == "null") return new List<SubjectPublicDto>();

				try
				{
					return System.Text.Json.JsonSerializer
						.Deserialize<List<SubjectPublicDto>>(
							raw,
							new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true })
						?? new List<SubjectPublicDto>();
				}
				catch (System.Text.Json.JsonException) { return new List<SubjectPublicDto>(); }
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Cannot reach StudySetup for GetSubjectsByStudyId={StudyId}", studyId);
				return new List<SubjectPublicDto>();
			}
		}

		public async Task<Dictionary<string, int>>
			GetPiUserIdsForSubjectsAsync(List<int> subjectIds)
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.PostAsJsonAsync(
					"/api/subjects/lookup-pi-users", subjectIds);
				if (!response.IsSuccessStatusCode)
					return new Dictionary<string, int>();
				var result = await response.Content
					.ReadFromJsonAsync<Dictionary<string, int>>();
				return result ?? new Dictionary<string, int>();
			}
			catch (Exception)
			{
				return new Dictionary<string, int>();
			}
		}

		public async Task<List<ScreeningCountDto>>
			GetAllScreeningsAsync()
		{
			try
			{
				AttachAuthHeader();
				var response = await _http
					.GetAsync("/api/screenings");
				_logger.LogInformation(
					"Screenings response: {Status}",
					response.StatusCode);
				if (!response.IsSuccessStatusCode)
					return new List<ScreeningCountDto>();
				return await response.Content
					.ReadFromJsonAsync<List<ScreeningCountDto>>()
					?? new List<ScreeningCountDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach StudySetup for screenings");
				return new List<ScreeningCountDto>();
			}
		}

		public async Task<List<EligibilityDecisionCountDto>>
			GetAllEligibilityDecisionsAsync()
		{
			try
			{
				AttachAuthHeader();
				var response = await _http
					.GetAsync("/api/eligibility-decisions");
				_logger.LogInformation(
					"EligibilityDecisions response: {Status}",
					response.StatusCode);
				if (!response.IsSuccessStatusCode)
					return new List<EligibilityDecisionCountDto>();
				return await response.Content
					.ReadFromJsonAsync<List<EligibilityDecisionCountDto>>()
					?? new List<EligibilityDecisionCountDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach StudySetup for eligibility-decisions");
				return new List<EligibilityDecisionCountDto>();
			}
		}

		public async Task<List<SubjectCountDto>>
			GetAllSubjectsAsync()
		{
			try
			{
				AttachAuthHeader();
				var response = await _http
					.GetAsync("/api/subjects/all");
				_logger.LogInformation(
					"Subjects response: {Status}",
					response.StatusCode);
				if (!response.IsSuccessStatusCode)
					return new List<SubjectCountDto>();
				return await response.Content
					.ReadFromJsonAsync<List<SubjectCountDto>>()
					?? new List<SubjectCountDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach StudySetup for subjects");
				return new List<SubjectCountDto>();
			}
		}
	}
}
