using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Candidates;
using TrialTrack.Contracts.Recruitment;
using Microsoft.Extensions.Logging;

namespace TrialTrack.Modules.StudySetup.Infrastructure.HttpClients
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


		public async Task<CandidateDto?> GetCandidateSimpleAsync(int candidateId)
		{
			AttachAuthHeader();
			var response = await _http.GetAsync($"/api/candidates/{candidateId}");

			if (!response.IsSuccessStatusCode)
				return null;

			return await response.Content
				.ReadFromJsonAsync<CandidateDto>();
		}


		public async Task<CandidatePublicDto?> GetCandidateByIdAsync(int candidateId)
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.GetAsync($"/api/candidates/{candidateId}");

				if (!response.IsSuccessStatusCode)
					return null;

				var rawJson = await response.Content.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return null;

				using var doc = JsonDocument.Parse(rawJson);
				var element = doc.RootElement;

				var id = element.TryGetProperty("id", out var idProp)
					? idProp.GetInt32()
					: element.TryGetProperty("candidateID", out var cidProp)
					? cidProp.GetInt32() : 0;

				var studyId = element.TryGetProperty("studyID", out var sProp)
					? sProp.GetInt32() : 0;

				var name = element.TryGetProperty("name", out var nProp)
					? nProp.GetString() ?? string.Empty : string.Empty;

				var dob = element.TryGetProperty("dob", out var dobProp)
					? dobProp.GetDateTime()
					: element.TryGetProperty("dateOfBirth", out var dobProp2)
					? dobProp2.GetDateTime() : DateTime.MinValue;

				var gender = element.TryGetProperty("gender", out var gProp)
					? gProp.GetString() ?? string.Empty : string.Empty;

				var contactInfo = element.TryGetProperty("contactInfo", out var cProp)
					? cProp.GetString() ?? string.Empty : string.Empty;

				var referralSource = element.TryGetProperty("referralSource", out var rProp)
					? rProp.GetString() ?? string.Empty : string.Empty;

				var consentToContact = element.TryGetProperty("consentToContact", out var ctcProp)
					&& ctcProp.GetBoolean();

				var status = element.TryGetProperty("status", out var stProp)
					? stProp.GetString() ?? string.Empty : string.Empty;

				return new CandidatePublicDto
				{
					CandidateID = id,
					StudyID = studyId,
					Name = name,
					DOB = dob,
					Gender = gender,
					ContactInfo = contactInfo,
					ReferralSource = referralSource,
					ConsentToContact = consentToContact,
					Status = status
				};
			}
			catch (HttpRequestException) { return null; }
			catch (TaskCanceledException) { return null; }
		}

		
		public async Task<List<CandidatePublicDto>> GetCandidatesForScreeningAsync(int studyId)
		{
			try
			{
				AttachAuthHeader();
				var url = $"/api/candidates?studyId={studyId}&status=PreScreen";
				var response = await _http.GetAsync(url);

				if (!response.IsSuccessStatusCode)
					return new List<CandidatePublicDto>();

				var rawJson = await response.Content.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return new List<CandidatePublicDto>();

				using var doc = JsonDocument.Parse(rawJson);
				var candidates = new List<CandidatePublicDto>();

				foreach (var element in doc.RootElement.EnumerateArray())
				{
					var id = element.TryGetProperty("id", out var idProp)
						? idProp.GetInt32()
						: element.TryGetProperty("candidateID", out var cidProp)
						? cidProp.GetInt32() : 0;

					var studyIdVal = element.TryGetProperty("studyID", out var sProp)
						? sProp.GetInt32() : 0;

					var name = element.TryGetProperty("name", out var nProp)
						? nProp.GetString() ?? string.Empty : string.Empty;

					var dob = element.TryGetProperty("dob", out var dobProp)
						? dobProp.GetDateTime()
						: element.TryGetProperty("dateOfBirth", out var dobProp2)
						? dobProp2.GetDateTime() : DateTime.MinValue;

					var gender = element.TryGetProperty("gender", out var gProp)
						? gProp.GetString() ?? string.Empty : string.Empty;

					var contactInfo = element.TryGetProperty("contactInfo", out var cProp)
						? cProp.GetString() ?? string.Empty : string.Empty;

					var referralSource = element.TryGetProperty("referralSource", out var rProp)
						? rProp.GetString() ?? string.Empty : string.Empty;

					var consentToContact = element.TryGetProperty("consentToContact", out var ctcProp)
						&& ctcProp.GetBoolean();

					var status = element.TryGetProperty("status", out var stProp)
						? stProp.GetString() ?? string.Empty : string.Empty;

					candidates.Add(new CandidatePublicDto
					{
						CandidateID = id,
						StudyID = studyIdVal,
						Name = name,
						DOB = dob,
						Gender = gender,
						ContactInfo = contactInfo,
						ReferralSource = referralSource,
						ConsentToContact = consentToContact,
						Status = status
					});
				}
				return candidates;
			}
			catch (HttpRequestException) { return new List<CandidatePublicDto>(); }
			catch (TaskCanceledException) { return new List<CandidatePublicDto>(); }
		}
	}
}