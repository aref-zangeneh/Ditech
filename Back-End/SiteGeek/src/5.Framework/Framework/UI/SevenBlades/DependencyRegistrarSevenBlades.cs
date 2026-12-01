using Application.Security;
using Framework.UI.SevenBlades.Interfaces;
using Microsoft.Extensions.DependencyInjection;

// using SiteGeek.Services.Security; // Uncomment and update as needed
// using SiteGeek.Web.Factories; // Uncomment and update as needed
// Add other using statements as needed for SevenBlades

namespace Framework.UI.SevenBlades;

public static class DependencyRegistrarSevenBlades
{
    public static void RegisterServices(IServiceCollection services)
    {
        // Register SevenBlades core services and helpers
        services.AddTransient<IAclHelper, AclHelper>();
        services.AddTransient<IStoreHelper, StoreHelper>();
        services.AddTransient<IPermissionService, PermissionServiceSevenBlades>();
        services.AddTransient<IGenericAttributeHelper, GenericAttributeHelper>();
        services.AddTransient<ICustomCssHelper, CustomCssHelper>();
        services.AddTransient<IConvertToDictionaryHelper, ConvertToDictionaryHelper>();
        // PageBuilder and ThemeHelper are utility/static, so not registered by interface
        // Add other registrations as you migrate implementations
    }
}
