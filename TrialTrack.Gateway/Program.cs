using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
	.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);


builder.Services.AddOcelot(builder.Configuration);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// ← ADD THIS
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});


builder.WebHost.UseUrls("https://localhost:5000");

var app = builder.Build();

// ← ADD THIS — must be before UseOcelot
app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
	app.UseSwaggerUI(options =>
	{
		options.SwaggerEndpoint(
			"http://localhost:5011/swagger/v1/swagger.json",
			"Identity Service");
		options.SwaggerEndpoint(
			"http://localhost:5012/swagger/v1/swagger.json",
			"StudySetup Service");
		options.SwaggerEndpoint(
			"http://localhost:5013/swagger/v1/swagger.json",
			"Recruitment Service");
		options.SwaggerEndpoint(
			"http://localhost:5014/swagger/v1/swagger.json",
			"Operations Service");
		options.SwaggerEndpoint(
			"http://localhost:5015/swagger/v1/swagger.json",
			"Monitoring Service");
		options.RoutePrefix = string.Empty;
	});
}

app.MapGet("/", () => Results.Redirect("/index.html"));

await app.UseOcelot();

app.Run();