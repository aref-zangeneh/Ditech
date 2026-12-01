using Domain.Entities.Directory;
using SharedKernel.Caching;

namespace Domain.Defaults;
/// <summary>
/// Represents default values related to directory services
/// </summary>
public static partial class SiteGeekDirectoryDefaults
{
    #region Caching defaults

    #region Countries

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : Two letters ISO code
    /// </remarks>
    public static CacheKey CountriesByTwoLetterCodeCacheKey => new CacheKey("SiteGeek.stateProvince.bytwoletter.{0}", SiteGeekEntityCacheDefaults<StateProvince>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : Two letters ISO code
    /// </remarks>
    public static CacheKey CountriesByThreeLetterCodeCacheKey => new CacheKey("SiteGeek.stateProvince.bythreeletter.{0}", SiteGeekEntityCacheDefaults<StateProvince>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// {1} : show hidden records?
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey CountriesAllCacheKey => new CacheKey("SiteGeek.stateProvince.all.{0}-{1}-{2}", SiteGeekEntityCacheDefaults<StateProvince>.Prefix);

    #endregion

    #region Currencies

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : show hidden records?
    /// </remarks>
    public static CacheKey CurrenciesAllCacheKey => new CacheKey("SiteGeek.currency.all.{0}", SiteGeekEntityCacheDefaults<Currency>.AllPrefix);

    #endregion

    #region States and provinces

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : stateProvince ID
    /// {1} : language ID
    /// {2} : show hidden records?
    /// </remarks>
    public static CacheKey CitiesByStateProvinceCacheKey => new CacheKey("SiteGeek.city.bystateProvince.{0}-{1}-{2}", SiteGeekEntityCacheDefaults<City>.Prefix);

    /// <summary>
    /// 
    /// </summary>
    public static CacheKey ZonesByCityCacheKey => new CacheKey("SiteGeek.zone.bycity.{0}-{1}-{2}", SiteGeekEntityCacheDefaults<City>.Prefix);

    /// <summary>
    /// 
    /// </summary>
    public static CacheKey AllZoneByCity => new CacheKey("SiteGeek.allzone.bycity.{0}", SiteGeekEntityCacheDefaults<Zone>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : show hidden records?
    /// </remarks>
    public static CacheKey CitiesAllCacheKey => new CacheKey("SiteGeek.city.all.{0}", SiteGeekEntityCacheDefaults<City>.Prefix);

    /// <summary>
    /// 
    /// </summary>
    public static CacheKey ZonesAllCacheKey => new CacheKey("SiteGeek.city.all.{0}", SiteGeekEntityCacheDefaults<Zone>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : abbreviation
    /// {1} : stateProvince ID
    /// </remarks>
    public static CacheKey CitiesByAbbreviationCacheKey => new CacheKey("SiteGeek.city.byabbreviation.{0}-{1}", SiteGeekEntityCacheDefaults<City>.Prefix);

    #endregion

    #endregion
}
