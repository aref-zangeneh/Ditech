using Application.SevenBlades.DTOs;
using Domain.Entities.Catalog;

namespace Framework.UI.SevenBlades.Interfaces;

public interface IAttributeFilterOptionsHelper
{
    Dictionary<int, List<Product>> PotentiallyAvailableAttributeOptionIds { get; }

    Task<IQueryable<Product>>
        GetProductsForAttributeFiltersAndDetermineAvailableAttributeOptionsForLaterRerievalAsync(
            IQueryable<Product> query, AttributeFilterModelDTO attributeFilterModelDTO);

    Task<IList<int>> GetAvailableProductVariantAttributeIdsForFilteredProductsAsync(IList<Product> products);

    Task<bool> DetermineWhetherPotentialProductMeetsAttributeFiltersAsync(Product product,
        AttributeFilterModelDTO attributeFilterModelDTO);
}
