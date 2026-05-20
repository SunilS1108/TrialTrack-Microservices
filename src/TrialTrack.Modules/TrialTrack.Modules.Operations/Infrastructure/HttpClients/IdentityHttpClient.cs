using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using TrialTrack.Contracts.Users;

namespace TrialTrack.Modules.Operations.Infrastructure.HttpClients
{
    public class IdentityHttpClient
    {
        private readonly HttpClient _http;
        private readonly ILogger<IdentityHttpClient> _logger;
        private readonly IHttpContextAccessor _httpContext;

        public IdentityHttpClient(HttpClient http, ILogger<IdentityHttpClient> logger, IHttpContextAccessor httpContext)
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

        public async Task<UserPublicDto?> GetUserByIdAsync(int userId)
        {
            try
            {
                AttachAuthHeader();
                var response = await _http.GetAsync($"/api/users/{userId}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Identity returned {StatusCode} for userId={UserId}",
                        response.StatusCode, userId);
                    return null;
                }
                return await response.Content.ReadFromJsonAsync<UserPublicDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Cannot reach Identity for userId={UserId}", userId);
                return null;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout calling Identity for userId={UserId}", userId);
                return null;
            }
        }

        public async Task<string> GetUserNameAsync(int userId)
        {
            var user = await GetUserByIdAsync(userId);
            return user?.Name ?? string.Empty;
        }
    }
}