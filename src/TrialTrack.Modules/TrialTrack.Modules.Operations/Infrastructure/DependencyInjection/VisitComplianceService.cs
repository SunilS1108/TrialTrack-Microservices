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
    public static class VisitComplianceService
    {
        public static IServiceCollection AddVisitModule(
            this IServiceCollection services, IConfiguration Complianceconfig)
        {
            services.AddDbContext<OperationsDbContext>(options =>
                options.UseSqlServer(
                    Complianceconfig.GetConnectionString("DefaultConnection")));

            // Required so HttpClients can forward the caller's JWT
            services.AddHttpContextAccessor();

            // Repositories
            services.AddScoped<IVisitPlanRepository, VisitPlanRepository>();
            services.AddScoped<IVisitRepository, VisitRepository>();
            services.AddScoped<IDataLogRepository, DataLogRepository>();

            // Services
            services.AddScoped<IVisitPlanService, VisitPlanService>();
            services.AddScoped<IDataLogService, DataLogService>();

            // AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(VisitMappingProfile).Assembly);
            });

            // HTTP Client — StudySetup
            services.AddHttpClient<StudySetupHttpClient>(client =>
            {
                client.BaseAddress = new Uri(
                    Complianceconfig["Services:StudySetup"]
                    ?? throw new InvalidOperationException(
                        "Services:StudySetup not configured."));
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            // HTTP Client — Identity
            services.AddHttpClient<IdentityHttpClient>(client =>
            {
                client.BaseAddress = new Uri(
                    Complianceconfig["Services:Identity"]
                    ?? throw new InvalidOperationException(
                        "Services:Identity not configured."));
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            // HTTP Client — VisitService → Monitoring (for notifications)
            services.AddHttpClient<IVisitService, VisitService>(client =>
            {
                client.BaseAddress = new Uri(
                    Complianceconfig["Services:Monitoring"]
                    ?? throw new InvalidOperationException(
                        "Services:Monitoring not configured."));
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            return services;
        }
    }
}