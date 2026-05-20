using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TrialTrack.Contracts;
using TrialTrack.Contracts.Dashboard;
using TrialTrack.Contracts.Operations.Visit;

namespace TrialTrack.Modules.Monitoring.Infrastructure.HttpClients
{
	public class RecruitmentHttpClient
	{
		private readonly HttpClient _http;
		private readonly ILogger<RecruitmentHttpClient> _logger;
		private readonly IHttpContextAccessor _httpContext;

		public RecruitmentHttpClient(
			HttpClient http,
			ILogger<RecruitmentHttpClient> logger,
			IHttpContextAccessor httpContext)
		{
			_http = http;
			_logger = logger;
			_httpContext = httpContext;
		}

		// ── Set JWT token ─────────────────────────────
		public void SetToken(string? token)
		{
			if (string.IsNullOrEmpty(token)) return;
			_http.DefaultRequestHeaders.Authorization =
				new AuthenticationHeaderValue("Bearer", token);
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

		public async Task<List<CampaignNotificationDto>>
			GetCampaignsAsync()
		{
			AttachAuthHeader();
			return await _http
				.GetFromJsonAsync<List<CampaignNotificationDto>>(
					"/api/campaigns/for-notifications")
				?? new List<CampaignNotificationDto>();
		}

		public async Task<List<CandidateCountDto>>
			GetAllCandidatesAsync()
		{
			try
			{
				AttachAuthHeader();
				var response = await _http
					.GetAsync("/api/candidates");
				_logger.LogInformation(
					"Candidates response: {Status}",
					response.StatusCode);
				if (!response.IsSuccessStatusCode)
					return new List<CandidateCountDto>();
				return await response.Content
					.ReadFromJsonAsync<List<CandidateCountDto>>()
					?? new List<CandidateCountDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach Recruitment for candidates");
				return new List<CandidateCountDto>();
			}
		}

		public async Task<List<PreScreenCountDto>>
			GetAllPreScreensAsync()
		{
			try
			{
				AttachAuthHeader();
				var response = await _http
					.GetAsync("/api/prescreen");
				_logger.LogInformation(
					"PreScreens response: {Status}",
					response.StatusCode);
				if (!response.IsSuccessStatusCode)
					return new List<PreScreenCountDto>();
				return await response.Content
					.ReadFromJsonAsync<List<PreScreenCountDto>>()
					?? new List<PreScreenCountDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach Recruitment for prescreen");
				return new List<PreScreenCountDto>();
			}
		}

		public async Task<List<ContactAttemptCountDto>>
			GetAllContactAttemptsAsync()
		{
			try
			{
				AttachAuthHeader();
				var response = await _http
					.GetAsync("/api/contact-attempts");
				_logger.LogInformation(
					"ContactAttempts response: {Status}",
					response.StatusCode);
				if (!response.IsSuccessStatusCode)
					return new List<ContactAttemptCountDto>();
				return await response.Content
					.ReadFromJsonAsync<List<ContactAttemptCountDto>>()
					?? new List<ContactAttemptCountDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach Recruitment for contact-attempts");
				return new List<ContactAttemptCountDto>();
			}
		}
	}
}