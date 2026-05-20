using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Application.Mappings;
using TrialTrack.Modules.Operations.Application.Services;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;
using TrialTrack.Modules.Operations.Infrastructure.Repositories;

namespace TrialTrack.Modules.Operations.Infrastructure.DependencyInjection
{
	public static class DeviationComplianceService
	{
		public static IServiceCollection AddDeviationModule(this IServiceCollection services, IConfiguration Complianceconfig)
		{
			services.AddHttpContextAccessor();

			services.AddDbContext<OperationsDbContext>(options =>
			options.UseSqlServer(Complianceconfig.GetConnectionString("DefaultConnection")));



			services.AddScoped<IDeviationRepository, DeviationRepository>();
			services.AddScoped<IDataQueryRepository, DataQueryRepository>();

			// 2. Services (Application Layer)
			services.AddScoped<IDeviationService, DeviationService>();
			services.AddScoped<IDataQueryService, DataQueryService>();


			services.AddAutoMapper(cfg =>
			{
				cfg.AddMaps(typeof(DeviationQueryMappingProfile).Assembly);
			});

			services.AddHttpClient<StudySetupHttpClient>(client =>
			{
				// base URL of StudySetup service
				client.BaseAddress = new Uri(Complianceconfig["Services:StudySetup"]!);
			});

			return services;

		}
	}
}
