using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Framework.UI.SevenBlades;

public static class StartupSevenBlades
{
    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RazorViewEngineOptions>(options =>
        {
            // Add view location expanders or other Razor options as needed
        });
        // Register global action filters, validators, etc. as needed
    }
}
