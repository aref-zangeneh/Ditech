using SharedKernel.Caching;

namespace Domain.Defaults;
/// <summary>
/// Represents default values related to stores services
/// </summary>
public static partial class SiteGeekStoreDefaults
{
    #region Caching defaults

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : entity ID
    /// {1} : entity name
    /// </remarks>
    public static CacheKey StoreMappingIdsCacheKey => new CacheKey("SiteGeek.storemapping.ids.{0}-{1}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : entity ID
    /// {1} : entity name
    /// </remarks>
    public static CacheKey StoreMappingsCacheKey => new CacheKey("SiteGeek.storemapping.{0}-{1}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : entity name
    /// </remarks>
    public static CacheKey StoreMappingExistsCacheKey => new CacheKey("SiteGeek.storemapping.exists.{0}");

    #endregion
}