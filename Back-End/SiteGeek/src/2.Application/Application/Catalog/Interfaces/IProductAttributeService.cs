using Domain.Entities.Catalog;
using SharedKernel;

namespace Application.Catalog.Interfaces;

/// <summary>
/// Product attribute service interface
/// </summary>
public partial interface IProductAttributeService
{
    #region Product attributes

    /// <summary>
    /// Deletes a product attribute
    /// </summary>
    /// <param name="productAttribute">Product attribute</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteProductAttributeAsync(ProductAttribute productAttribute);

    /// <summary>
    /// Deletes product attributes
    /// </summary>
    /// <param name="productAttributes">Product attributes</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteProductAttributesAsync(IList<ProductAttribute> productAttributes);

    /// <summary>
    /// Gets all product attributes
    /// </summary>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attributes
    /// </returns>
    Task<IPagedList<ProductAttribute>> GetAllProductAttributesAsync(int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>
    /// Gets a product attribute 
    /// </summary>
    /// <param name="productAttributeId">Product attribute identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute 
    /// </returns>
    Task<ProductAttribute> GetProductAttributeByIdAsync(int productAttributeId);

    /// <summary>
    /// Gets product attributes 
    /// </summary>
    /// <param name="productAttributeIds">Product attribute identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attributes
    /// </returns>
    Task<IList<ProductAttribute>> GetProductAttributeByIdsAsync(int[] productAttributeIds);

    /// <summary>
    /// Inserts a product attribute
    /// </summary>
    /// <param name="productAttribute">Product attribute</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertProductAttributeAsync(ProductAttribute productAttribute);

    /// <summary>
    /// Updates the product attribute
    /// </summary>
    /// <param name="productAttribute">Product attribute</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateProductAttributeAsync(ProductAttribute productAttribute);

    /// <summary>
    /// Returns a list of IDs of not existing attributes
    /// </summary>
    /// <param name="attributeId">The IDs of the attributes to check</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of IDs not existing attributes
    /// </returns>
    Task<int[]> GetNotExistingAttributesAsync(int[] attributeId);

    /// <summary>
    /// Updates the product attribute value
    /// </summary>
    /// <param name="productAttributeValue">The product attribute value</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateProductAttributeValueAsync(ProductAttributeValue productAttributeValue);
    #endregion

    #region Product attributes mappings

    /// <summary>
    /// Deletes a product attribute mapping
    /// </summary>
    /// <param name="productAttributeMapping">Product attribute mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteProductAttributeMappingAsync(ProductAttributeMapping productAttributeMapping);

    /// <summary>
    /// Gets product attribute mappings by product identifier
    /// </summary>
    /// <param name="productId">The product identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute mapping collection
    /// </returns>
    Task<IList<ProductAttributeMapping>> GetProductAttributeMappingsByProductIdAsync(int productId);

    /// <summary>
    /// Checks whether any attribute is associated with a product
    /// </summary>
    /// <param name="productId">The product identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result indicates whether any attributes exist for the product
    /// </returns>
    Task<bool> IsAnyAttributeByProductId(int productId);

    /// <summary>
    /// Gets a product attribute mapping
    /// </summary>
    /// <param name="productAttributeMappingId">Product attribute mapping identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute mapping
    /// </returns>
    Task<ProductAttributeMapping> GetProductAttributeMappingByIdAsync(int productAttributeMappingId);

    /// <summary>
    /// Gets product attribute mappings by identifiers
    /// </summary>
    /// <param name="productAttributeMappingIds">The array of mapping identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of product attribute mappings
    /// </returns>
    Task<IList<ProductAttributeMapping>> GetProductAttributeMappingByIdsAsync(int[] productAttributeMappingIds);

    /// <summary>
    /// Inserts a product attribute mapping
    /// </summary>
    /// <param name="productAttributeMapping">The product attribute mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertProductAttributeMappingAsync(ProductAttributeMapping productAttributeMapping);

    /// <summary>
    /// Updates the product attribute mapping
    /// </summary>
    /// <param name="productAttributeMapping">The product attribute mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateProductAttributeMappingAsync(ProductAttributeMapping productAttributeMapping);

    #endregion

    #region Product attribute values

    /// <summary>
    /// Deletes a product attribute value
    /// </summary>
    /// <param name="productAttributeValue">Product attribute value</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteProductAttributeValueAsync(ProductAttributeValue productAttributeValue);

    /// <summary>
    /// Gets product attribute values by product attribute mapping identifier
    /// </summary>
    /// <param name="productAttributeMappingId">The product attribute mapping identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute values
    /// </returns>
    Task<IList<ProductAttributeValue>> GetProductAttributeValuesAsync(int productAttributeMappingId);

    /// <summary>
    /// Gets a product attribute value
    /// </summary>
    /// <param name="productAttributeValueId">Product attribute value identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute value
    /// </returns>
    Task<ProductAttributeValue> GetProductAttributeValueByIdAsync(int productAttributeValueId);

    /// <summary>
    /// Gets product attribute values by their identifiers
    /// </summary>
    /// <param name="productAttributeValueIds">The array of attribute value identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of product attribute values
    /// </returns>
    Task<IList<ProductAttributeValue>> GetProductAttributeValueByIdsAsync(int[] productAttributeValueIds);

    /// <summary>
    /// Gets a product attribute value by its identifier without using cache
    /// </summary>
    /// <param name="productAttributeValueId">Product attribute value identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute value
    /// </returns>
    Task<ProductAttributeValue> GetProductAttributeValueByIdNoCashingAsync(int productAttributeValueId);

    /// <summary>
    /// Gets a product attribute value by associated product
    /// </summary>
    /// <param name="associatedProductId">Associated Product id</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute value
    /// </returns>
    Task<List<ProductAttributeValue>> GetProductAttributeValuesByAssociatedProductId(int associatedProductId);

    /// <summary>
    /// Gets a single product attribute value by associated product identifier
    /// </summary>
    /// <param name="associatedProductId">Associated product identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute value
    /// </returns>
    Task<ProductAttributeValue> GetProductAttributeValueByAssociatedProductId(int associatedProductId);

    /// <summary>
    /// Inserts a product attribute value
    /// </summary>
    /// <param name="productAttributeValue">The product attribute value</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertProductAttributeValueAsync(ProductAttributeValue productAttributeValue);

    #endregion

    #region Predefined product attribute values

    /// <summary>
    /// Deletes a predefined product attribute value
    /// </summary>
    /// <param name="ppav">Predefined product attribute value</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeletePredefinedProductAttributeValueAsync(PredefinedProductAttributeValue ppav);

    /// <summary>
    /// Gets predefined product attribute values by product attribute identifier
    /// </summary>
    /// <param name="productAttributeId">The product attribute identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute mapping collection
    /// </returns>
    Task<IList<PredefinedProductAttributeValue>> GetPredefinedProductAttributeValuesAsync(int productAttributeId);

    /// <summary>
    /// Gets a predefined product attribute value
    /// </summary>
    /// <param name="id">Predefined product attribute value identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the predefined product attribute value
    /// </returns>
    Task<PredefinedProductAttributeValue> GetPredefinedProductAttributeValueByIdAsync(int id);

    /// <summary>
    /// Inserts a predefined product attribute value
    /// </summary>
    /// <param name="ppav">The predefined product attribute value</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertPredefinedProductAttributeValueAsync(PredefinedProductAttributeValue ppav);

    /// <summary>
    /// Updates the predefined product attribute value
    /// </summary>
    /// <param name="ppav">The predefined product attribute value</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdatePredefinedProductAttributeValueAsync(PredefinedProductAttributeValue ppav);

    /// <summary>
    /// Searches for a predefined product attribute value by color code and/or color name
    /// </summary>
    /// <param name="colorCode">The color code to search (optional)</param>
    /// <param name="colorName">The color name to search (optional)</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the matching predefined product attribute value, if found
    /// </returns>
    Task<PredefinedProductAttributeValue> SearchColorAsync(string colorCode = "", string colorName = "");

    #endregion

    #region Product attribute combinations

    /// <summary>
    /// Deletes a product attribute combination
    /// </summary>
    /// <param name="combination">Product attribute combination</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteProductAttributeCombinationAsync(ProductAttributeCombination combination);

    /// <summary>
    /// Deletes multiple product attribute combinations
    /// </summary>
    /// <param name="combinations">The list of combinations to delete</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteProductAttributeCombinationsAsync(IList<ProductAttributeCombination> combinations);

    /// <summary>
    /// Gets all product attribute combinations
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute combinations
    /// </returns>
    Task<IList<ProductAttributeCombination>> GetAllProductAttributeCombinationsAsync(int productId);

    /// <summary>
    /// Gets product attribute combinations for multiple products
    /// </summary>
    /// <param name="productIds">The array of product identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute combinations
    /// </returns>
    Task<IList<ProductAttributeCombination>> GetAllProductsAttributeCombinationsAsync(int[] productIds);

    /// <summary>
    /// Gets a product attribute combination
    /// </summary>
    /// <param name="productAttributeCombinationId">Product attribute combination identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute combination
    /// </returns>
    Task<ProductAttributeCombination> GetProductAttributeCombinationByIdAsync(int productAttributeCombinationId);

    /// <summary>
    /// Gets product attribute combinations by their identifiers
    /// </summary>
    /// <param name="productCombinationIds">The array of combination identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute combinations
    /// </returns>
    Task<IList<ProductAttributeCombination>> GetProductAttributeCombinationsByIdsAsync(int[] productCombinationIds);


    /// <summary>
    /// Gets a product attribute combination by SKU
    /// </summary>
    /// <param name="sku">SKU</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product attribute combination
    /// </returns>
    Task<ProductAttributeCombination> GetProductAttributeCombinationBySkuAsync(string sku);

    /// <summary>
    /// Inserts a product attribute combination
    /// </summary>
    /// <param name="combination">Product attribute combination</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertProductAttributeCombinationAsync(ProductAttributeCombination combination);

    /// <summary>
    /// Updates a product attribute combination
    /// </summary>
    /// <param name="combination">Product attribute combination</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateProductAttributeCombinationAsync(ProductAttributeCombination combination);

    #endregion
}