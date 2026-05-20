using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Domain.Entities;
using static TrialTrack.SharedKernel.Enums.Enum;

namespace TrialTrack.Modules.Monitoring.Application.Services
{
	public class EProAutomationService : BackgroundService
	{
		private readonly IServiceScopeFactory _scopeFactory;
		private readonly ILogger<EProAutomationService> _logger;

		public EProAutomationService(
			IServiceScopeFactory scopeFactory,
			ILogger<EProAutomationService> logger)
		{
			_scopeFactory = scopeFactory;
			_logger = logger;
		}

		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			_logger.LogInformation("ePRO Automation Service started.");

			// ✅ Run immediately on startup
			await GenerateSlotsAsync();

			// ✅ Then repeat every 5 hours
			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					await Task.Delay(TimeSpan.FromHours(5), stoppingToken);
				}
				catch (TaskCanceledException)
				{
					break;
				}

				await GenerateSlotsAsync();
			}
		}

		private async Task GenerateSlotsAsync()
		{
			_logger.LogInformation("Executing daily ePRO automation...");

			using var scope = _scopeFactory.CreateScope();
			var scheduleRepo = scope.ServiceProvider.GetRequiredService<IPROScheduleRepository>();
			var entryRepo = scope.ServiceProvider.GetRequiredService<IPROEntryRefRepository>();

			var today = DateTime.UtcNow.Date;
			var schedules = await scheduleRepo.GetActiveSchedulesAsync();

			foreach (var schedule in schedules)
			{
				if (schedule.Frequency == ProFrequency.AtVisit)
					continue;

				if (today < schedule.StartDate.Date || today > schedule.EndDate.Date)
					continue;

				bool isExecutionDay = schedule.Frequency switch
				{
					ProFrequency.Daily => true,
					ProFrequency.Weekly =>
						(today - schedule.StartDate.Date).TotalDays % 7 == 0,
					_ => false
				};

				if (isExecutionDay)
				{
					bool exists = await entryRepo.EntryExistsAsync(schedule.Id, today);
					if (!exists)
					{
						var missingEntry = new PROEntryRef
						{
							ProSchedID = schedule.Id,
							OccurrenceDate = today,
							Status = ProEntryStatus.Missing
						};

						await entryRepo.AddAsync(missingEntry);
						_logger.LogInformation(
							"Created missing slot for Schedule {id}",
							schedule.Id
						);
					}
				}

				// Auto-close schedule
				if (today >= schedule.EndDate.Date &&
					schedule.Status != ProScheduleStatus.Received)
				{
					schedule.Status = ProScheduleStatus.Received;
					await scheduleRepo.UpdateAsync(schedule);
					_logger.LogInformation(
						"Schedule {id} marked as Received",
						schedule.Id
					);
				}
			}

			await scheduleRepo.SaveChangesAsync();
			_logger.LogInformation("ePRO automation completed successfully.");
		}
	}
}
