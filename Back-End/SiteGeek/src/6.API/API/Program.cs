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
builder.Services.AddHttpClient("NeshanMap", client =>
{
    client.Timeout = TimeSpan.FromSeconds(12);
});

// Register SiteGeek services (Persistence, Application, Infrastructure, Framework)
builder.Services.ConfigureApplicationServices(builder);

var app = builder.Build();

// Global JSON exception handler (never leak raw stack traces in non-Development)
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json; charset=utf-8";
        var isDev = app.Environment.IsDevelopment();
        var feat = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        if (feat?.Error != null)
            app.Logger.LogError(feat.Error, "Unhandled API exception on {Path}", context.Request.Path);
        await context.Response.WriteAsJsonAsync(new
        {
            message = isDev && feat?.Error != null
                ? $"خطای سرور: {feat.Error.Message}"
                : "خطای داخلی سرور رخ داد. لطفاً مجدداً تلاش کنید."
        });
    });
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Security headers for all API responses
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
        context.Response.Headers.TryAdd("X-Frame-Options", "SAMEORIGIN");
        context.Response.Headers.TryAdd("Referrer-Policy", "strict-origin-when-cross-origin");
        return Task.CompletedTask;
    });
    await next();
});

app.UseCors("DaitechFrontend");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();
app.UseRateLimiter();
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
