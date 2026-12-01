using Domain.Entities.ProductRibbons;

namespace Application.ProductRibbons;

/// <summary>
/// Represents a service for managing product ribbons and related UI elements.
/// </summary>
public interface IProductRibbonService
{
    /// <summary>
    /// Inserts a new product ribbon along with its category and product page ribbon details.
    /// </summary>
    /// <param name="productRibbon">The product ribbon entity.</param>
    /// <param name="categoryPageRibbon">The category page ribbon details.</param>
    /// <param name="productPageRibbon">The product page ribbon details.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertProductRibbonAsync(ProductRibbon productRibbon, CategoryPageRibbon categoryPageRibbon,
        ProductPageRibbon productPageRibbon);

    /// <summary>
    /// Updates an existing product ribbon and its category and product page ribbon details.
    /// </summary>
    /// <param name="productRibbon">The product ribbon entity.</param>
    /// <param name="categoryPageRibbon">The updated category page ribbon.</param>
    /// <param name="productPageRibbon">The updated product page ribbon.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateProductRibbonAsync(ProductRibbon productRibbon, CategoryPageRibbon categoryPageRibbon,
        ProductPageRibbon productPageRibbon);

    /// <summary>
    /// Updates an existing product ribbon without modifying its page ribbon details.
    /// </summary>
    /// <param name="productRibbon">The product ribbon entity.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateProductRibbonAsync(ProductRibbon productRibbon);

    /// <summary>
    /// Deletes a product ribbon.
    /// </summary>
    /// <param name="productRibbon">The product ribbon to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteProductRibbonAsync(ProductRibbon productRibbon);

    /// <summary>
    /// Retrieves all product ribbons.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of product ribbons.</returns>
    Task<List<ProductRibbon>> GetAllProductRibbonsAsync();

    /// <summary>
    /// Retrieves all available (active) product ribbons.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of available product ribbons.</returns>
    Task<List<ProductRibbon>> GetAllAvailableProductRibbonsAsync();

    /// <summary>
    /// Retrieves a product ribbon by its identifier.
    /// </summary>
    /// <param name="productRibbonId">The product ribbon ID.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the product ribbon.</returns>
    Task<ProductRibbon> GetProductRibbonByIdAsync(int productRibbonId);

    /// <summary>
    /// Retrieves category page ribbon details by product ribbon ID.
    /// </summary>
    /// <param name="productRibbonId">The product ribbon ID.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the category page ribbon.</returns>
    Task<CategoryPageRibbon> GetCategoryPageRibbonByProductRibbonIdAsync(int productRibbonId);

    /// <summary>
    /// Retrieves product page ribbon details by product ribbon ID.
    /// </summary>
    /// <param name="productRibbonId">The product ribbon ID.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the product page ribbon.</returns>
    Task<ProductPageRibbon> GetProductPageRibbonByProductRibbonIdAsync(int productRibbonId);

    /// <summary>
    /// Inserts a new ribbon picture.
    /// </summary>
    /// <param name="ribbonPicture">The ribbon picture entity.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertRibbonPictureAsync(RibbonPicture ribbonPicture);

    /// <summary>
    /// Deletes a ribbon picture.
    /// </summary>
    /// <param name="ribbonPicture">The ribbon picture to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteRibbonPictureAsync(RibbonPicture ribbonPicture);

    /// <summary>
    /// Retrieves all ribbon pictures.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of ribbon pictures.</returns>
    Task<List<RibbonPicture>> GetAllRibbonPicturesAsync();

    /// <summary>
    /// Retrieves a ribbon picture by its identifier.
    /// </summary>
    /// <param name="ribbonPictureId">The ribbon picture ID.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the ribbon picture.</returns>
    Task<RibbonPicture> GetRibbonPictureByIdAsync(int? ribbonPictureId);
}
