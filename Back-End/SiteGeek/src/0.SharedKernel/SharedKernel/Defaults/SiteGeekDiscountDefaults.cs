using SharedKernel.Caching;

namespace SharedKernel.Defaults;

/// <summary>
/// Represents default values related to discounts services
/// </summary>
public static partial class SiteGeekDiscountDefaults
{
    /// <summary>
    /// Gets the query parameter name to retrieve discount coupon code from URL
    /// </summary>
    public static string DiscountCouponQueryParameter => "discountcoupon";

    #region Caching defaults

    /// <summary>
    /// Key for discount requirement of a certain discount
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// </remarks>
    public static CacheKey DiscountRequirementsByDiscountCacheKey => new("SiteGeek.discountrequirement.bydiscount.{0}");

    /// <summary>
    /// Key for caching
    /// </summary>
    /// <remarks>
    /// {0} : parent id
    /// </remarks>
    public static CacheKey DiscountRequirementsByParentCacheKey => new("SiteGeek.discountrequirement.byparent.{0}");

    /// <summary>
    /// Key for caching
    /// </summary>
    /// <remarks>
    /// {0} - entity type
    /// {1} - entity id
    /// </remarks>
    public static CacheKey AppliedDiscountsCacheKey => new("SiteGeek.discount.applied.{0}-{1}", AppliedDiscountsCachePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string AppliedDiscountsCachePrefix => "SiteGeek.discount.applied.";

    /// <summary>
    /// Key for category IDs of a discount
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// {1} : roles of the current user
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey CategoryIdsByDiscountCacheKey => new("SiteGeek.discount.categoryids.bydiscount.{0}-{1}-{2}", CategoryIdsByDiscountPrefix, CategoryIdsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// </remarks>
    public static string CategoryIdsByDiscountPrefix => "SiteGeek.discount.categoryids.bydiscount.{0}";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CategoryIdsPrefix => "SiteGeek.discount.categoryids.bydiscount.";

    /// <summary>
    /// Key for manufacturer IDs of a discount
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// {1} : roles of the current user
    /// {2} : current store ID
    /// </remarks>
    public static CacheKey ManufacturerIdsByDiscountCacheKey => new("SiteGeek.discount.manufacturerids.bydiscount.{0}-{1}-{2}", ManufacturerIdsByDiscountPrefix, ManufacturerIdsPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : discount id
    /// </remarks>
    public static string ManufacturerIdsByDiscountPrefix => "SiteGeek.discount.manufacturerids.bydiscount.{0}";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string ManufacturerIdsPrefix => "SiteGeek.discount.manufacturerids.bydiscount.";

    #endregion
}