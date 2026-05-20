using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using TrialTrack.Modules.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace TrialTrack.Modules.Identity.Infrastructure
{
	public class ActivityTrackingMiddleware
	{
		private readonly RequestDelegate _next;

		public ActivityTrackingMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(
			HttpContext context,
			UserManager<AppUser> userManager)
		{
			// Only stamp authenticated requests
			if (context.User.Identity?.IsAuthenticated == true)
			{
				var userIdClaim = context.User
					.FindFirst("userId")?.Value;

				if (int.TryParse(userIdClaim, out int userId))
				{
					var user = await userManager.Users
						.FirstOrDefaultAsync(u => u.Id == userId);

					if (user != null)
					{
						user.LastActiveAt = DateTime.UtcNow;
						await userManager.UpdateAsync(user);
					}
				}
			}

			await _next(context);
		}
	}
}