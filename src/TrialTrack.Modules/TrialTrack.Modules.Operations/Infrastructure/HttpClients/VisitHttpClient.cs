using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TrialTrack.Contracts.Visits;

namespace TrialTrack.Modules.Operations.Infrastructure.HttpClients
{
	public class VisitHttpClient
	{
		private readonly HttpClient _http;
		private readonly ILogger<VisitHttpClient> _logger;
		private readonly IHttpContextAccessor _httpContext;

		public VisitHttpClient(HttpClient http, ILogger<VisitHttpClient> logger, IHttpContextAccessor httpContext)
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

		public async Task<VisitPublicDto?> GetVisitByIdAsync(int Id)
		{
			try
			{
				AttachAuthHeader();
				var response = await _http.GetAsync(
					$"/api/visits/{Id}");

				if (!response.IsSuccessStatusCode)
				{
					_logger.LogWarning(
						"VisitService returned {StatusCode} " +
						"for visitId={VisitId}",
						response.StatusCode, Id);
					return null;
				}

				return await response.Content
					.ReadFromJsonAsync<VisitPublicDto>();
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex,
					"Cannot reach VisitService " +
					"for visitId={VisitId}", Id);
				return null;
			}
			catch (TaskCanceledException ex)
			{
				_logger.LogError(ex,
					"Timeout calling VisitService " +
					"for visitId={VisitId}", Id);
				return null;
			}
		}
		public async Task<Dictionary<int, VisitPublicDto>>GetVisitsForIdsAsync(IEnumerable<int> visitIds)
		{
			
			var uniqueIds = visitIds.Distinct();      // Remove duplicates — if multiple lab results

			var tasks = uniqueIds.Select(async id =>
				(id, visit: await GetVisitByIdAsync(id)));

			var results = await Task.WhenAll(tasks);

			return results
				.Where(r => r.visit != null)
				.ToDictionary(r => r.id, r => r.visit!);
		}

		private VisitPublicDto ParseVisit(
			JsonElement element)
		{
			var id = element
				.TryGetProperty("id", out var idProp)
				? idProp.GetInt32()
				: element.TryGetProperty("visitID",
					out var vidProp)
				? vidProp.GetInt32()
				: 0;

			var subjectId = element
				.TryGetProperty("subjectID",
					out var sProp)
				? sProp.GetInt32()
				: 0;

			var visitPlanId = element
				.TryGetProperty("visitPlanID",
					out var vpProp)
				? vpProp.GetInt32()
				: 0;

			var scheduledDate = element
				.TryGetProperty("scheduledDate",
					out var sdProp)
				? sdProp.GetDateTime()
				: DateTime.MinValue;

			DateTime? actualDate = element
				.TryGetProperty("actualDate",
					out var adProp) &&
				adProp.ValueKind != JsonValueKind.Null
				? adProp.GetDateTime()
				: null;

			var outcome = element
				.TryGetProperty("outcome",
					out var oProp)
				? oProp.GetString() ?? string.Empty
				: string.Empty;

			var notes = element
				.TryGetProperty("notes",
					out var nProp)
				? nProp.GetString() ?? string.Empty
				: string.Empty;

			var status = element
				.TryGetProperty("status",
					out var stProp)
				? stProp.GetString() ?? string.Empty
				: string.Empty;

			return new VisitPublicDto
			{
				VisitID = id,
				SubjectID = subjectId,
				VisitPlanID = visitPlanId,
				ScheduledDate = scheduledDate,
				ActualDate = actualDate,
				Outcome = outcome,
				Notes = notes,
				Status = status
			};
		}

		public async Task<List<VisitPublicDto>>GetCompletedVisitsBySubjectAsync(int subjectId)
		{
			try
			{
				AttachAuthHeader();
				var url =
					$"/api/visits" +
					$"?subjectId={subjectId}" +
					$"&status=Completed";

				var response =
					await _http.GetAsync(url);

				if (!response.IsSuccessStatusCode)
					return new List<VisitPublicDto>();

				var rawJson = await response.Content
					.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return new List<VisitPublicDto>();

				using var doc =
					JsonDocument.Parse(rawJson);

				return doc.RootElement
					.EnumerateArray()
					.Select(e => ParseVisit(e))
					.ToList();
			}
			catch (HttpRequestException)
			{
				return new List<VisitPublicDto>();
			}
			catch (TaskCanceledException)
			{
				return new List<VisitPublicDto>();
			}
		}

		public async Task<List<VisitPublicDto>>GetUpcomingVisitsBySubjectAsync(int subjectId)
		{
			try
			{
				AttachAuthHeader();
				var url =
					$"/api/visits/upcoming" +
					$"?subjectId={subjectId}";

				var response =
					await _http.GetAsync(url);

				if (!response.IsSuccessStatusCode)
					return new List<VisitPublicDto>();

				var rawJson = await response.Content
					.ReadAsStringAsync();

				if (string.IsNullOrWhiteSpace(rawJson))
					return new List<VisitPublicDto>();

				using var doc =
					JsonDocument.Parse(rawJson);

				return doc.RootElement
					.EnumerateArray()
					.Select(e => ParseVisit(e))
					.ToList();
			}
			catch (HttpRequestException)
			{
				return new List<VisitPublicDto>();
			}
			catch (TaskCanceledException)
			{
				return new List<VisitPublicDto>();
			}
		}
	}
}