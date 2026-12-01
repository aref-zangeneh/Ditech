using Application.Caching;
using Domain.Defaults;
using Domain.Entities.Customers;

namespace Infrastructure.EventConsumers;

/// <summary>
/// Represents a customer role mapping cache event consumer
/// </summary>
public partial class CustomerCustomerRoleMappingCacheEventConsumer : CacheEventConsumer<CustomerCustomerRoleMapping>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(CustomerCustomerRoleMapping entity)
    {
        await RemoveByPrefixAsync(SiteGeekCustomerServicesDefaults.CustomerCustomerRolesPrefix);
    }
}
