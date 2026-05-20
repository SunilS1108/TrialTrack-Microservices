using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TrialTrack.Modules.Monitoring.Application.Interfaces;

namespace TrialTrack.Modules.Monitoring.Application.Services
{
	public class NotificationSchedulerService : BackgroundService
	{
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly ILogger<NotificationSchedulerService> _logger;

		// 2 minutes — near immediate for this project
		private static readonly TimeSpan Interval = TimeSpan.FromMinutes(2);

		public NotificationSchedulerService(
			IServiceScopeFactory scopeFactory,
			ILogger<NotificationSchedulerService> logger)
		{
			_scopeFactory = scopeFactory;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			_logger.LogInformation("Notification Scheduler started.");

			// Run immediately on startup
			await RunAllGeneratorsAsync();

			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					await Task.Delay(Interval, stoppingToken);
				}
				catch (TaskCanceledException)
				{
					break;
				}

				await RunAllGeneratorsAsync();
			}

			_logger.LogInformation("Notification Scheduler stopped.");
		}

		public async Task RunAllGeneratorsAsync()
		{
			_logger.LogInformation(
				"[{Time}] Notification Scheduler: running all generators...",
				DateTime.UtcNow);

			using var scope = _scopeFactory.CreateScope();
			var service = scope.ServiceProvider
				.GetRequiredService<INotificationService>();

			try
			{
				await service.GenerateVisitNotificationsAsync();
				_logger.LogInformation("Visit notifications generated.");

				await service.GenerateConsentNotificationsAsync();
				_logger.LogInformation("Consent notifications generated.");

				await service.GenerateAENotificationsAsync();
				_logger.LogInformation("AE notifications generated.");

				await service.GenerateQueryNotificationsAsync();
				_logger.LogInformation("Query notifications generated.");

				await service.GenerateCampaignNotificationsAsync();
				_logger.LogInformation("Campaign notifications generated.");

				_logger.LogInformation("All notification generators completed successfully.");
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error in notification generator run.");
			}
		}
	}
}