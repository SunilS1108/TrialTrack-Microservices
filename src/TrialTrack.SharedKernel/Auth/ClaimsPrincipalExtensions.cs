namespace TrialTrack.SharedKernel.Auth;

using System.Security.Claims;
using System.Text.Json;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var idStr = user.FindFirst("userId")?.Value
                 ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? user.FindFirst("sub")?.Value;
        return int.TryParse(idStr, out var id) ? id : 0;
    }

    public static string GetRole(this ClaimsPrincipal user) =>
        user.FindFirst(ClaimTypes.Role)?.Value
        ?? user.FindFirst("role")?.Value
        ?? string.Empty;

    public static List<int> GetStudyIds(this ClaimsPrincipal user) =>
        ParseIdList(user.FindFirst("studyIds")?.Value);

    public static List<int> GetSiteIds(this ClaimsPrincipal user) =>
        ParseIdList(user.FindFirst("siteIds")?.Value);

    public static bool IsAdmin(this ClaimsPrincipal user) =>
        string.Equals(user.GetRole(), "Admin", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// True for Admin, CRA, DataManager — they see everything regardless of UserStudySites.
    /// </summary>
    public static bool SeesAllScopes(this ClaimsPrincipal user)
    {
        var role = user.GetRole();
        return role.Equals("Admin",       StringComparison.OrdinalIgnoreCase)
            || role.Equals("CRA",         StringComparison.OrdinalIgnoreCase)
            || role.Equals("DataManager", StringComparison.OrdinalIgnoreCase);
    }

    public static bool HasStudyAccess(this ClaimsPrincipal user, int studyId) =>
        user.SeesAllScopes() || user.GetStudyIds().Contains(studyId);

    public static bool HasSiteAccess(this ClaimsPrincipal user, int siteId) =>
        user.SeesAllScopes() || user.GetSiteIds().Contains(siteId);

    private static List<int> ParseIdList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<int>();
        try
        {
            return JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
        }
        catch
        {
            return new List<int>();
        }
    }
}
