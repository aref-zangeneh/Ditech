using Domain.Entities.Catalog;

namespace Framework.UI.SevenBlades.Interfaces;
public interface IAclHelper
{
    Task<IQueryable<Product>> GetAvailableProductsForCurrentCustomerAsync();
    Task<IQueryable<Manufacturer>> GetAvailableManufacturersForCurrentCustomerAsync();
    Task<IQueryable<Category>> GetAvailableCategoriesForCurrentCustomerAsync();
    Task<string> GetAllowedCustomerRolesIdsAsync();
    Task<Dictionary<int, int>> GetCategoryAndParentCategoryIdsForCurrentCustomerAsync();
}
