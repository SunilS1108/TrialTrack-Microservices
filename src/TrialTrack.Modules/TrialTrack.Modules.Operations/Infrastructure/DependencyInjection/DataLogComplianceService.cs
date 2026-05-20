using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Application.Services;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;
using TrialTrack.Modules.Operations.Infrastructure.Repositories;

namespace TrialTrack.Modules.Operations.Infrastructure.DependencyInjection
{
	public static class DataLogComplianceService
	{
		public static IServiceCollection AddOperationsModule(
			this IServiceCollection services, IConfiguration config)
		{
			services.AddHttpContextAccessor();

			services.AddDbContext<OperationsDbContext>(options =>
				options.UseSqlServer(
					config.GetConnectionString("DefaultConnection")));

			// Repositories
			services.AddScoped<IDataLogRepository, DataLogRepository>();
			services.AddScoped<IDeviationRepository, DeviationRepository>();
			services.AddScoped<IDataQueryRepository, DataQueryRepository>();

			// Services
			services.AddScoped<IDataLogService, DataLogService>();
			services.AddScoped<IDeviationService, DeviationService>();

			// StudySetupHttpClient needed by DataQueryService
			services.AddHttpClient<StudySetupHttpClient>(client =>
			{
				client.BaseAddress = new Uri(
					config["Services:StudySetup"]
					?? throw new InvalidOperationException(
						"Services:StudySetup not configured."));
				client.Timeout = TimeSpan.FromSeconds(10);
			});

			// DataQueryService with HttpClient → Monitoring
			services.AddHttpClient<IDataQueryService, DataQueryService>(client =>
			{
				client.BaseAddress = new Uri(
					config["Services:Monitoring"]
					?? throw new InvalidOperationException(
						"Services:Monitoring not configured."));
				client.Timeout = TimeSpan.FromSeconds(10);
			});

			return services;
		}
	}
}