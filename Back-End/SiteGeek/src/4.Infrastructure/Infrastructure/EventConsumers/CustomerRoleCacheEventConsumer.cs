using Application.Caching;
using Domain.Defaults;
using Domain.Entities.Customers;

namespace Infrastructure.EventConsumers;

/// <summary>
/// Represents a customer role cache event consumer
/// </summary>
public partial class CustomerRoleCacheEventConsumer : CacheEventConsumer<CustomerRole>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(CustomerRole entity)
    {
        await RemoveByPrefixAsync(SiteGeekCustomerServicesDefaults.CustomerRolesBySystemNamePrefix);
        await RemoveByPrefixAsync(SiteGeekCustomerServicesDefaults.CustomerCustomerRolesPrefix);
    }
}

