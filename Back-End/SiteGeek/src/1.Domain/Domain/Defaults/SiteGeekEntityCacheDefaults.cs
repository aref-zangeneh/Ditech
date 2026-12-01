using Domain.Entities.Catalog;
using Domain.Entities.Configuration;
using Domain.Entities.Discounts;
using Domain.Entities.Localization;
using Domain.Entities.Security;
using Domain.Primitives;
using SharedKernel.Caching;

namespace Domain.Defaults;

/// <summary>
/// Represents default values related to caching entities
/// </summary>
public static partial class SiteGeekEntityCacheDefaults<TEntity> where TEntity : BaseEntity
{
    #region Base

    /// <summary>
    /// Gets an entity type name used in cache keys
    /// </summary>
    public static string EntityTypeName => typeof(TEntity).Name.ToLowerInvariant();

    /// <summary>
    /// Gets a key for caching entity by identifier
    /// </summary>
    /// <remarks>
    /// {0} : entity id
    /// </remarks>
    public static CacheKey ByIdCacheKey => new CacheKey($"SiteGeek.{EntityTypeName}.byid.{{0}}", ByIdPrefix, Prefix);

    /// <summary>
    /// Gets a key for caching entities by identifiers
    /// </summary>
    /// <remarks>
    /// {0} : entity ids
    /// </remarks>
    public static CacheKey ByIdsCacheKey => new CacheKey($"SiteGeek.{EntityTypeName}.byids.{{0}}", ByIdsPrefix, Prefix);

