using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TrialTrack.Modules.Identity.Infrastructure;
using TrialTrack.Modules.Identity.Infrastructure.DependencyInjection;
using TrialTrack.Modules.Identity.Infrastructure.Seeding;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers()
//	.AddJsonOptions(options =>
//		options.JsonSerializerOptions.Converters
//			.Add(new JsonStringEnumConverter()));


builder.Services.AddControllers()
	.AddJsonOptions(options =>
	{
		// Breaks the circular reference instead of crashing
		options.JsonSerializerOptions.ReferenceHandler =
			System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

		// Ensures all JSON keys come back as camelCase (userId not UserID)
		options.JsonSerializerOptions.PropertyNamingPolicy =
			System.Text.Json.JsonNamingPolicy.CamelCase;
	});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
	options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
	{
		Title = "TrialTrack Identity Service",
		Version = "v1"
	});
	options.AddServer(new Microsoft.OpenApi.Models.OpenApiServer
	{
		Url = "https://localhost:5000",
		Description = "API Gateway"
	});

	// Add Authorize button
	options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
		Scheme = "Bearer",
		BearerFormat = "JWT",
		In = Microsoft.OpenApi.Models.ParameterLocation.Header,
		Description = "Enter your JWT token"
	});

	options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
	{
		{
			new Microsoft.OpenApi.Models.OpenApiSecurityScheme
			{
				Reference = new Microsoft.OpenApi.Models.OpenApiReference
				{
					Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
					Id   = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});
});

builder.Services.AddIdentityModule(builder.Configuration);
// add in builder section
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});


builder.Services.AddAuthorization();
builder.WebHost.UseUrls("https://localhost:5001;http://localhost:5011");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var services = scope.ServiceProvider;
	try
	{
		var identityDb = services
			.GetRequiredService<IdentityDbContext>();
		identityDb.Database.Migrate();
		IdentityDatabaseInitializer.SeedAll(identityDb);
	}
	catch (Exception ex)
	{
		var logger = services
			.GetRequiredService<ILogger<Program>>();
		logger.LogError(ex,
			"Migration or seeding failed for Identity.");
		throw;
	}
}

app.UseCors("AllowAll");
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(options =>
	{
		options.SwaggerEndpoint(
			"/swagger/v1/swagger.json",
			"TrialTrack Identity Service v1");
		options.RoutePrefix = string.Empty;
	});
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();