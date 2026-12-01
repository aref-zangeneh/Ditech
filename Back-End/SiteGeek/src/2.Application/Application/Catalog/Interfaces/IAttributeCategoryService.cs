using Domain.Entities.Catalog;
using SharedKernel;

namespace Application.Catalog.Interfaces;

/// <summary>
/// Attribute category service interface
/// </summary>
public partial interface IAttributeCategoryService
{
    /// <summary>
    /// Gets specification attribute categories by category identifier
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of specification attribute categories
    /// </returns>
    Task<IList<SpecificationAttributeCategory>> GetAttributeCategoryByIdAsync(int categoryId);

    /// <summary>
    /// Gets specification attributes by product identifier
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of specification attributes
    /// </returns>
    Task<IList<SpecificationAttribute>> GetSpecificationAttributeCategoryByPrductId(int productId);

    /// <summary>
    /// Gets specification attribute options by specification attribute identifier
    /// </summary>
    /// <param name="attributeId">Specification attribute identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of specification attribute options
    /// </returns>
    Task<IList<SpecificationAttributeOption>> GetSpecificationAttributeOptionCategoryByPrductId(int attributeId);

    /// <summary>
    /// Searches specification attribute groups
    /// </summary>
    /// <param name="showHidden">Whether to include hidden records</param>
    /// <param name="attributeGroupName">Attribute group name</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the paged list of attribute groups
    /// </returns>
    Task<IPagedList<SpecificationAttributeGroup>> SearchAttributeGroupsAsync(
        bool showHidden,
        string attributeGroupName,
        int pageIndex,
        int pageSize,
        int storeId = 1);
}