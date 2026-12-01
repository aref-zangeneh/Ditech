using Domain.Entities.Localization;
using SharedKernel.Caching;

namespace Domain.Defaults;

/// <summary>
/// Represents default values related to localization services
/// </summary>
public static partial class SiteGeekLocalizationDefaults
{
    #region Locales

    /// <summary>
    /// Gets a prefix of locale resources for the admin area
    /// </summary>
    public static string AdminLocaleStringResourcesPrefix => "Admin.";

    /// <summary>
    /// Gets a prefix of locale resources for enumerations 
    /// </summary>
    public static string EnumLocaleStringResourcesPrefix => "Enums.";

    /// <summary>
    /// Gets a prefix of locale resources for permissions 
    /// </summary>
    public static string PermissionLocaleStringResourcesPrefix => "Permission.";

    #endregion

    #region Caching defaults

    #region Languages

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// {1} : show hidden records?
    /// </remarks>
    public static CacheKey LanguagesAllCacheKey => new CacheKey("SiteGeek.language.all.{0}-{1}", LanguagesByStorePrefix, SiteGeekEntityCacheDefaults<Language>.AllPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// </remarks>
    public static string LanguagesByStorePrefix => "SiteGeek.language.all.{0}";

    #endregion

    #region Locales

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static CacheKey LocaleStringResourcesAllPublicCacheKey => new CacheKey("SiteGeek.localestringresource.bylanguage.public.{0}", SiteGeekEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static CacheKey LocaleStringResourcesAllAdminCacheKey => new CacheKey("SiteGeek.localestringresource.bylanguage.admin.{0}", SiteGeekEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static CacheKey LocaleStringResourcesAllCacheKey => new CacheKey("SiteGeek.localestringresource.bylanguage.{0}", SiteGeekEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// {1} : resource key
    /// </remarks>
    public static CacheKey LocaleStringResourcesByNameCacheKey => new CacheKey("SiteGeek.localestringresource.byname.{0}-{1}", LocaleStringResourcesByNamePrefix, SiteGeekEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static string LocaleStringResourcesByNamePrefix => "SiteGeek.localestringresource.byname.{0}";

    #endregion

    #region Localized properties

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// {1} : entity ID
    /// {2} : locale key group
    /// {3} : locale key
    /// </remarks>
    public static CacheKey LocalizedPropertyCacheKey => new CacheKey("SiteGeek.localizedproperty.value.{0}-{1}-{2}-{3}");

    #endregion

    #endregion
}
