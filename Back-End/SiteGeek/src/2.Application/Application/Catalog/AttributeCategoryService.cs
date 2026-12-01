using Application.Catalog.Interfaces;
using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Extensions.Data;

namespace Application.Catalog;
public partial class AttributeCategoryService : IAttributeCategoryService
{
    #region Fields

    protected readonly IRepository<SpecificationAttributeCategory> _specificationAttCatRepository;
    protected readonly IRepository<SpecificationAttributeGroup> _specificationAttGroupRepository;
    protected readonly IRepository<ProductCategory> _productCategoryRepository;
    protected readonly IRepository<Category> _categoryRepository;
    protected readonly IRepository<SpecificationAttribute> _specificationAttributeRepository;
    protected readonly IRepository<SpecificationAttributeOption> _specificationAttributeOptionRepository;

    #endregion

    #region Ctor

    public AttributeCategoryService(IRepository<SpecificationAttributeCategory> specificationAttCatRepository,
        IRepository<SpecificationAttributeGroup> specificationAttGroupRepository,
        IRepository<ProductCategory> productCategoryRepository,
        IRepository<Category> categoryRepository,
        IRepository<SpecificationAttribute> specificationAttributeRepository,
        IRepository<SpecificationAttributeOption> specificationAttributeOptionRepository)
    {
        _specificationAttCatRepository = specificationAttCatRepository;
        _specificationAttGroupRepository = specificationAttGroupRepository;
        _productCategoryRepository = productCategoryRepository;
        _categoryRepository = categoryRepository;
        _specificationAttributeRepository = specificationAttributeRepository;
        _specificationAttributeOptionRepository = specificationAttributeOptionRepository;
    }

    #endregion

    #region Methods
    /// <summary>
    /// Retrieves a list of <see cref="SpecificationAttributeCategory"/> objects filtered by the given category ID.
    /// Projects the results to include only relevant properties from the original entity.
    /// Note: This method assumes that the repository supports both filtering and projection.
    /// </summary>
    /// <param name="categoryId">The ID of the category to filter by.</param>
    /// <returns>A list of matching <see cref="SpecificationAttributeCategory"/> entities with selected fields.</returns>
    public async Task<IList<SpecificationAttributeCategory>> GetAttributeCategoryByIdAsync(int categoryId)
    {
        return await _specificationAttCatRepository.Table
            .Where(x => x.Id == categoryId)
            .Select(x => new SpecificationAttributeCategory
            {
                Category = x.Category,
                CategoryId = x.CategoryId,
                Id = x.Id,
                SpecificationAttributeGroup = x.SpecificationAttributeGroup,
                SpecificationAttributeGroupId = x.SpecificationAttributeGroupId
            })
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves a list of <see cref="SpecificationAttribute"/> entities associated with a given product ID.
    /// This includes attributes linked through the product's categories and their associated specification attribute groups.
    /// </summary>
    /// <param name="productId">The ID of the product to retrieve specification attributes for.</param>
    /// <returns>A list of matching <see cref="SpecificationAttribute"/> entities.</returns>
    public async Task<IList<SpecificationAttribute>> GetSpecificationAttributeCategoryByPrductId(int productId)
    {
        var model = await (from map in _productCategoryRepository.Table
                           join
                               cat in _categoryRepository.Table on map.CategoryId equals cat.Id
                           join
                               attrcat in _specificationAttCatRepository.Table on cat.Id equals attrcat.CategoryId
                           join
                               satr in _specificationAttributeRepository.Table on attrcat.SpecificationAttributeGroupId equals satr.SpecificationAttributeGroupId
                           where map.ProductId == productId
                           select satr).ToListAsync();
        return model;
    }

    /// <summary>
    /// Retrieves a list of <see cref="SpecificationAttributeOption"/> entities based on a given specification attribute ID.
    /// </summary>
    /// <param name="attributeId">The ID of the specification attribute.</param>
    /// <returns>A list of associated <see cref="SpecificationAttributeOption"/> entities.</returns>
    public async Task<IList<SpecificationAttributeOption>> GetSpecificationAttributeOptionCategoryByPrductId(int attributeId)
    {
        var model = await (from option in _specificationAttributeOptionRepository.Table
                           where option.SpecificationAttributeId == attributeId
                           select option).ToListAsync();
        return model;
    }

    /// <summary>
    /// Searches for <see cref="SpecificationAttributeGroup"/> entities with optional filtering by name and visibility.
    /// Supports paging and is optionally scoped by store ID (store mapping logic can be applied if needed).
    /// </summary>
    /// <param name="showHidden">Indicates whether to include hidden groups (currently unused).</param>
    /// <param name="attributeGroupName">The name of the attribute group to filter by. If null or empty, all groups are returned.</param>
    /// <param name="pageIndex">The index of the page to retrieve (zero-based).</param>
    /// <param name="pageSize">The number of items per page.</param>
    /// <param name="storeId">The store ID for store-mapped data (default is 1). Store mapping is commented out.</param>
    /// <returns>A paginated list of <see cref="SpecificationAttributeGroup"/> entities.</returns>
    public virtual async Task<IPagedList<SpecificationAttributeGroup>> SearchAttributeGroupsAsync
    (bool showHidden,
        string attributeGroupName,
        int pageIndex,
        int pageSize,
        int storeId = 1)
    {
        var attributeGroupQuery = _specificationAttGroupRepository.Table;

        //attributeGroupQuery = await _storeMappingService.ApplyStoreMapping(attributeGroupQuery, storeId);
        //var test = attributeGroupQuery.Select(x => x.Name).ToList();

        attributeGroupQuery = from p in attributeGroupQuery
                              where string.IsNullOrEmpty(attributeGroupName) || p.Name == attributeGroupName
                              select p;

        // TODO: AsyncIQueryableExtensions (ToPagedListAsync) which is related to Data Layer is not implemented yet, after the implementation it should be referenced to this class
        return await attributeGroupQuery.OrderBy(x => x.Id).ToPagedListAsync(pageIndex, pageSize);
    }
    #endregion
}
