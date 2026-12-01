using Domain.Entities.Configuration;
using SharedKernel.Caching;

namespace Domain.Defaults;

/// <summary>
/// Represents default values related to configuration services
/// </summary>
public static partial class SiteGeekConfigurationDefaults
{
    /// <summary>
    /// Gets the path to file that contains app settings
    /// </summary>
    public static string AppSettingsFilePath => "App_Data/appsettings.json";

    /// <summary>
    /// Gets the path to file that contains app settings for specific hosting environment
    /// </summary>
    /// <remarks>0 - Environment name</remarks>
    public static string AppSettingsEnvironmentFilePath => "App_Data/appsettings.{0}.json";

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    public static CacheKey SettingsAllAsDictionaryCacheKey => new CacheKey("SiteGeek.setting.all.dictionary.", SiteGeekEntityCacheDefaults<Setting>.Prefix);
}