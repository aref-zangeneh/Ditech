using Application.Caching;
using Domain.Entities.Catalog;

namespace Infrastructure.EventConsumers;


public partial class PredefinedProductAttributeValueCacheEventConsumer : CacheEventConsumer<PredefinedProductAttributeValue>
{
    protected override async Task ClearCacheAsync(PredefinedProductAttributeValue entity)
    {
        await RemoveByPrefixAsync("SiteGeek.predefinedproductattributevalue.byattribute.");
    }
}


