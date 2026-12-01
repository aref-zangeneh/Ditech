using Application.SevenBlades.DTOs;
using Domain.Entities.Catalog;

namespace Framework.UI.SevenBlades.Interfaces;

public interface ISpecificationFilterOptionsHelper
{
    Dictionary<int, List<Product>> PotentiallyAvailableSpecificationOptionIds { get; }

    Task<IQueryable<Product>>
        GetProductsForSpecificationFiltersAndDetermineAvailableSpecificationOptionsForLaterRetrievalAsync(
            IQueryable<Product> query, SpecificationFilterModelDTO specificationFilterModelDto);

    Task<IList<int>> GetAvailableSpecificationAttributeOptionsIdsForFilteredProductsAsync(IList<Product> products);
}
