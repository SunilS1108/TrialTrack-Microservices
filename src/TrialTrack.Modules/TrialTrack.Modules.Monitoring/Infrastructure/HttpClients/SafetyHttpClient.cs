using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Operations.Visit;

namespace TrialTrack.Modules.Monitoring.Infrastructure.HttpClients
{
	public class SafetyHttpClient
	{
		private readonly HttpClient _http;
		private readonly IHttpContextAccessor _httpContext;

		public SafetyHttpClient(HttpClient http, IHttpContextAccessor httpContext)
		{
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

		public async Task<List<AEFollowUpNotificationDto>> GetAEsAsync()
		{
			AttachAuthHeader();
			return await _http
				.GetFromJsonAsync<List<AEFollowUpNotificationDto>>(
					"/api/aes/for-notifications")
				?? new List<AEFollowUpNotificationDto>();
		}
	}
}
