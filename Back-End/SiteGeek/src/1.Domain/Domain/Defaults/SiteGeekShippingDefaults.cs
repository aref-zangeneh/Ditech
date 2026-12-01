using Domain.Entities.Shipping;
using SharedKernel.Caching;

namespace Domain.Defaults;

/// <summary>
/// Represents default values related to shipping services
/// </summary>
public static partial class SiteGeekShippingDefaults
{
    #region Caching defaults

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : stateProvince identifier
    /// </remarks>
    public static CacheKey ShippingMethodsAllCacheKey => new CacheKey("SiteGeek.shippingmethod.all.{0}", SiteGeekEntityCacheDefaults<ShippingMethod>.AllPrefix);

    #endregion
}
