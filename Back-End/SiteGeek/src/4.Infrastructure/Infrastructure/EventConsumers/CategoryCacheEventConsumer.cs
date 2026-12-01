using Application.Caching;
using Domain.Defaults;
using Domain.Entities.Catalog;

namespace Infrastructure.EventConsumers;


public partial class CategoryCacheEventConsumer : CacheEventConsumer<Category>
{

    protected override async Task ClearCacheAsync(Category entity)
    {
        // Also clear the CategoriesAllCacheKey used by CategoryService.GetAllCategoriesAsync
        await RemoveByPrefixAsync(SiteGeekCatalogDefaults.CategoriesAllCacheKey.Key);
        await RemoveByPrefixAsync(SiteGeekCatalogDefaults.CategoriesByParentCategoryPrefix);
        await RemoveByPrefixAsync(SiteGeekCatalogDefaults.CategoriesChildIdsPrefix);
    }
}

