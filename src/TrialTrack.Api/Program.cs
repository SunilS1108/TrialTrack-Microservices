using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrialTrack.Api.Extensions;
using TrialTrack.Modules.Identity.Domain.Entities;
using TrialTrack.Modules.Identity.Infrastructure;
using TrialTrack.Modules.Identity.Infrastructure.DependencyInjection;
using TrialTrack.Modules.Identity.Infrastructure.Seeding;
using TrialTrack.Modules.Monitoring.Infrastructure;
using TrialTrack.Modules.Monitoring.Infrastructure.Seeding;
using TrialTrack.Modules.Operations.Infrastructure;
using TrialTrack.Modules.Operations.Infrastructure.DependencyInjection;
using TrialTrack.Modules.Operations.Infrastructure.Seeding;
using TrialTrack.Modules.Recruitment.Infrastructure;
using TrialTrack.Modules.Recruitment.Infrastructure.Seeding;
using TrialTrack.Modules.StudySetup.Infrastructure;
using TrialTrack.Modules.StudySetup.Infrastructure.Seeding;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);



// DbContexts are registered inside each module's DI extension (AddRecuitmentModule etc.)
// Duplicate registrations removed to avoid context conflicts



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var services = scope.ServiceProvider;

	try
	{
		var identityDb = services.GetRequiredService<IdentityDbContext>();
		var recruitmentDb = services.GetRequiredService<RecruitmentDbContext>();
		var studySetupDb = services.GetRequiredService<StudySetupDbContext>();
		var operationsDb = services.GetRequiredService<OperationsDbContext>();
		var monitoringDb = services.GetRequiredService<MonitoringDbContext>();

		// Apply pending migrations automatically on startup
		identityDb.Database.Migrate();
		recruitmentDb.Database.Migrate();
		studySetupDb.Database.Migrate();
		operationsDb.Database.Migrate();
		monitoringDb.Database.Migrate();

		IdentityDatabaseInitializer.SeedAll(identityDb);
		StudySetupDatabaseInitializer.SeedAll(studySetupDb);
		RecruitmentDatabaseInitializer.SeedAll(recruitmentDb);
		OperationsDatabaseInitializer.SeedAll(operationsDb);
		MonitoringDatabaseInitializer.SeedAll(monitoringDb);
	}
	catch (Exception ex)
	{
		var logger = services.GetRequiredService<ILogger<Program>>();
		logger.LogError(ex, "An error occurred during migration or seeding.");
		throw;
	}
}

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(options =>
	{
		options.SwaggerEndpoint("/swagger/v1/swagger.json", "TrialTrack API v1");
		options.RoutePrefix = "swagger";
		
	});
}

app.UseCors("AllowAngular");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

//  NEW — must be AFTER UseAuthentication so User.Identity is populated
app.UseMiddleware<ActivityTrackingMiddleware>();

app.MapControllers();
app.Run();