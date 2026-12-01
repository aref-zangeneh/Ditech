using Domain.Entities.Catalog;

namespace Framework.UI.SevenBlades.Interfaces;

public interface IStoreHelper
{
    Task<IQueryable<Product>> GetProductsForCurrentStoreAsync(IQueryable<Product> productsQuery);
}
