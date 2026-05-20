using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Domain.Entities;

namespace TrialTrack.Modules.Identity.Infrastructure
{
	public class TokenCleanupService : BackgroundService
	{
		//  BackgroundService is Singleton
		// But UserManager + IAuditLogRepository are Scoped
		// So we MUST use IServiceScopeFactory — never inject scoped into singleton directly
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly ILogger<TokenCleanupService> _logger;

		// ── Configuration ────────────────────────────────────
		// How often this job runs
		private readonly TimeSpan _interval = TimeSpan.FromHours(1);

		// How long a session can be idle before being force-killed
		private readonly TimeSpan _inactivityLimit = TimeSpan.FromMinutes(30);

		public TokenCleanupService(
			IServiceScopeFactory scopeFactory,
			ILogger<TokenCleanupService> logger)
		{
			_scopeFactory = scopeFactory;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken ct)
		{
			_logger.LogInformation(
				"TokenCleanupService started. Runs every {Interval}.",
				_interval);

			while (!ct.IsCancellationRequested)
			{
				// Wait first — no need to run immediately on startup
				// because AuthService already handles it on /refresh
				await Task.Delay(_interval, ct);

				try
				{
					await RevokeExpiredTokensAsync();
				}
				catch (Exception ex)
				{
					// Never crash the background service
					// log and keep running
					_logger.LogError(ex,
						"Error occurred during token cleanup.");
				}
			}
		}

		private async Task RevokeExpiredTokensAsync()
		{
			// ✅ Create a fresh scope for each run
			// so we get fresh DbContext — avoids stale EF tracking
			using var scope = _scopeFactory.CreateScope();

			var userManager = scope.ServiceProvider
				.GetRequiredService<UserManager<AppUser>>();

			var auditLog = scope.ServiceProvider
				.GetRequiredService<IAuditLogRepository>();

			var now = DateTime.UtcNow;

			// Find all users who still have a refresh token BUT either:
			// 1. Their refresh token has passed its 7-day expiry
			// 2. They have been idle for more than 30 minutes
			var usersToRevoke = await userManager.Users
				.Where(u =>
					u.RefreshToken != null &&
					(
						u.RefreshTokenExpiry < now   // condition 1: token expired
						||
						(u.LastActiveAt.HasValue &&  // condition 2: idle too long
						 now - u.LastActiveAt.Value > _inactivityLimit)
					)
				)
				.ToListAsync(CancellationToken.None);

			if (!usersToRevoke.Any())
			{
				_logger.LogInformation("Token cleanup: nothing to revoke.");
				return;
			}

			foreach (var user in usersToRevoke)
			{
				// Determine reason for logging
				var reason = user.RefreshTokenExpiry < now
					? "Refresh token expired"
					: $"Idle since {user.LastActiveAt:u}";

				// Clear tokens
				user.RefreshToken = null;
				user.RefreshTokenExpiry = null;
				await userManager.UpdateAsync(user);

				// Audit log the revocation
				await auditLog.CreateAsync(new AuditLog
				{
					UserID = user.Id,
					Action = "TOKEN_REVOKED",
					Resource = "System",
					Metadata = $"Auto-revoked by cleanup service. Reason: {reason}"
				});

				_logger.LogInformation(
					"Token revoked for UserID {UserId}. Reason: {Reason}",
					user.Id, reason);
			}

			_logger.LogInformation(
				"Token cleanup complete. Total revoked: {Count}",
				usersToRevoke.Count);
		}
	}
}