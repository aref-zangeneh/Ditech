using Domain.Entities.Orders;
using SharedKernel.Caching;

namespace Domain.Defaults;
/// <summary>
/// Represents default values related to orders services
/// </summary>
public static partial class SiteGeekOrderDefaults
{
    #region Caching defaults

    #region Checkout attributes

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : store ID
    /// {1} : A value indicating whether we should exclude shippable attributes
    /// </remarks>
    public static CacheKey CheckoutAttributesAllCacheKey => new CacheKey("SiteGeek.checkoutattribute.all.{0}-{1}", SiteGeekEntityCacheDefaults<CheckoutAttribute>.AllPrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : checkout attribute ID
    /// </remarks>
    public static CacheKey CheckoutAttributeValuesAllCacheKey => new CacheKey("SiteGeek.checkoutattributevalue.byattribute.{0}");

    #endregion

    #region ShoppingCart

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer ID
    /// {1} : shopping cart type
    /// {2} : store ID
    /// {3} : product ID
    /// {4} : created from date
    /// {5} : created to date
    /// </remarks>
    public static CacheKey ShoppingCartItemsAllCacheKey => new CacheKey("SiteGeek.shoppingcartitem.all.{0}-{1}-{2}-{3}-{4}-{5}", ShoppingCartItemsByCustomerPrefix, SiteGeekEntityCacheDefaults<ShoppingCartItem>.AllPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// </remarks>
    public static string ShoppingCartItemsByCustomerPrefix => "SiteGeek.shoppingcartitem.all.{0}";


    #endregion

    #endregion
}