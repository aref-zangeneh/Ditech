using Domain.Entities.Catalog;
using Domain.Entities.Vendors;

namespace Application.JCarousels;

/// <summary>
/// Represents a service for retrieving entities mapped to a JCarousel
/// </summary>
public interface IItemsMappingService
{
    /// <summary>
    /// Retrieves the list of products mapped to a specific JCarousel.
    /// </summary>
    /// <param name="jCarouselId">The JCarousel identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of mapped products.
    /// </returns>
    Task<IList<Product>> GetProductsMappedToTheJCarouselAsync(int jCarouselId);

    /// <summary>
    /// Retrieves the list of categories mapped to a specific JCarousel.
    /// </summary>
    /// <param name="jCarouselId">The JCarousel identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of mapped categories.
    /// </returns>
    Task<List<Category>> GetCategoriesMappedToTheJCarouselAsync(int jCarouselId);

    /// <summary>
    /// Retrieves the list of manufacturers mapped to a specific JCarousel.
    /// </summary>
    /// <param name="jCarouselId">The JCarousel identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of mapped manufacturers.
    /// </returns>
    Task<List<Manufacturer>> GetManufacturersMappedToTheJCarouselAsync(int jCarouselId);

    /// <summary>
    /// Retrieves the list of vendors mapped to a specific JCarousel.
    /// </summary>
    /// <param name="jCarouselId">The JCarousel identifier.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of mapped vendors.
    /// </returns>
    Task<List<Vendor>> GetVendorsMappedToTheJCarouselAsync(int jCarouselId);
}
