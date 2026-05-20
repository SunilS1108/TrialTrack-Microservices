using System;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Application.Services;
using TrialTrack.Modules.Monitoring.Infrastructure.HttpClients;
using TrialTrack.Modules.Monitoring.Infrastructure.Repositories;

namespace TrialTrack.Modules.Monitoring.Infrastructure.DependencyInjection
{
	public static class MonitoringModuleDI
	{
		public static IServiceCollection AddMonitoringModule(
			this IServiceCollection services, IConfiguration config)
		{
			services.AddHttpContextAccessor();

			// Enum → string serialization
			services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
				options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

			// Database
			services.AddDbContext<MonitoringDbContext>(options =>
				options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

			// Repositories
			services.AddScoped<IPROScheduleRepository, PROScheduleRepository>();
			services.AddScoped<IPROEntryRefRepository, PROEntryRefRepository>();
			services.AddScoped<IDeviceDataRef, DeviceDataRefRepository>();
			services.AddScoped<INotificationRepository, NotificationRepository>();

			// Application Services
			services.AddScoped<IPROScheduleService, PROScheduleService>();
			services.AddScoped<IPROEntryRefService, PROEntryRefService>();
			services.AddScoped<IDeviceDataRefService, DeviceDataRefService>();
			services.AddScoped<INotificationService, NotificationService>();

			// HTTP Clients — inter-service communication
			services.AddHttpClient<OperationsHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Operations"]
					?? throw new InvalidOperationException("Services:Operations missing."));
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			services.AddHttpClient<QueryHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Queries"]
					?? throw new InvalidOperationException("Services:Queries missing."));
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			services.AddHttpClient<SafetyHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Safety"]
					?? throw new InvalidOperationException("Services:Safety missing."));
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			services.AddHttpClient<ConsentHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:StudySetup"]
					?? throw new InvalidOperationException("Services:StudySetup missing."));
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			services.AddHttpClient<RecruitmentHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Recruitment"]
					?? throw new InvalidOperationException("Services:Recruitment missing."));
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			services.AddHttpClient<StudySetupHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:StudySetup"]
					?? throw new InvalidOperationException("Services:StudySetup missing."));
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			// Background Services
			services.AddHostedService<EProAutomationService>();
			services.AddSingleton<NotificationSchedulerService>();
			services.AddHostedService(sp => sp.GetRequiredService<NotificationSchedulerService>());

			return services;
		}
	}
}