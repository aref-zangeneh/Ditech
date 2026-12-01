using Application.Caching;
using Application.Events.Customers;
using Domain.Defaults;
using Domain.Interfaces;
using CustomerEntity = Domain.Entities.Customers.Customer;

namespace Infrastructure.EventConsumers;

/// <summary>
/// Represents a customer cache event consumer
/// </summary>
public partial class CustomerCacheEventConsumer : CacheEventConsumer<CustomerEntity>, IConsumer<CustomerPasswordChangedEvent>
{
    #region Methods

    /// <summary>
    /// Handle password changed event
    /// </summary>
    /// <param name="eventMessage">Event message</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task HandleEventAsync(CustomerPasswordChangedEvent eventMessage)
    {
        await RemoveAsync(SiteGeekCustomerServicesDefaults.CustomerPasswordLifetimeCacheKey, eventMessage.Password.CustomerId);
    }

    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(CustomerEntity entity)
    {
        await RemoveByPrefixAsync(SiteGeekCustomerServicesDefaults.CustomerCustomerRolesByCustomerPrefix, entity);
        await RemoveByPrefixAsync(SiteGeekCustomerServicesDefaults.CustomerAddressesByCustomerPrefix, entity);
        await RemoveByPrefixAsync(SiteGeekOrderDefaults.ShoppingCartItemsByCustomerPrefix, entity);

        if (string.IsNullOrEmpty(entity.SystemName))
            return;

        await RemoveAsync(SiteGeekCustomerServicesDefaults.CustomerBySystemNameCacheKey, entity.SystemName);
        await RemoveAsync(SiteGeekCustomerServicesDefaults.CustomerByGuidCacheKey, entity.CustomerGuid);
    }

    #endregion
}