    /// <summary>
    /// Gets a key for caching all entities
    /// </summary>
    public static CacheKey AllCacheKey => new CacheKey($"SiteGeek.{EntityTypeName}.all.", AllPrefix, Prefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string Prefix => $"SiteGeek.{EntityTypeName}.";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ByIdPrefix => $"SiteGeek.{EntityTypeName}.byid.";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ByIdsPrefix => $"SiteGeek.{EntityTypeName}.byids.";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string AllPrefix => $"SiteGeek.{EntityTypeName}.all.";

    #endregion

    #region Caching defaults

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    public static CacheKey SettingsAllAsDictionaryCacheKey => new("SiteGeek.setting.all.dictionary.", SiteGeekEntityCacheDefaults<Setting>.Prefix);

    #endregion

    #region Anywhere slider

    public const string CachePattern = "sitegeek.pres.anywheresliders.";

    public const string WidgetCachePattern = "sitegeek.pres.anywheresliders.widget.";

    public static CacheKey WidgetDictionaryCacheKey => new("sitegeek.pres.anywheresliders.widgetdictionary", "sitegeek.pres.anywheresliders.");

    public static CacheKey CacheKey => new("sitegeek.pres.anywheresliders.widget.{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}-{8}-{9}", "sitegeek.pres.anywheresliders.");

    #endregion

    #region Entity Settings

    public static CacheKey EntitySettingsCachePluginKey => new("sitegeek.pres.entitysettings.{0}", "sitegeek.pres.entitysettings.");
    public static CacheKey EntityTypeConditionsCacheKey => new("SiteGeek.Conditions.Entity.Type.Conditions.{0}", "SiteGeek.Conditions.Entity.Type.Conditions");

    #endregion

    #region Instant Search

    public const string SitegeekInstantSearchPatternKey = "sitegeek.pres.sitegeek.instant.search";

    public static CacheKey SitegeekInstantSearchCategoriesModelKey => new("sitegeek.pres.sitegeek.instant.search-categories-{0}-{1}-{2}", "sitegeek.pres.sitegeek.instant.search");

    public static CacheKey SitegeekInstantSearchManufacturersModelKey => new("sitegeek.pres.sitegeek.instant.search-manufacturers-{0}-{1}-{2}", "sitegeek.pres.sitegeek.instant.search");

    public static CacheKey SitegeekInstantSearchVendorsModelKey => new("sitegeek.pres.sitegeek.instant.search-vendors-{0}-{1}-{2}", "sitegeek.pres.sitegeek.instant.search");

    #endregion

    #region Mega Menu

    public const string MenuCacheKey = "sitegeek.pres.megamenu";

    public static CacheKey MenuModelCacheKey => new("sitegeek.pres.megamenu-{0}-{1}-{2}-{3}-{4}", "sitegeek.pres.megamenu");

    public static CacheKey MenuWidgetMappingsCacheKey => new("sitegeek.pres.megamenu.widgetmappings", "sitegeek.pres.megamenu");

    public static CacheKey MenusAllCacheKey => new("sitegeek.pres.megamenu.menusall", "sitegeek.pres.megamenu");

    public static CacheKey MenusByWidgetZonesCacheKey => new("sitegeek.pres.megamenu.menussbywidgetzones-{0}-{1}", "sitegeek.pres.megamenu");

    public static CacheKey MenuItems => new("sitegeek.pres.megamenu.menuitems", "sitegeek.pres.megamenu");

    public static CacheKey MenuTopicCacheKey => new("sitegeek.pres.megamenu.topic.bysystemname-{0}-{1}-{2}-{3}", "sitegeek.pres.megamenu");

    public static CacheKey MegaMenuCategoriesKey => new("sitegeek.pres.megamenu-categories-{0}-{1}-{2}-{3}-{4}-{5}");

    #endregion

    #region Product Ribbons

    public const string ProductRibbonsBaseCacheKey = "sitegeek.pres.productribbons";

    public static CacheKey ProductRibbonsRibbonsModelCacheKey => new("sitegeek.pres.productribbons{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}", "sitegeek.pres.productribbons");

    #endregion

    #region Sale Of The Day

    public const string SaleOfTheDayCacheKey = "sitegeek.pres.saleoftheday";

    public static CacheKey SaleOfTheDayWidgetMappingsCacheKey => new("sitegeek.pres.saleoftheday.widgetmappings", "sitegeek.pres.saleoftheday");

    public static CacheKey SaleOfTheDayOffersByWidgetZonesCacheKey => new("sitegeek.pres.saleoftheday.offersbywidgetzones-{0}-{1}", "sitegeek.pres.saleoftheday");

    public static CacheKey SaleOfTheDayOffersModelsCacheKey => new("sitegeek.pres.7spikes.saleoftheday.offersmodels-{0}-{1}-{2}-{3}-{4}", "sitegeek.pres.saleoftheday");

    public static CacheKey SaleOfTheDayPictureThumbsCacheKey => new("sitegeek.pres.saleoftheday.picturethumbs-{0}-{1}-{2}-{3}-{4}-{5}", "sitegeek.pres.saleoftheday");

    #endregion

    #region Smart Product Collections

    public const string SmartProductCollectionsBaseCacheKey = "sitegeek.pres.smartproductcollections";

    public static CacheKey SmartProductCollectionsWidgetsPerStoreCacheKey =>
        new("sitegeek.pres.smartproductcollections{0}", "sitegeek.pres.smartproductcollections");

    public static CacheKey SmartProductCollectionsGroupItemsCacheKey =>
        new("sitegeek.pres.smartproductcollectionsgroup-item-{0}-{1}-{2}", "sitegeek.pres.smartproductcollections");

    public static CacheKey SmartProductCollectionsProductCollectionsForWidgetsCacheKey =>
        new("sitegeek.pres.smartproductcollectionsproduct-collection-{0}-{1}-{2}", "sitegeek.pres.smartproductcollections");

    #endregion

    #region Smart SEO

    public const string CacheKeyPattern = "sitegeek.model.smart-seo.";

    public static CacheKey CategoryModelCacheKey =>
        new("sitegeek.model.smart-seo.category.id-{0}.store.id-{1}.language.id-{2}.page.number-{3}", "sitegeek.model.smart-seo.");

    public static CacheKey ManufacturerModelCacheKey =>
        new("sitegeek.model.smart-seo.manufacturer.id-{0}.store.id-{1}.language.id-{2}.page.number-{3}", "sitegeek.model.smart-seo.");

    public static CacheKey ProductModelCacheKey =>
        new("sitegeek.model.smart-seo.product.id-{0}.store.id-{1}.language.id-{2}", "sitegeek.model.smart-seo.");

    #endregion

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
    public static CacheKey LocaleStringResourcesByNameCacheKey => new CacheKey("localestringresource.byname.{0}-{1}", LocaleStringResourcesByNamePrefix, SiteGeekEntityCacheDefaults<LocaleStringResource>.Prefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : language ID
    /// </remarks>
    public static string LocaleStringResourcesByNamePrefix => "localestringresource.byname.{0}";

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
    public static CacheKey LocalizedPropertyCacheKey => new CacheKey("localizedproperty.value.{0}-{1}-{2}-{3}");

    #endregion

    #region Discounts

    /// <summary>
    /// Key for caching
    /// </summary>
    /// <remarks>
    /// {0} : coupon code
    /// {1} : discount name
    /// {2} : is active
    /// </remarks>
    public static CacheKey DiscountAllCacheKey => new("SiteGeek.discount.all.{0}-{1}-{2}", SiteGeekEntityCacheDefaults<Discount>.AllPrefix);

    #endregion

    #region Premissions

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer role ID
    /// </remarks>
    public static CacheKey PermissionRecordsAllCacheKey => new("SiteGeek.permissionrecord.all.{0}", SiteGeekEntityCacheDefaults<PermissionRecord>.AllPrefix);

    #endregion

    #region Catalog

    #region Categories

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : current store ID
    /// {1} : roles of the current user
    /// {2} : show hidden records?
    /// </remarks>
    public static CacheKey CategoriesAllCacheKey => new("SiteGeek.category.all.{0}-{1}-{2}", SiteGeekEntityCacheDefaults<Category>.AllPrefix);

    #endregion

    #region Product tags

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// {1} : hash of list of customer roles IDs
    /// {2} : show hidden records?
    /// </remarks>
    public static CacheKey ProductTagCountCacheKey => new("SiteGeek.producttag.count.{0}-{1}-{2}", SiteGeekEntityCacheDefaults<ProductTag>.Prefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : product ID
    /// </remarks>
    public static CacheKey ProductTagsByProductCacheKey => new("SiteGeek.producttag.byproduct.{0}", SiteGeekEntityCacheDefaults<ProductTag>.Prefix);

    #endregion

    #endregion
}