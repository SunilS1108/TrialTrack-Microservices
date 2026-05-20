using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts;
using TrialTrack.Contracts.Studies;
using TrialTrack.Contracts.Subjects;

namespace TrialTrack.Modules.Operations.Infrastructure.HttpClients
{
	public class EnrollmentHttpClient
	{
		private readonly HttpClient _http;
		private readonly ILogger<EnrollmentHttpClient> _logger;
		private readonly IHttpContextAccessor _httpContext;
		private readonly JsonSerializerOptions _jsonOptions;

		public EnrollmentHttpClient(HttpClient http, ILogger<EnrollmentHttpClient> logger, IHttpContextAccessor httpContext)
		{
			_http = http;
			_logger = logger;
			_httpContext = httpContext;
			_jsonOptions = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			};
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

		public async Task<SubjectPublicDto?> GetSubjectByIdAsync(int subjectId)
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.GetAsync(
					$"/api/subjects/detail/{subjectId}");

				if (!response.IsSuccessStatusCode)
				{
					_logger.LogWarning(
						"StudySetup returned {StatusCode} for subjectId={SubjectId}",
						response.StatusCode, subjectId);
					return null;
				}

				var rawJson = await response.Content.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return null;

				// ── Manual mapping because backend returns "id" not "SubjectID" ──
				using var doc = JsonDocument.Parse(rawJson);
				var element = doc.RootElement;

				// "id" field maps to SubjectID
				var id = element.TryGetProperty("id", out var idProp)
					? idProp.GetInt32()
					: element.TryGetProperty("subjectID", out var sidProp)
					? sidProp.GetInt32()
					: 0;

				var studyID = element.TryGetProperty("studyID", out var stProp)
					? stProp.GetInt32() : 0;

				var siteID = element.TryGetProperty("siteID", out var siteProp)
					? siteProp.GetInt32() : 0;

				var subjectCode = element.TryGetProperty("subjectCode", out var codeProp)
					? codeProp.GetString() ?? string.Empty
					: string.Empty;

				var enrollmentDate = element.TryGetProperty("enrollmentDate", out var dateProp)
					? dateProp.GetDateTime()
					: DateTime.MinValue;

				var status = element.TryGetProperty("status", out var statusProp)
					? statusProp.GetString() ?? string.Empty
					: string.Empty;

				return new SubjectPublicDto
				{
					SubjectID = id,           // ← maps "id" → SubjectID
					StudyID = studyID,
					SiteID = siteID,
					SubjectCode = subjectCode,
					EnrollmentDate = enrollmentDate,
					Status = status
				};
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach StudySetup for subjectId={SubjectId}", subjectId);
				return null;
			}
			catch (JsonException ex)
			{
				_logger.LogError(ex,
					"JSON parse error for subjectId={SubjectId}", subjectId);
				return null;
			}
			catch (TaskCanceledException ex)
			{
				_logger.LogError(ex,
					"Timeout for subjectId={SubjectId}", subjectId);
				return null;
			}
		}

		// Fetch multiple subjects in parallel and return a dictionary keyed by SubjectID
		public async Task<Dictionary<int, SubjectPublicDto>> GetSubjectsForIdsAsync(IEnumerable<int> subjectIds)
		{
			var uniqueIds = subjectIds.Distinct();
			var tasks = uniqueIds.Select(async id => (id, subject: await GetSubjectByIdAsync(id)));
			var results = await Task.WhenAll(tasks);
			return results
				.Where(r => r.subject != null)
				.ToDictionary(r => r.id, r => r.subject!);
		}


		public async Task<Dictionary<int, SubjectPublicDto>>GetSubjectsByStudyAndSiteAsync(int studyId,int siteId)
		{
			try
			{
				AttachAuthHeader();
				var url =$"/api/subjects" + $"?studyId={studyId}" + $"&siteId={siteId}";

				var response = await _http.GetAsync(url);

				if (!response.IsSuccessStatusCode)
					return new Dictionary<int, SubjectPublicDto>();

				// Read raw JSON first
				// so we can extract "id" field manually
				var rawJson = await response.Content.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return new Dictionary<int, SubjectPublicDto>();

				// Deserialize as raw JsonDocument first
				// to extract "id" field which is the
				// actual SubjectID in the JSON
				using var doc = JsonDocument.Parse(rawJson);

				var subjects = new List<SubjectPublicDto>();

				foreach (var element in doc.RootElement
					.EnumerateArray())
				{
					// Extract "id" field from JSON
					// this is what SubjectID maps to
					var id = element
						.TryGetProperty("id", out var idProp)
						? idProp.GetInt32()
						: 0;

					// Extract all other fields
					var studyID = element
						.TryGetProperty("studyID", out var sProp)
						? sProp.GetInt32()
						: 0;

					var siteID = element
						.TryGetProperty("siteID", out var siteProp)
						? siteProp.GetInt32()
						: 0;

					var subjectCode = element
						.TryGetProperty("subjectCode",
							out var codeProp)
						? codeProp.GetString()
						  ?? string.Empty
						: string.Empty;

					var enrollmentDate = element
						.TryGetProperty("enrollmentDate",
							out var dateProp)
						? dateProp.GetDateTime()
						: DateTime.MinValue;

					var status = element
						.TryGetProperty("status",
							out var statusProp)
						? statusProp.GetString()
						  ?? string.Empty
						: string.Empty;

					subjects.Add(new SubjectPublicDto
					{
						SubjectID = id,
						StudyID = studyID,
						SiteID = siteID,
						SubjectCode = subjectCode,
						EnrollmentDate = enrollmentDate,
						Status = status
					});
				}

				if (subjects.Count == 0)
					return new Dictionary<int, SubjectPublicDto>();

				// Filter zero IDs
				var validSubjects = subjects
					.Where(s => s.SubjectID > 0)
					.ToList();

				if (validSubjects.Count == 0)
					return new Dictionary<int, SubjectPublicDto>();

				// Safe dictionary — no duplicate exception
				return validSubjects
					.GroupBy(s => s.SubjectID)
					.ToDictionary(
						g => g.Key,
						g => g.First());
			}
			catch (HttpRequestException)
			{
				return new Dictionary<int, SubjectPublicDto>();
			}
			catch (TaskCanceledException)
			{
				return new Dictionary<int, SubjectPublicDto>();
			}
		}

		public async Task<StudyPublicDto?> GetStudyByIdAsync(int studyId)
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

				// Check "id" or "studyID" — same fix
				// as SubjectID mapping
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

		public async Task<SitePublicDto?>GetSiteByIdAsync(int siteId)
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
	}
}
