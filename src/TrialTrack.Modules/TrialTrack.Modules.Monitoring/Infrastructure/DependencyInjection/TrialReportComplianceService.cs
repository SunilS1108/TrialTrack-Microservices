using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrialTrack.Modules.Monitoring.Application.Interfaces;
using TrialTrack.Modules.Monitoring.Application.Mappings;
using TrialTrack.Modules.Monitoring.Application.Services;
using TrialTrack.Modules.Monitoring.Infrastructure.HttpClients;
using TrialTrack.Modules.Monitoring.Infrastructure.Repositories;

namespace TrialTrack.Modules.Monitoring.Infrastructure.DependencyInjection
{
    public static class TrialReportComplianceService
    {
        public static IServiceCollection AddTrialModule(this IServiceCollection services, IConfiguration Complianceconfig)
        {
            services.AddDbContext<MonitoringDbContext>(options =>
            options.UseSqlServer(Complianceconfig.GetConnectionString("DefaultConnection")));



            services.AddScoped<ITrialReportService, TrialReportService>();
            services.AddScoped<ITrialReportRepository, TrialReportRepository>();


			services.AddAutoMapper(cfg =>
			{
				cfg.AddMaps(typeof(TrialReportMappingProfile).Assembly);
			});
			// Repository and Service
			services.AddScoped<ITrialReportRepository, TrialReportRepository>();
			services.AddScoped<ITrialReportService, TrialReportService>();

			// HTTP Clients — all point to Gateway
			services.AddHttpClient<RecruitmentHttpClient>(client =>
			{
				client.BaseAddress = new Uri(
					Complianceconfig["Services:Recruitment"]!);
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			services.AddHttpClient<StudySetupHttpClient>(client =>
			{
				client.BaseAddress = new Uri(
					Complianceconfig["Services:StudySetup"]!);
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			services.AddHttpClient<OperationsHttpClient>(client =>
			{
				client.BaseAddress = new Uri(
					Complianceconfig["Services:Operations"]!);
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			return services;

        }
    }
}
