using Application.Caching;
using Domain.Entities.Customers;

namespace Infrastructure.EventConsumers;

/// <summary>
/// Represents an external authentication record cache event consumer
/// </summary>
public partial class ExternalAuthenticationRecordCacheEventConsumer : CacheEventConsumer<ExternalAuthenticationRecord>
{
}

