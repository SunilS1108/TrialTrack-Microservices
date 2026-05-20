using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TrialTrack.Contracts.Studies;

namespace TrialTrack.Modules.Recruitment.Infrastructure.HttpClients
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

		// Forward the caller's JWT to StudySetup so [Authorize] passes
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

		// Defensive deserialization — handles empty/null bodies gracefully
		private static async Task<T?> SafeReadAsync<T>(HttpResponseMessage response) where T : class
		{
			var raw = await response.Content.ReadAsStringAsync();
			if (string.IsNullOrWhiteSpace(raw) || raw.Trim() == "null")
				return null;

			try
			{
				return System.Text.Json.JsonSerializer.Deserialize<T>(
					raw,
					new System.Text.Json.JsonSerializerOptions
					{
						PropertyNameCaseInsensitive = true
					});
			}
			catch (System.Text.Json.JsonException)
			{
				return null;
			}
		}

		// GET https://localhost:5002/api/studies
		public async Task<Dictionary<int, StudyDto>> GetAllStudiesAsync()
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.GetAsync("/api/studies");

				if (!response.IsSuccessStatusCode)
				{
					_logger.LogWarning("StudySetup returned {StatusCode} for GetAllStudies",
						response.StatusCode);
					return new Dictionary<int, StudyDto>();
				}

				var studies = await SafeReadAsync<List<StudyDto>>(response);

				return studies?.ToDictionary(s => s.StudyID)
					?? new Dictionary<int, StudyDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex, "Cannot reach StudySetup for GetAllStudies");
				return new Dictionary<int, StudyDto>();
			}
			catch (TaskCanceledException ex)
			{
				_logger.LogError(ex, "Timeout calling StudySetup for GetAllStudies");
				return new Dictionary<int, StudyDto>();
			}
		}
	}
}
