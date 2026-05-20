using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Application.Mappings;
using TrialTrack.Modules.StudySetup.Application.Services;
using TrialTrack.Modules.StudySetup.Infrastructure.HttpClients;
using TrialTrack.Modules.StudySetup.Infrastructure.Repositories;

namespace TrialTrack.Modules.StudySetup.Infrastructure.DependencyInjection
{
	public static class ScreeningEligibilityService
	{
		public static IServiceCollection AddScreeningModule(this IServiceCollection services, IConfiguration config)
		{
			services.AddDbContext<StudySetupDbContext>(options =>
	         options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

			services.AddScoped<IScreeningRepository, ScreeningRepository>();
			services.AddScoped<IEligibilityDecisionRepository, EligibilityDecisionRepository>();
			services.AddScoped<ICriterionCheckRepository, CriterionCheckRepository>();

			//  Services (Application Layer)
			services.AddScoped<IScreeningService, ScreeningService>();
			services.AddScoped<IEligibilityDecisionService, EligibilityDecisionService>();
			services.AddScoped<ICriterionCheckService, CriterionCheckService>();

			services.AddHttpClient<StudyScreeningHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Screening"]!);
			});

			services.AddHttpClient<RecruitmentHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Recruitment"]!);
			});


			return services;

		}
	}
}
