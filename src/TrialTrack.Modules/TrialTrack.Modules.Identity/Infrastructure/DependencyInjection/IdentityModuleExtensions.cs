using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TrialTrack.Modules.Identity.Application.Interfaces;
using TrialTrack.Modules.Identity.Application.Services;
using TrialTrack.Modules.Identity.Domain.Entities;
using TrialTrack.Modules.Identity.Infrastructure.Repositories;

namespace TrialTrack.Modules.Identity.Infrastructure.DependencyInjection
{
	public static class IdentityModuleExtensions
	{
		public static IServiceCollection AddIdentityModule(
			this IServiceCollection services,
			IConfiguration configuration)
		{
			// DbContext
			services.AddDbContext<IdentityDbContext>(options =>
				options.UseSqlServer(
					configuration.GetConnectionString("DefaultConnection")));

			// ASP.NET Core Identity with int keys
			services.AddIdentity<AppUser, IdentityRole<int>>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequiredLength = 8;
				options.Password.RequireUppercase = true;
				options.Password.RequireLowercase = true;
				options.Password.RequireNonAlphanumeric = false;
				options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
				options.Lockout.MaxFailedAccessAttempts = 5;
				options.Lockout.AllowedForNewUsers = true;
				options.User.RequireUniqueEmail = true;
			})
			.AddEntityFrameworkStores<IdentityDbContext>()
			.AddDefaultTokenProviders();

			// JWT Authentication
			var jwtKey = configuration["Jwt:Key"]
				?? throw new InvalidOperationException(
					"JWT Key is missing in configuration.");

			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(options =>
			{
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = configuration["Jwt:Issuer"],
					ValidAudience = configuration["Jwt:Audience"],
					IssuerSigningKey = new SymmetricSecurityKey(
						Encoding.UTF8.GetBytes(jwtKey))
				};
			});



			//  RBAC Policies
			services.AddAuthorization(options =>
			{
				// Single role policies
				options.AddPolicy("AdminOnly", policy =>
					policy.RequireRole("Admin"));

				options.AddPolicy("InvestigatorOnly", policy =>
					policy.RequireRole("Investigator"));

				options.AddPolicy("RecruiterOnly", policy =>
					policy.RequireRole("Recruiter"));

				options.AddPolicy("NurseOnly", policy =>
					policy.RequireRole("Nurse"));

				options.AddPolicy("CRAOnly", policy =>
					policy.RequireRole("CRA"));

				options.AddPolicy("DataManagerOnly", policy =>
					policy.RequireRole("DataManager"));

				options.AddPolicy("SponsorOnly", policy =>
					policy.RequireRole("Sponsor"));

				options.AddPolicy("SiteCoordinatorOnly", policy =>
					policy.RequireRole("SiteCoordinator"));

				//  Multi role policies — for endpoints accessible by multiple roles
				options.AddPolicy("ClinicalStaff", policy =>
					policy.RequireRole(
						"Investigator",
						"Nurse",
						"SiteCoordinator",
						"CRA"));

				options.AddPolicy("AdminOrSponsor", policy =>
					policy.RequireRole(
						"Admin",
						"Sponsor"));

				options.AddPolicy("AdminOrCRA", policy =>
					policy.RequireRole(
						"Admin",
						"CRA",
						"DataManager"));

				options.AddPolicy("CanViewReports", policy =>
					policy.RequireRole(
						"Admin",
						"Sponsor",
						"CRA",
						"DataManager",
						"Investigator"));

				options.AddPolicy("CanManageUsers", policy =>
					policy.RequireRole(
						"Admin"));

				options.AddPolicy("CanScreenPatients", policy =>
					policy.RequireRole(
						"Investigator",
						"Nurse",
						"SiteCoordinator"));

				options.AddPolicy("CanLogData", policy =>
					policy.RequireRole(
						"Investigator",
						"Nurse",
						"SiteCoordinator",
						"CRA",
						"DataManager"));
			});

	

			// Repositories
			services.AddScoped<IUserRepository, UserRepository>();
			services.AddScoped<IAuditLogRepository, AuditLogRepository>();
			services.AddScoped<IUserStudySiteRepository, UserStudySiteRepository>();

			// Services
			


			services.AddScoped<IAuthService, AuthService>();
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<IUserStudySiteService, UserStudySiteService>();
			

			//  NEW — background token cleanup job
			services.AddHostedService<TokenCleanupService>();

			//  NEW — register so [ServiceFilter] can inject it
			services.AddScoped<AuditReadFilter>();

			return services;
		}
	}
}