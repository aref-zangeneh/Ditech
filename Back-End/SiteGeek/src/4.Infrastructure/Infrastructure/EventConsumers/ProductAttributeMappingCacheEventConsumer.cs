using Application.Caching;
using Domain.Entities.Catalog;

namespace Infrastructure.EventConsumers;


public partial class ProductAttributeMappingCacheEventConsumer : CacheEventConsumer<ProductAttributeMapping>
{
}


