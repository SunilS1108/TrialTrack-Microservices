using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Application.Mappings;
using TrialTrack.Modules.StudySetup.Application.Services;
using TrialTrack.Modules.StudySetup.Infrastructure;
using TrialTrack.Modules.StudySetup.Infrastructure.HttpClients;
using TrialTrack.Modules.StudySetup.Infrastructure.Repositories;

// NOTE: pre-existing namespace (TrialTrack.Modules.Operations...) left as-is to avoid
// breaking the using statement in StudySetup/Program.cs.
namespace TrialTrack.Modules.Operations.Infrastructure.DependencyInjection
{
    public static class VisitComplianceService
    {
        public static IServiceCollection AddStudyModule(this IServiceCollection services, IConfiguration Complianceconfig)
        {
            services.AddDbContext<StudySetupDbContext>(options =>
                options.UseSqlServer(Complianceconfig.GetConnectionString("DefaultConnection")));

            // Required for IdentityHttpClient to forward the caller's JWT
            services.AddHttpContextAccessor();

            // Repositories
            services.AddScoped<IEligibilityRuleRepository, EligibilityRuleRepository>();
            services.AddScoped<ISiteRepository, SiteRepository>();
            services.AddScoped<IStudyArmRepository, StudyArmRepository>();
            services.AddScoped<IStudyRepository, StudyRepository>();
            services.AddScoped<IRandomizationRefRepository, RandomizationRefRepository>();

            // Services
            services.AddScoped<IEligibilityRuleService, EligibilityRuleService>();
            services.AddScoped<ISiteService, SiteService>();
            services.AddScoped<IStudyArmService, StudyArmService>();
            services.AddScoped<IStudyService, StudyService>();
            services.AddScoped<IRandomizationRefService, RandomizationRefService>();

            services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(typeof(StudySetupMappingProfile).Assembly);
            });

            // HTTP Client — Identity
            services.AddHttpClient<IdentityHttpClient>(client =>
            {
                var baseUrl = Complianceconfig["Services:Identity"]
                    ?? throw new InvalidOperationException(
                        "Services:Identity URL is not configured in appsettings.json.");
                client.BaseAddress = new Uri(baseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            return services;
        }
    }
}