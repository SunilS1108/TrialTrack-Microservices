using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrialTrack.Modules.Recruitment.Application.Interfaces;
using TrialTrack.Modules.Recruitment.Application.Services;
using TrialTrack.Modules.Recruitment.Infrastructure.HttpClients;
using TrialTrack.Modules.Recruitment.Infrastructure.Repositories;

namespace TrialTrack.Modules.Recruitment.Infrastructure.DependencyInjection
{
	public static class RecruitmentService
	{
		public static IServiceCollection AddRecuitmentModule(
			this IServiceCollection services, IConfiguration config)
		{
			services.AddHttpContextAccessor();

			services.AddDbContext<RecruitmentDbContext>(options =>
				options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

			services.AddScoped<ICandidateRepository, CandidateRepository>();
			services.AddScoped<ICandidateService, CandidateService>();

			services.AddScoped<IContactAttemptRepository, ContactAttemptRepository>();
			services.AddScoped<IContactAttemptService, ContactAttemptService>();

			services.AddScoped<IPreScreenRepository, PreScreenRepository>();
			services.AddScoped<IPreScreenService, PreScreenService>();

			services.AddScoped<ICampaignRepository, CampaignRepository>();

			// CampaignService with HttpClient → Monitoring
			services.AddHttpClient<ICampaignService, CampaignService>(client =>
			{
				client.BaseAddress = new Uri(
					config["Services:Monitoring"]
					?? throw new InvalidOperationException(
						"Services:Monitoring not configured."));
				client.Timeout = TimeSpan.FromSeconds(10);
			});

			services.AddHttpClient<StudySetupHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:StudySetup"]!);
				client.Timeout = TimeSpan.FromSeconds(30);
			});

			return services;
		}
	}
}