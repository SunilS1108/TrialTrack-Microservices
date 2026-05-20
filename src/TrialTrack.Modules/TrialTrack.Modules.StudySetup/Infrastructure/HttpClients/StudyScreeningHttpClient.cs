using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Studies;
using static System.Net.WebRequestMethods;

namespace TrialTrack.Modules.StudySetup.Infrastructure.HttpClients
{
	public class StudyScreeningHttpClient
	{

		private readonly HttpClient _http;
		private readonly ILogger<StudyScreeningHttpClient> _logger;
		private readonly IHttpContextAccessor _httpContext;

		public StudyScreeningHttpClient(HttpClient http, ILogger<StudyScreeningHttpClient> logger, IHttpContextAccessor httpContext)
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

		public async Task<StudyPublicDto?>
			GetStudyByIdAsync(int studyId)
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.GetAsync(
					$"/api/studies/{studyId}");

				if (!response.IsSuccessStatusCode)
					return null;

				var rawJson = await response.Content
					.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return null;

				using var doc = JsonDocument.Parse(rawJson);
				var element = doc.RootElement;

				var id = element
					.TryGetProperty("id", out var idProp)
					? idProp.GetInt32()
					: element.TryGetProperty("studyID",
						out var sidProp)
					? sidProp.GetInt32()
					: 0;

				return new StudyPublicDto
				{
					StudyID = id,
					ProtocolNo = element
						.TryGetProperty("protocolNo",
							out var pProp)
						? pProp.GetString() ?? string.Empty
						: string.Empty,
					Title = element
						.TryGetProperty("title",
							out var tProp)
						? tProp.GetString() ?? string.Empty
						: string.Empty,
					Phase = element
						.TryGetProperty("phase",
							out var phProp)
						? phProp.GetString() ?? string.Empty
						: string.Empty,
					Indication = element
						.TryGetProperty("indication",
							out var indProp)
						? indProp.GetString() ?? string.Empty
						: string.Empty,
					Status = element
						.TryGetProperty("status",
							out var stProp)
						? stProp.GetString() ?? string.Empty
						: string.Empty
				};
			}
			catch (HttpRequestException)
			{
				return null;
			}
			catch (TaskCanceledException)
			{
				return null;
			}
		}

		public async Task<SitePublicDto?>
			GetSiteByIdAsync(int siteId)
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.GetAsync(
					$"/api/sites/{siteId}");

				if (!response.IsSuccessStatusCode)
					return null;

				var rawJson = await response.Content
					.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return null;

				using var doc = JsonDocument.Parse(rawJson);
				var element = doc.RootElement;

				var id = element
					.TryGetProperty("id", out var idProp)
					? idProp.GetInt32()
					: element.TryGetProperty("siteID",
						out var sidProp)
					? sidProp.GetInt32()
					: 0;

				return new SitePublicDto
				{
					SiteID = id,
					SiteCode = element
						.TryGetProperty("siteCode",
							out var scProp)
						? scProp.GetString() ?? string.Empty
						: string.Empty,
					Name = element
						.TryGetProperty("name",
							out var nProp)
						? nProp.GetString() ?? string.Empty
						: string.Empty,
					Status = element
						.TryGetProperty("status",
							out var stProp)
						? stProp.GetString() ?? string.Empty
						: string.Empty
				};
			}
			catch (HttpRequestException)
			{
				return null;
			}
			catch (TaskCanceledException)
			{
				return null;
			}
		}

		public async Task<List<EligibilityRulePublicDto>>GetEligibilityRulesByStudyAsync(int studyId)
		{
			try
			{
				AttachAuthHeader();
				var url =
					$"/api/eligibility-rules" +
					$"?studyId={studyId}";

				var response = await _http.GetAsync(url);

				if (!response.IsSuccessStatusCode)
					return new List<EligibilityRulePublicDto>();

				var rawJson = await response.Content
					.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return new List<EligibilityRulePublicDto>();

				using var doc = JsonDocument.Parse(rawJson);
				var rules = new List<EligibilityRulePublicDto>();

				foreach (var element in
					doc.RootElement.EnumerateArray())
				{
					var id = element
						.TryGetProperty("id", out var idProp)
						? idProp.GetInt32()
						: element.TryGetProperty("ruleID",
							out var ridProp)
						? ridProp.GetInt32()
						: 0;

					var studyIdVal = element
						.TryGetProperty("studyID",
							out var sProp)
						? sProp.GetInt32()
						: 0;

					var ruleType = element
						.TryGetProperty("ruleType",
							out var rtProp)
						? rtProp.GetString() ?? string.Empty
						: string.Empty;

					var expressionJson = element
						.TryGetProperty("expressionJSON",
							out var exProp)
						? exProp.GetString() ?? string.Empty
						: string.Empty;

					var severity = element
						.TryGetProperty("severity",
							out var sevProp)
						? sevProp.GetString() ?? string.Empty
						: string.Empty;

					var status = element
						.TryGetProperty("status",
							out var stProp)
						? stProp.GetString() ?? string.Empty
						: string.Empty;

					rules.Add(new EligibilityRulePublicDto
					{
						RuleID = id,
						StudyID = studyIdVal,
						RuleType = ruleType,
						ExpressionJSON = expressionJson,
						Severity = severity,
						Status = status
					});
				}

				return rules;
			}
			catch (HttpRequestException)
			{
				return new List<EligibilityRulePublicDto>();
			}
			catch (TaskCanceledException)
			{
				return new List<EligibilityRulePublicDto>();
			}
		}

		public async Task<EligibilityRulePublicDto?>GetEligibilityRuleByIdAsync(int ruleId)
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.GetAsync(
					$"/api/eligibility-rules/{ruleId}");

				if (!response.IsSuccessStatusCode)
					return null;

				var rawJson = await response.Content
					.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return null;

				using var doc = JsonDocument.Parse(rawJson);
				var element = doc.RootElement;

				var id = element
					.TryGetProperty("id", out var idProp)
					? idProp.GetInt32()
					: element.TryGetProperty("ruleID",
						out var ridProp)
					? ridProp.GetInt32()
					: 0;

				var studyIdVal = element
					.TryGetProperty("studyID",
						out var sProp)
					? sProp.GetInt32()
					: 0;

				var ruleType = element
					.TryGetProperty("ruleType",
						out var rtProp)
					? rtProp.GetString() ?? string.Empty
					: string.Empty;

				var expressionJson = element
					.TryGetProperty("expressionJSON",
						out var exProp)
					? exProp.GetString() ?? string.Empty
					: string.Empty;

				var severity = element
					.TryGetProperty("severity",
						out var sevProp)
					? sevProp.GetString() ?? string.Empty
					: string.Empty;

				var status = element
					.TryGetProperty("status",
						out var stProp)
					? stProp.GetString() ?? string.Empty
					: string.Empty;

				return new EligibilityRulePublicDto
				{
					RuleID = id,
					StudyID = studyIdVal,
					RuleType = ruleType,
					ExpressionJSON = expressionJson,
					Severity = severity,
					Status = status
				};
			}
			catch (HttpRequestException)
			{
				return null;
			}
			catch (TaskCanceledException)
			{
				return null;
			}
		}
	}
}
