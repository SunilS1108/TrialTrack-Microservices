using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Infrastructure
{
	//  Automatically logs all successful GET requests
	// by authenticated users — zero changes needed in controllers
	// Apply using [ServiceFilter(typeof(AuditReadFilter))] on controller class
	public class AuditReadFilter : IAsyncActionFilter
	{
		private readonly IAuditLogRepository _auditLog;

		public AuditReadFilter(IAuditLogRepository auditLog)
		{
			_auditLog = auditLog;
		}

		public async Task OnActionExecutionAsync(
			ActionExecutingContext context,
			ActionExecutionDelegate next)
		{
			//  Execute the controller action first
			// We log AFTER because we only want to log successful reads
			var resultContext = await next();

			var request = context.HttpContext.Request;
			var user = context.HttpContext.User;

			// ── Guard 1: Only log GET requests ───────────────
			if (request.Method != HttpMethods.Get)
				return;

			// ── Guard 2: Only log authenticated users ────────
			if (user.Identity?.IsAuthenticated != true)
				return;

			// ── Guard 3: Only log successful responses (2xx) ─
			// Don't log 401, 403, 404 etc.
			var statusCode = resultContext.HttpContext.Response.StatusCode;
			if (statusCode < 200 || statusCode >= 300)
				return;

			// ── Extract userId from JWT claim ─────────────────
			var userIdClaim = user.FindFirst("userId")?.Value;
			if (!int.TryParse(userIdClaim, out int userId))
				return;

		
			var path = request.Path.Value ?? "unknown";
			var query = request.QueryString.HasValue
				? request.QueryString.Value
				: string.Empty;

			await _auditLog.CreateAsync(new AuditLog
			{
				UserID = userId,
				Action = "READ",
				Resource = path,
				Metadata = $"GET {path}{query}"
			});
		}
	}
}