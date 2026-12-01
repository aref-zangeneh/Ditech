using Application.Caching;
using Domain.Entities.Catalog;

namespace Infrastructure.EventConsumers;


public partial class ProductAttributeCacheEventConsumer : CacheEventConsumer<ProductAttribute>
{

    protected override async Task ClearCacheAsync(ProductAttribute entity)
    {

        await RemoveByPrefixAsync("SiteGeek.predefinedproductattributevalue.byattribute.");
    }
}

