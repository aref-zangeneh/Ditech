using Domain.Entities.Catalog;

namespace Application.SmartProductCollections;

/// <summary>
/// Smart product collections service interface
/// </summary>
public interface ISmartProductCollectionsService
{
    /// <summary>
    /// Gets all products on sale based on the specified filters.
    /// </summary>
    /// <param name="categoryIds">List of category identifiers; null to ignore</param>
    /// <param name="manufacturerIds">List of manufacturer identifiers; null to ignore</param>
    /// <param name="vendorId">Vendor identifier</param>
    /// <param name="numberOfProducts">Number of products to return</param>
    /// <param name="showHidden">Indicates whether to include hidden products</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of products on sale
    /// </returns>
    Task<IList<Product>> GetAllProductsOnSaleAsync(IList<int> categoryIds = null, IList<int> manufacturerIds = null,
        int vendorId = 0, int numberOfProducts = 1, bool showHidden = false);
}
