using Application.Caching;
using Domain.Defaults;
using Domain.Entities.Media;

namespace Infrastructure.EventConsumers;

/// <summary>
/// Represents a picture cache event consumer
/// </summary>
public partial class PictureCacheEventConsumer : CacheEventConsumer<Picture>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(Picture entity)
    {
        await RemoveByPrefixAsync(SiteGeekMediaDefaults.ThumbsExistsPrefix);
    }
}

