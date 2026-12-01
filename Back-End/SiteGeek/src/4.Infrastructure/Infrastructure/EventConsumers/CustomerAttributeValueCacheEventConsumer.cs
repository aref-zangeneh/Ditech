using Application.Caching;
using Domain.Defaults;
using Domain.Entities.Customers;

namespace Infrastructure.EventConsumers;

/// <summary>
/// Represents a customer attribute value cache event consumer
/// </summary>
public partial class CustomerAttributeValueCacheEventConsumer : CacheEventConsumer<CustomerAttributeValue>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(CustomerAttributeValue entity)
    {
        await RemoveAsync(SiteGeekCustomerServicesDefaults.CustomerAttributeValuesByAttributeCacheKey, entity.CustomerAttributeId);
    }
}
