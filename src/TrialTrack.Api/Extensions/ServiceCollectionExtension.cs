using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;

using TrialTrack.Modules.Identity.Infrastructure.DependencyInjection;
using TrialTrack.Modules.Operations.Infrastructure.DependencyInjection;
using TrialTrack.Modules.Recruitment.Infrastructure.DependencyInjection;



using TrialTrack.Modules.StudySetup.Infrastructure.DependencyInjection;

using System.Text.Json.Serialization;
using TrialTrack.Modules.Monitoring.Infrastructure.DependencyInjection;



namespace TrialTrack.Api.Extensions

{
	public static class ServiceCollectionExtensions
	{
		public static IServiceCollection AddApplicationServices(

			this IServiceCollection services,

			IConfiguration config)

		{
			services.AddCors(options =>
			{
				options.AddPolicy("AllowAngular", policy =>
					policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
						  .AllowAnyHeader()
						  .AllowAnyMethod());
			});

			services.AddControllers()
	.AddJsonOptions(options =>
	{
		options.JsonSerializerOptions.Converters
			.Add(new JsonStringEnumConverter());
	});

			services.AddEndpointsApiExplorer();


			services.AddSwaggerGen(options =>
			{
				options.SwaggerDoc("v1", new OpenApiInfo
				{
					Title = "TrialTrack API",

					Version = "v1",

					Description = "API for TrialTrack application"
				});


				options.UseInlineDefinitionsForEnums();

				options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					Name = "Authorization",

					Type = SecuritySchemeType.Http,

					Scheme = "Bearer",

					BearerFormat = "JWT",

					In = ParameterLocation.Header,

					Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
				});

				options.AddSecurityRequirement(new OpenApiSecurityRequirement

			{

				{

					new OpenApiSecurityScheme

					{

						Reference=new OpenApiReference

						{

							Type=ReferenceType.SecurityScheme,

							Id="Bearer"

						}

					},

					Array.Empty<string>()

				}

			});



			});

			services.AddTrialModule(config);

			services.AddVisitModule(config);
			services.AddMedicationsModule(config);

			services.AddStudyModule(config);
			services.AddRecuitmentModule(config);




			services.AddScreeningModule(config);

			services.AddIdentityModule(config);

			services.AddDeviationModule(config);

			services.AddConsentVersionModule(config);

			return services;

		}

	}

}