using Application.Caching;
using Domain.Entities.Affiliates;

namespace Infrastructure.EventConsumers
{
    /// <summary>
    /// Represents an affiliate cache event consumer
    /// </summary>
    public partial class AffiliateCacheEventConsumer : CacheEventConsumer<Affiliate>
    {
    }
}
