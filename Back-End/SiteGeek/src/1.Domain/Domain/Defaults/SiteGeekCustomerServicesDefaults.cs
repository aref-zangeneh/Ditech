using Domain.Entities.Customers;
using SharedKernel.Caching;

namespace Domain.Defaults;
/// <summary>
/// Represents default values related to customer services
/// </summary>
public static partial class SiteGeekCustomerServicesDefaults
{
    /// <summary>
    /// Gets a password salt key size
    /// </summary>
    public static int PasswordSaltKeySize => 5;

    /// <summary>
    /// Gets a max username length
    /// </summary>
    public static int CustomerUsernameLength => 100;

    /// <summary>
    /// Gets a default hash format for customer password
    /// </summary>
    public static string DefaultHashedPasswordFormat => "SHA512";

    /// <summary>
    /// Gets default prefix for customer
    /// </summary>
    public static string CustomerAttributePrefix => "customer_attribute_";

    #region Caching defaults

    #region Customer

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : system name
    /// </remarks>
    public static CacheKey CustomerBySystemNameCacheKey => new CacheKey("SiteGeek.customer.bysystemname.{0}");

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer GUID
    /// </remarks>
    public static CacheKey CustomerByGuidCacheKey => new CacheKey("SiteGeek.customer.byguid.{0}");

    #endregion

    #region Customer attributes

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer attribute ID
    /// </remarks>
    public static CacheKey CustomerAttributeValuesByAttributeCacheKey => new CacheKey("SiteGeek.customerattributevalue.byattribute.{0}");

    #endregion

    #region Customer roles

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : show hidden records?
    /// </remarks>
    public static CacheKey CustomerRolesAllCacheKey => new CacheKey("SiteGeek.customerrole.all.{0}", SiteGeekEntityCacheDefaults<CustomerRole>.AllPrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : system name
    /// </remarks>
    public static CacheKey CustomerRolesBySystemNameCacheKey => new CacheKey("SiteGeek.customerrole.bysystemname.{0}", CustomerRolesBySystemNamePrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CustomerRolesBySystemNamePrefix => "SiteGeek.customerrole.bysystemname.";

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// {1} : show hidden
    /// </remarks>
    public static CacheKey CustomerRoleIdsCacheKey => new CacheKey("SiteGeek.customer.customerrole.ids.{0}-{1}", CustomerCustomerRolesPrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// {1} : show hidden
    /// </remarks>
    public static CacheKey CustomerRolesCacheKey => new CacheKey("SiteGeek.customer.customerrole.{0}-{1}", CustomerCustomerRolesByCustomerPrefix, CustomerCustomerRolesPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CustomerCustomerRolesPrefix => "SiteGeek.customer.customerrole.";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// </remarks>
    public static string CustomerCustomerRolesByCustomerPrefix => "SiteGeek.customer.customerrole.{0}";

    #endregion

    #region Addresses

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// </remarks>
    public static CacheKey CustomerAddressesCacheKey => new CacheKey("SiteGeek.customer.addresses.{0}", CustomerAddressesPrefix);

    /// <summary>
    /// Gets a key for caching
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// {1} : address identifier
    /// </remarks>
    public static CacheKey CustomerAddressCacheKey => new CacheKey("SiteGeek.customer.addresses.address.{0}-{1}", CustomerAddressesByCustomerPrefix, CustomerAddressesPrefix);

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    public static string CustomerAddressesPrefix => "SiteGeek.customer.addresses.";

    /// <summary>
    /// Gets a key pattern to clear cache
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// </remarks>
    public static string CustomerAddressesByCustomerPrefix => "SiteGeek.customer.addresses.{0}";

    #endregion

    #region Customer password

    /// <summary>
    /// Gets a key for caching current customer password lifetime
    /// </summary>
    /// <remarks>
    /// {0} : customer identifier
    /// </remarks>
    public static CacheKey CustomerPasswordLifetimeCacheKey => new CacheKey("SiteGeek.customerpassword.lifetime.{0}");

    #endregion

    #endregion

}
