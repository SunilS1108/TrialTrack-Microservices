using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Studies;
using TrialTrack.Contracts.Subjects;
using TrialTrack.SharedKernel.Auth;

namespace TrialTrack.Modules.Operations.Infrastructure.HttpClients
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

        // ── Forward the caller's JWT to StudySetup so [Authorize] passes ──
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

        // ── Try to deserialize a response body that might be empty or null ──
        // StudySetup's controllers sometimes return 200 OK with an empty body
        // when the entity is missing (instead of returning 404). This helper
        // treats an empty/null body as "not found" instead of crashing.
        private static async Task<T?> SafeReadAsync<T>(
            HttpResponseMessage response) where T : class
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

        // ----- Study -----

        public async Task<StudyPublicDto?> GetStudyByIdAsync(int studyId)
        {
            try
            {
                AttachAuthHeader();
                var response = await _http.GetAsync($"/api/studies/{studyId}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("StudySetup returned {StatusCode} for studyId={StudyId}",
                        response.StatusCode, studyId);
                    return null;
                }
                return await SafeReadAsync<StudyPublicDto>(response);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Cannot reach StudySetup for studyId={StudyId}", studyId);
                return null;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout calling StudySetup for studyId={StudyId}", studyId);
                return null;
            }
        }

        public async Task<bool> StudyExistsAsync(int studyId)
            => (await GetStudyByIdAsync(studyId)) != null;

        // ----- Subject -----

        public async Task<SubjectPublicDto?> GetSubjectByIdAsync(int subjectId)
        {
            try
            {
                AttachAuthHeader();
                var response = await _http.GetAsync($"/api/subjects/detail/{subjectId}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("StudySetup returned {StatusCode} for subjectId={SubjectId}",
                        response.StatusCode, subjectId);
                    return null;
                }
                return await SafeReadAsync<SubjectPublicDto>(response);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Cannot reach StudySetup for subjectId={SubjectId}", subjectId);
                return null;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout calling StudySetup for subjectId={SubjectId}", subjectId);
                return null;
            }
        }

        // GET /api/subjects/{studyId} — subjects for one study (filtered by caller's JWT scope)
        public async Task<List<SubjectPublicDto>> GetSubjectsByStudyIdAsync(int studyId)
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

        // Get accessible SubjectIDs for the given scope.
        // studyIds==null → bypass, returns null (caller should query all).
        // studyIds==[] → no access, returns empty list.
        // Otherwise → queries per-study and filters by siteIds.
        public async Task<List<int>?> GetAccessibleSubjectIdsAsync(
            List<int>? studyIds, List<int>? siteIds)
        {
            if (studyIds == null) return null; // bypass — caller handles

            if (studyIds.Count == 0) return new List<int>(); // no assignments

            var result = new HashSet<int>();
            foreach (var studyId in studyIds)
            {
                var subjects = await GetSubjectsByStudyIdAsync(studyId);
                foreach (var s in subjects)
                {
                    // StudySetup serializes PK as "id" (BaseEntity); SubjectID stays 0
                    int actualId = s.SubjectID > 0 ? s.SubjectID : s.Id;
                    if (actualId == 0) continue;

                    if (siteIds == null || siteIds.Count == 0 || siteIds.Contains(s.SiteID))
                        result.Add(actualId);
                }
            }
            return result.ToList();
        }

        // GET /api/subjects/all — flat list (gated to Admin/CRA/DataManager).
        // NOTE: must hit /api/subjects/all, NOT /api/subjects — the latter is
        // GetByStudyAndSite([FromQuery] studyId, siteId) which returns empty
        // when those query params are missing.
        //
        // For scoped callers (Nurse, Investigator, etc.) the /all endpoint
        // returns 403. Fall back to per-study fetches using JWT scope claims.
        public async Task<Dictionary<int, SubjectPublicDto>> GetAllSubjectsAsync()
        {
            try
            {
                AttachAuthHeader();
                var response = await _http.GetAsync("/api/subjects/all");

                // Scoped role denied by bypass-only endpoint → use scope fallback
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden
                    || response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _logger.LogInformation(
                        "GetAllSubjects: bypass endpoint denied ({StatusCode}), " +
                        "falling back to scoped per-study fetch.",
                        response.StatusCode);
                    return await GetSubjectsForCallerScopeAsync();
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "StudySetup returned {StatusCode} for GetAllSubjects",
                        response.StatusCode);
                    return new Dictionary<int, SubjectPublicDto>();
                }

                var raw = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(raw) || raw.Trim() == "null")
                    return new Dictionary<int, SubjectPublicDto>();

                List<SubjectPublicDto>? subjects = null;
                try
                {
                    subjects = System.Text.Json.JsonSerializer
                        .Deserialize<List<SubjectPublicDto>>(
                            raw,
                            new System.Text.Json.JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });
                }
                catch (System.Text.Json.JsonException)
                {
                    return new Dictionary<int, SubjectPublicDto>();
                }

                return subjects?
                    .Where(s => s.Id > 0 || s.SubjectID > 0)
                    .ToDictionary(s => s.SubjectID > 0 ? s.SubjectID : s.Id)
                    ?? new Dictionary<int, SubjectPublicDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Cannot reach StudySetup for GetAllSubjects");
                return new Dictionary<int, SubjectPublicDto>();
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex,
                    "Timeout calling StudySetup for GetAllSubjects");
                return new Dictionary<int, SubjectPublicDto>();
            }
        }

        // Scoped fallback for non-bypass callers. Reads studyIds + siteIds
        // from the JWT and aggregates per-study lookups (which scoped roles
        // are allowed to call via GET /api/subjects/{studyId}).
        private async Task<Dictionary<int, SubjectPublicDto>> GetSubjectsForCallerScopeAsync()
        {
            var user = _httpContext.HttpContext?.User;
            if (user == null) return new Dictionary<int, SubjectPublicDto>();

            var studyIds = user.GetStudyIds();
            var siteIds  = user.GetSiteIds();

            if (studyIds == null || studyIds.Count == 0)
                return new Dictionary<int, SubjectPublicDto>();

            var result = new Dictionary<int, SubjectPublicDto>();
            foreach (var studyId in studyIds)
            {
                var subjects = await GetSubjectsByStudyIdAsync(studyId);
                foreach (var s in subjects)
                {
                    int actualId = s.SubjectID > 0 ? s.SubjectID : s.Id;
                    if (actualId == 0) continue;

                    if (siteIds != null && siteIds.Count > 0
                        && !siteIds.Contains(s.SiteID))
                        continue;

                    result[actualId] = s;
                }
            }
            return result;
        }

        // GET /api/subjects/detail/{id} — single subject
        public async Task<SubjectPublicDto?> GetSubjectByDetailIdAsync(int subjectId)
        {
            try
            {
                AttachAuthHeader();
                var response = await _http
                    .GetAsync($"/api/subjects/detail/{subjectId}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "StudySetup returned {StatusCode} for subjectId={SubjectId}",
                        response.StatusCode, subjectId);
                    return null;
                }
                return await SafeReadAsync<SubjectPublicDto>(response);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex,
                    "Cannot reach StudySetup for subjectId={SubjectId}", subjectId);
                return null;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex,
                    "Timeout calling StudySetup for subjectId={SubjectId}", subjectId);
                return null;
            }
        }
    }
}