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
	public class OperationsHttpClient
	{
		private readonly HttpClient _http;
		private readonly ILogger<OperationsHttpClient> _logger;
		private readonly IHttpContextAccessor _httpContext;

		public OperationsHttpClient(
			HttpClient http,
			ILogger<OperationsHttpClient> logger,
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

		// ── Notification endpoints ────────────────────
		public async Task<List<VisitNotificationDto>>
			GetVisitsAsync()
		{
			try
			{
				AttachAuthHeader();
				return await _http
					.GetFromJsonAsync<List<VisitNotificationDto>>(
						"/api/visits/for-notifications")
					?? new List<VisitNotificationDto>();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex,
					"Cannot reach Operations for visit notifications");
				return new List<VisitNotificationDto>();
			}
		}

		public async Task<List<AEFollowUpNotificationDto>>
			GetAEsAsync()
		{
			try
			{
				AttachAuthHeader();
				return await _http
					.GetFromJsonAsync<List<AEFollowUpNotificationDto>>(
						"/api/adverse-events/for-notifications")
					?? new List<AEFollowUpNotificationDto>();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex,
					"Cannot reach Operations for AE notifications");
				return new List<AEFollowUpNotificationDto>();
			}
		}

		public async Task<List<QueryNotificationDto>>
			GetQueriesAsync()
		{
			try
			{
				AttachAuthHeader();
				return await _http
					.GetFromJsonAsync<List<QueryNotificationDto>>(
						"/api/data-queries/for-notifications")
					?? new List<QueryNotificationDto>();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex,
					"Cannot reach Operations for query notifications");
				return new List<QueryNotificationDto>();
			}
		}

		// ── Dashboard aggregate endpoints ─────────────
		public async Task<List<VisitCountDto>>
			GetAllVisitsAsync()
		{
			try
			{
				AttachAuthHeader();
				var r = await _http.GetAsync("/api/visits");
				_logger.LogInformation(
					"Visits response: {Status}", r.StatusCode);
				return r.IsSuccessStatusCode
					? await r.Content
						.ReadFromJsonAsync<List<VisitCountDto>>()
						?? new()
					: new();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach Operations for visits");
				return new();
			}
		}

		public async Task<List<AECountDto>>
			GetAllAEsAsync()
		{
			try
			{
				AttachAuthHeader();
				var r = await _http
					.GetAsync("/api/adverse-events");
				_logger.LogInformation(
					"AEs response: {Status}", r.StatusCode);
				return r.IsSuccessStatusCode
					? await r.Content
						.ReadFromJsonAsync<List<AECountDto>>()
						?? new()
					: new();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach Operations for AEs");
				return new();
			}
		}

		public async Task<List<SAECountDto>>
			GetAllSAEsAsync()
		{
			try
			{
				AttachAuthHeader();
				var r = await _http
					.GetAsync("/api/sae-reports");
				_logger.LogInformation(
					"SAEs response: {Status}", r.StatusCode);
				return r.IsSuccessStatusCode
					? await r.Content
						.ReadFromJsonAsync<List<SAECountDto>>()
						?? new()
					: new();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach Operations for SAEs");
				return new();
			}
		}

		public async Task<List<QueryCountDto>>
			GetAllQueriesAsync()
		{
			try
			{
				AttachAuthHeader();
				var r = await _http
					.GetAsync("/api/data-queries");
				_logger.LogInformation(
					"Queries response: {Status}", r.StatusCode);
				return r.IsSuccessStatusCode
					? await r.Content
						.ReadFromJsonAsync<List<QueryCountDto>>()
						?? new()
					: new();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach Operations for queries");
				return new();
			}
		}

		public async Task<List<DeviationCountDto>>
			GetAllDeviationsAsync()
		{
			try
			{
				AttachAuthHeader();
				var r = await _http
					.GetAsync("/api/deviations");
				_logger.LogInformation(
					"Deviations response: {Status}", r.StatusCode);
				return r.IsSuccessStatusCode
					? await r.Content
						.ReadFromJsonAsync<List<DeviationCountDto>>()
						?? new()
					: new();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach Operations for deviations");
				return new();
			}
		}
	}
}