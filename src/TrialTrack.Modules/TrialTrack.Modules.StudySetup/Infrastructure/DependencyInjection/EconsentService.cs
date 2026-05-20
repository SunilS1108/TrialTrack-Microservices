using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrialTrack.Modules.StudySetup.Application.Interface;
using TrialTrack.Modules.StudySetup.Application.Interfaces;
using TrialTrack.Modules.StudySetup.Application.Services;
using TrialTrack.Modules.StudySetup.Infrastructure.HttpClients;
using TrialTrack.Modules.StudySetup.Infrastructure.Repositories;


namespace TrialTrack.Modules.StudySetup.Infrastructure.DependencyInjection
{
	public static class EconsentService
	{
		public static IServiceCollection AddConsentVersionModule(this IServiceCollection services, IConfiguration config)
		{
			// DbContext
			services.AddDbContext<StudySetupDbContext>(options =>
				options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

			// Repositories
			services.AddScoped<IConsentVersionRepository, ConsentVersionRepository>();
			services.AddScoped<IConsentRecordRepository, ConsentRecordRepository>();

			// Services
			services.AddScoped<IConsentVersionService, ConsentVersionService>();
			services.AddScoped<IConsentRecordService, ConsentRecordService>();
			services.AddScoped<ISubjectRepository, SubjectRepository>();
			services.AddScoped<ISubjectService, SubjectService>();



			services.AddScoped<IRandomizationRefRepository, RandomizationRefRepository>();
			services.AddScoped<IRandomizationRefService, RandomizationRefService>();


			services.AddHttpClient<RecruitmentHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Recruitment"]!);
			});

			return services;
		}
	}
}
