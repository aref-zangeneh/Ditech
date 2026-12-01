using Application.Caching;
using Domain.Entities.Customers;

namespace Infrastructure.EventConsumers;

/// <summary>
/// Represents a customer password cache event consumer
/// </summary>
public partial class CustomerPasswordCacheEventConsumer : CacheEventConsumer<CustomerPassword>
{
}
