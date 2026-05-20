// ─────────────────────────────────────────────────────────────────────────────
// FILE: TrialTrack.Modules.Monitoring/Infrastructure/HttpClients/ConsentHttpClient.cs
// NEW FILE — add to project
// ─────────────────────────────────────────────────────────────────────────────

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TrialTrack.Contracts.Operations.Visit;

namespace TrialTrack.Modules.Monitoring.Infrastructure.HttpClients
{
	public class ConsentHttpClient
	{
		private readonly HttpClient _http;
		private readonly ILogger<ConsentHttpClient> _logger;
		private readonly IHttpContextAccessor _httpContext;

		public ConsentHttpClient(HttpClient http, ILogger<ConsentHttpClient> logger, IHttpContextAccessor httpContext)
		{
			_http = http;
			_logger = logger;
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

		// GET api/consentrecord/for-notifications
		// Returns Expired / Withdrawn consent records that need re-consent
		public async Task<List<ConsentNotificationDto>> GetConsentsDueAsync()
		{
			try
			{
				AttachAuthHeader();
				return await _http.GetFromJsonAsync<List<ConsentNotificationDto>>(
					"/api/consentrecord/for-notifications")
					?? new List<ConsentNotificationDto>();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Cannot reach StudySetup for consent notifications");
				return new List<ConsentNotificationDto>();
			}
		}
	}
}
