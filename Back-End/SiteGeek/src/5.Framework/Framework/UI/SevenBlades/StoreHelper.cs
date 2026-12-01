using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Stores;
using Domain.Interfaces.Persistence;
using Framework.UI.SevenBlades.Interfaces;
using SharedKernel.Settings.Catalog;

namespace Framework.UI.SevenBlades;

public class StoreHelper : IStoreHelper
{
    private readonly CatalogSettings _catalogSettings;
    private readonly IStoreContext _storeContext;
    private readonly IRepository<StoreMapping> _storeMappingRepository;

    public StoreHelper(IRepository<StoreMapping> storeMappingRepository, IStoreContext storeContext,
        CatalogSettings catalogSettings)
    {
        _storeMappingRepository = storeMappingRepository;
        _storeContext = storeContext;
        _catalogSettings = catalogSettings;
    }

    public async Task<IQueryable<Product>> GetProductsForCurrentStoreAsync(IQueryable<Product> productsQuery)
    {
        var storeId = (await _storeContext.GetCurrentStoreAsync()).Id;
        if (!_catalogSettings.IgnoreStoreLimitations && storeId > 0)
            productsQuery = from p in productsQuery
                            join sm in _storeMappingRepository.Table on p.Id equals sm.EntityId into p_sm
                            from sm in p_sm.DefaultIfEmpty()
                            where !p.LimitedToStores || (sm.EntityName == "Product" && storeId == sm.StoreId)
                            select p;
        return productsQuery;
    }
}
