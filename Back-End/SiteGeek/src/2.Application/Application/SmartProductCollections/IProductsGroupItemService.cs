using Domain.Entities.Catalog;
using Domain.Entities.SmartProductCollections;
using Domain.Entities.SmartProductCollections.Enums;

namespace Application.SmartProductCollections;

/// <summary>
/// Products group item service interface
/// </summary>
public interface IProductsGroupItemService
{
    /// <summary>
    /// Gets all items for a specific products group.
    /// </summary>
    /// <param name="id">Group identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of products group items
    /// </returns>
    Task<IList<ProductsGroupItem>> GetAllItemsForGroupAsync(int id);

    /// <summary>
    /// Gets a products group item by its identifier.
    /// </summary>
    /// <param name="id">Group item identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the products group item
    /// </returns>
    Task<ProductsGroupItem> GetGroupItemByIdAsync(int id);

    /// <summary>
    /// Creates a new products group item.
    /// </summary>
    /// <param name="groupItem">The products group item to create</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task CreateGroupItemAsync(ProductsGroupItem groupItem);

    /// <summary>
    /// Updates an existing products group item.
    /// </summary>
    /// <param name="groupItem">The products group item to update</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task UpdateGroupItemAsync(ProductsGroupItem groupItem);

    /// <summary>
    /// Deletes a products group item.
    /// </summary>
    /// <param name="groupItem">The products group item to delete</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task DeleteGroupItemAsync(ProductsGroupItem groupItem);

    /// <summary>
    /// Gets the list of product identifiers mapped to a specific group item.
    /// </summary>
    /// <param name="itemId">Group item identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of mapped product identifiers
    /// </returns>
    Task<IList<int>> GetMappedProductsAsync(int itemId);

    /// <summary>
    /// Prepares a list of bestseller products.
    /// </summary>
    /// <param name="numberOfProducts">Number of products to return</param>
    /// <param name="storeId">Store identifier</param>
    /// <param name="isAdmin">Indicates whether the context is administrative</param>
    /// <param name="categoryIds">List of category identifiers; null to ignore</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of bestseller products
    /// </returns>
    Task<IList<Product>> PrepareBestsellerProductsAsync(int numberOfProducts, int storeId, bool isAdmin,
        IList<int> categoryIds = null);

    /// <summary>
    /// Gets products based on the specified source type and filters.
    /// </summary>
    /// <param name="groupItemId">Group item identifier</param>
    /// <param name="sourceType">The source type for selecting products</param>
    /// <param name="numberOfProducts">Number of products to return</param>
    /// <param name="entityId">Related entity identifier</param>
    /// <param name="sortMethod">Sorting method for the products</param>
    /// <param name="storeId">Store identifier</param>
    /// <param name="isAdmin">Indicates whether the context is administrative</param>
    /// <param name="showProductsFromSubcategories">Indicates whether to include products from subcategories</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of products based on the source type
    /// </returns>
    Task<IList<Product>> GetProductsBasedOnSourceTypeAsync(int groupItemId, ProductsSourceType sourceType,
        int numberOfProducts, int entityId = 0, ProductsSortMethod sortMethod = ProductsSortMethod.DefaultOrder,
        int storeId = 0, bool isAdmin = false, bool showProductsFromSubcategories = true);
}
