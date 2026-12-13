using API.Data;
using Autofac.Extensions.DependencyInjection;
using Framework.Infrastructure.Extensions;
using SharedKernel.Configuration;
using SharedKernel.Infrastructure;
using SharedKernel.Settings;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
if (!string.IsNullOrEmpty(builder.Environment?.EnvironmentName))
{
    builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
}
builder.Configuration.AddEnvironmentVariables();

// Load SiteGeek application settings
builder.Services.ConfigureApplicationSettings(builder);

var appSettings = Singleton<AppSettings>.Instance;
var useAutofac = appSettings.Get<CommonConfig>().UseAutofac;

if (useAutofac)
{
    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
}
else
{
    builder.Host.UseDefaultServiceProvider(options =>
    {
        options.ValidateScopes = false;
        options.ValidateOnBuild = false;
    });
}

// Configure CORS for Front-End (supports both main :3000 and NimaChanges :3001)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:3000", "http://127.0.0.1:3000", "http://localhost:3001", "http://127.0.0.1:3001" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("DaitechFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Register SiteGeek services (Persistence, Application, Infrastructure, Framework)
builder.Services.ConfigureApplicationServices(builder);

var app = builder.Build();

app.UseCors("DaitechFrontend");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

// Initialize SiteGeek database & seed DaiTech catalog
try
{
    await app.StartEngineAsync();
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "SiteGeek StartEngineAsync completed with warnings.");
}

await DaitechCatalogSeeder.SeedAsync(app.Services);

await app.RunAsync();
