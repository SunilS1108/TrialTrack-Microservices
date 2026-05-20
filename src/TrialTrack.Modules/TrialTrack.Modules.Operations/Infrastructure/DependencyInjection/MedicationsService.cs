using System;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrialTrack.Modules.Operations.Application.Interfaces;
using TrialTrack.Modules.Operations.Application.Services;
using TrialTrack.Modules.Operations.Infrastructure;
using TrialTrack.Modules.Operations.Infrastructure.HttpClients;
using TrialTrack.Modules.Operations.Infrastructure.Repositories;

namespace TrialTrack.Modules.Operations.Infrastructure.DependencyInjection
{
	public static class MedicationsService
	{
		public static IServiceCollection AddMedicationsModule(
			this IServiceCollection services, IConfiguration config)
		{
			services.AddHttpContextAccessor();

			services.Configure<JsonOptions>(options =>
			{
				options.JsonSerializerOptions.Converters.Add(
					new JsonStringEnumConverter());
			});

			services.AddDbContext<OperationsDbContext>(options =>
				options.UseSqlServer(
					config.GetConnectionString("DefaultConnection")));

			// Repositories
			services.AddScoped<IConMedRepository, ConMedRepository>();
			services.AddScoped<ILabResultRepository, LabResultRepository>();
			services.AddScoped<IAdverseEventRepository, AdverseEventRepository>();
			services.AddScoped<ISAEReportRepository, SAEReportRepository>();

			// Services
			services.AddScoped<IConMedService, ConMedService>();
			services.AddScoped<ILabResultService, LabResultService>();
			services.AddScoped<ISAEReportService, SAEReportService>();

			// HTTP Clients
			services.AddHttpClient<EnrollmentHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Enrollment"]!);
			});

			services.AddHttpClient<VisitHttpClient>(client =>
			{
				client.BaseAddress = new Uri(config["Services:Visit"]!);
			});

			// AdverseEventService with HttpClient → Monitoring
			services.AddHttpClient<IAdverseEventService, AdverseEventService>(client =>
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