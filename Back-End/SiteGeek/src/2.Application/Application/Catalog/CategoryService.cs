using Application.Catalog.Interfaces;
using Application.Customers.Interfaces;
using Application.Localization.Interfaces;
using Application.Security;
using Application.Stores;
using Domain;
using Domain.Defaults;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Discounts;
using Domain.Entities.Logging;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Extensions.Data;

namespace Application.Catalog;
/// <summary>
/// Category service
/// </summary>
public partial class CategoryService : ICategoryService
{
    #region Fields

    private readonly IAclService _aclService;
    private readonly ICustomerService _customerService;
    private readonly ILocalizationService _localizationService;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<DiscountCategoryMapping> _discountCategoryMappingRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<ProductCategory> _productCategoryRepository;
    private readonly IRepository<SpecificationAttributeCategory> _attributeCategoryRepository;
    private readonly IRepository<SpecificationAttributeGroup> _specificationAttributeGroup;
    private readonly IRepository<SpecificationAttributeCategory> _specificationAttributeCategoryRepository;
    private readonly IStaticCacheManager _staticCacheManager;
    private readonly IStoreContext _storeContext;
    private readonly IStoreMappingService _storeMappingService;
    private readonly IWorkContext _workContext;
    private readonly IRepository<ActivityLogType> _activityLogTypeRepository;


    #endregion

    #region Ctor

    public CategoryService(
        IAclService aclService,
        ICustomerService customerService,
        ILocalizationService localizationService,
        IRepository<Category> categoryRepository,
        IRepository<DiscountCategoryMapping> discountCategoryMappingRepository,
        IRepository<Product> productRepository,
        IRepository<ProductCategory> productCategoryRepository,
        IStaticCacheManager staticCacheManager,
        IStoreContext storeContext,
        IStoreMappingService storeMappingService,
        IWorkContext workContext, IRepository<SpecificationAttributeCategory> specificationAttributeCategoryRepository, IRepository<SpecificationAttributeGroup> specificationAttributeGroup, IRepository<SpecificationAttributeCategory> attributeCategoryRepository, IRepository<ActivityLogType> activityLogTypeRepository)
    {
        _aclService = aclService;
        _customerService = customerService;
        _localizationService = localizationService;
        _categoryRepository = categoryRepository;
        _discountCategoryMappingRepository = discountCategoryMappingRepository;
        _productRepository = productRepository;
        _productCategoryRepository = productCategoryRepository;
        _staticCacheManager = staticCacheManager;
        _storeContext = storeContext;
        _storeMappingService = storeMappingService;
        _workContext = workContext;
        _specificationAttributeCategoryRepository = specificationAttributeCategoryRepository;
        _specificationAttributeGroup = specificationAttributeGroup;
        _attributeCategoryRepository = attributeCategoryRepository;
        _activityLogTypeRepository = activityLogTypeRepository;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Gets a product category mapping collection
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="storeId">Store identifier (used in multi-store environment). "showHidden" parameter should also be "true"</param>
    /// <param name="showHidden"> A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product category mapping collection
    /// </returns>
    protected virtual async Task<IList<ProductCategory>> GetProductCategoriesByProductIdAsync(int productId, int storeId,
        bool showHidden = false)
    {
        if (productId == 0)
            return new List<ProductCategory>();

        var customer = await _workContext.GetCurrentCustomerAsync();

        return await _productCategoryRepository.GetAllAsync(async query =>
        {
            if (!showHidden)
            {
                var categoriesQuery = _categoryRepository.Table.Where(c => c.Published);

                //apply store mapping constraints
                categoriesQuery = await _storeMappingService.ApplyStoreMapping(categoriesQuery, storeId);

                //apply ACL constraints
                categoriesQuery = await _aclService.ApplyAcl(categoriesQuery, customer);

                query = query.Where(pc => categoriesQuery.Any(c => !c.Deleted && c.Id == pc.CategoryId));
            }

            return query
                .Where(pc => pc.ProductId == productId)
                .OrderBy(pc => pc.DisplayOrder)
                .ThenBy(pc => pc.Id);

        }, cache => _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekCatalogDefaults.ProductCategoriesByProductCacheKey,
            productId, showHidden, customer, storeId));
    }

    /// <summary>
    /// Sort categories for tree representation
    /// </summary>
    /// <param name="source">Source</param>
    /// <param name="parentId">Parent category identifier</param>
    /// <param name="ignoreCategoriesWithoutExistingParent">A value indicating whether categories without parent category in provided category list (source) should be ignored</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the sorted categories
    /// </returns>
    protected virtual async Task<IList<Category>> SortCategoriesForTreeAsync(IList<Category> source, int parentId = 0,
        bool ignoreCategoriesWithoutExistingParent = false)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));

        var result = new List<Category>();

        foreach (var cat in source.Where(c => c.ParentCategoryId == parentId).ToList())
        {
            result.Add(cat);
            result.AddRange(await SortCategoriesForTreeAsync(source, cat.Id, true));
        }

        if (ignoreCategoriesWithoutExistingParent || result.Count == source.Count)
            return result;

        //find categories without parent in provided category source and insert them into result
        foreach (var cat in source)
            if (result.FirstOrDefault(x => x.Id == cat.Id) == null)
                result.Add(cat);

        return result;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Clean up category references for a  specified discount
    /// </summary>
    /// <param name="discount">Discount</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task ClearDiscountCategoryMappingAsync(Discount discount)
    {
        if (discount is null)
            throw new ArgumentNullException(nameof(discount));

        var mappings = _discountCategoryMappingRepository.Table.Where(dcm => dcm.DiscountId == discount.Id);

        await _discountCategoryMappingRepository.DeleteAsync(mappings.ToList());
    }

    /// <summary>
    /// Delete category
    /// </summary>
    /// <param name="category">Category</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteCategoryAsync(Category category)
    {
        await _categoryRepository.DeleteAsync(category);

        //reset a "Parent category" property of all child subcategories
        var subcategories = await GetAllCategoriesByParentCategoryIdAsync(category.Id, true);
        foreach (var subcategory in subcategories)
        {
            subcategory.ParentCategoryId = 0;
            await UpdateCategoryAsync(subcategory);
        }
    }

    /// <summary>
    /// Delete Categories
    /// </summary>
    /// <param name="categories">Categories</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteCategoriesAsync(IList<Category> categories)
    {
        if (categories == null)
            throw new ArgumentNullException(nameof(categories));

        foreach (var category in categories)
            await DeleteCategoryAsync(category);
    }

    /// <summary>
    /// Gets all categories
    /// </summary>
    /// <param name="storeId">Store identifier; 0 if you want to get all records</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the categories
    /// </returns>
    public virtual async Task<IList<Category>> GetAllCategoriesAsync(int storeId = 0, bool showHidden = false)
    {
        var key = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekCatalogDefaults.CategoriesAllCacheKey,
            storeId,
            await _customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync()),
            showHidden);

        var categories = await _staticCacheManager
            .GetAsync(key, async () => (await GetAllCategoriesAsync(string.Empty, storeId, showHidden: showHidden)).ToList());

        return categories;
    }

    /// <summary>
    /// Gets all categories
    /// </summary>
    /// <param name="categoryName">Category name</param>
    /// <param name="storeId">Store identifier; 0 if you want to get all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <param name="overridePublished">
    /// null - process "Published" property according to "showHidden" parameter
    /// true - load only "Published" products
    /// false - load only "Unpublished" products
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the categories
    /// </returns>
    public virtual async Task<IPagedList<Category>> GetAllCategoriesAsync(string categoryName, int storeId = 0,
        int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false, bool? overridePublished = null)
    {
        var unsortedCategories = await _categoryRepository.GetAllAsync(async query =>
        {
            if (!showHidden)
                query = query.Where(c => c.Published);
            else if (overridePublished.HasValue)
                query = query.Where(c => c.Published == overridePublished.Value);

            //apply store mapping constraints
            query = await _storeMappingService.ApplyStoreMapping(query, storeId);

            //apply ACL constraints
            if (!showHidden)
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                query = await _aclService.ApplyAcl(query, customer);
            }

            if (!string.IsNullOrWhiteSpace(categoryName))
                query = query.Where(c => c.Name.Contains(categoryName));

            query = query.Where(c => !c.Deleted);

            return query.OrderBy(c => c.ParentCategoryId).ThenBy(c => c.DisplayOrder).ThenBy(c => c.Id);
        });

        //sort categories
        var sortedCategories = await SortCategoriesForTreeAsync(unsortedCategories);

        //paging
        return new PagedList<Category>(sortedCategories, pageIndex, pageSize);
    }

    /// <summary>
    /// Gets all categories filtered by parent category identifier
    /// </summary>
    /// <param name="parentCategoryId">Parent category identifier</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the categories
    /// </returns>
    public virtual async Task<IList<Category>> GetAllCategoriesByParentCategoryIdAsync(int parentCategoryId,
        bool showHidden = false)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var customer = await _workContext.GetCurrentCustomerAsync();
        var categories = await _categoryRepository.GetAllAsync(async query =>
        {
            if (!showHidden)
            {
                query = query.Where(c => c.Published);

                //apply store mapping constraints
                query = await _storeMappingService.ApplyStoreMapping(query, store.Id);

                //apply ACL constraints
                query = await _aclService.ApplyAcl(query, customer);
            }

            query = query.Where(c => !c.Deleted && c.ParentCategoryId == parentCategoryId);

            return query.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id);
        }, cache => cache.PrepareKeyForDefaultCache(SiteGeekCatalogDefaults.CategoriesByParentCategoryCacheKey,
            parentCategoryId, showHidden, customer, store));

        return categories;
    }

    /// <summary>
    /// Gets all categories displayed on the home page
    /// </summary>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the categories
    /// </returns>
    public virtual async Task<IList<Category>> GetAllCategoriesDisplayedOnHomepageAsync(bool showHidden = false)
    {
        var categories = await _categoryRepository.GetAllAsync(query =>
        {
            return from c in query
                   orderby c.DisplayOrder, c.Id
                   where c.Published &&
                         !c.Deleted &&
                         c.ShowOnHomepage
                   select c;
        }, cache => cache.PrepareKeyForDefaultCache(SiteGeekCatalogDefaults.CategoriesHomepageCacheKey));

        if (showHidden)
            return categories;

        var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekCatalogDefaults.CategoriesHomepageWithoutHiddenCacheKey,
            await _storeContext.GetCurrentStoreAsync(), await _customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync()));

        var result = await _staticCacheManager.GetAsync(cacheKey, async () =>
        {
            return await categories
                .WhereAwait(async c => await _aclService.AuthorizeAsync(c) && await _storeMappingService.AuthorizeAsync(c))
                .ToListAsync();
        });

        return result;
    }

    /// <summary>
    /// Get category identifiers to which a discount is applied
    /// </summary>
    /// <param name="discount">Discount</param>
    /// <param name="customer">Customer</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the category identifiers
    /// </returns>
    public virtual async Task<IList<int>> GetAppliedCategoryIdsAsync(Discount discount, Customer customer)
    {
        if (discount == null)
            throw new ArgumentNullException(nameof(discount));

        var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekDiscountDefaults.CategoryIdsByDiscountCacheKey,
            discount,
            await _customerService.GetCustomerRoleIdsAsync(customer),
            await _storeContext.GetCurrentStoreAsync());

        var result = await _staticCacheManager.GetAsync(cacheKey, async () =>
        {
            var ids = await _discountCategoryMappingRepository.Table
                .Where(dmm => dmm.DiscountId == discount.Id).Select(dmm => dmm.EntityId)
                .Distinct()
                .ToListAsync();

            if (!discount.AppliedToSubCategories)
                return ids;

            ids.AddRange(await ids.SelectManyAwait(async categoryId =>
                    await GetChildCategoryIdsAsync(categoryId, (await _storeContext.GetCurrentStoreAsync()).Id))
                .ToListAsync());

            return ids.Distinct().ToList();
        });

        return result;
    }

    /// <summary>
    /// Gets child category identifiers
    /// </summary>
    /// <param name="parentCategoryId">Parent category identifier</param>
    /// <param name="storeId">Store identifier; 0 if you want to get all records</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the category identifiers
    /// </returns>
    public virtual async Task<IList<int>> GetChildCategoryIdsAsync(int parentCategoryId, int storeId = 0, bool showHidden = false)
    {
        var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekCatalogDefaults.CategoriesChildIdsCacheKey,
            parentCategoryId,
            await _customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync()),
            storeId,
            showHidden);

        return await _staticCacheManager.GetAsync(cacheKey, async () =>
        {
            //little hack for performance optimization
            //there's no need to invoke "GetAllCategoriesByParentCategoryId" multiple times (extra SQL commands) to load childs
            //so we load all categories at once (we know they are cached) and process them server-side
            var categoriesIds = new List<int>();
            var categories = (await GetAllCategoriesAsync(storeId: storeId, showHidden: showHidden))
                .Where(c => c.ParentCategoryId == parentCategoryId)
                .Select(c => c.Id)
                .ToList();
            categoriesIds.AddRange(categories);
            categoriesIds.AddRange(await categories.SelectManyAwait(async cId => await GetChildCategoryIdsAsync(cId, storeId, showHidden)).ToListAsync());

            return categoriesIds;
        });
    }

    /// <summary>
    /// Gets a category
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the category
    /// </returns>
    public virtual async Task<Category> GetCategoryByIdAsync(int categoryId)
    {
        return await _categoryRepository.GetByIdAsync(categoryId, cache => default);
    }

    /// <summary>
    /// Get categories for which a discount is applied
    /// </summary>
    /// <param name="discountId">Discount identifier; pass null to load all records</param>
    /// <param name="showHidden">A value indicating whether to load deleted categories</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of categories
    /// </returns>
    public virtual async Task<IPagedList<Category>> GetCategoriesByAppliedDiscountAsync(int? discountId = null,
        bool showHidden = false, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var categories = _categoryRepository.Table;

        if (discountId.HasValue)
            categories = from category in categories
                         join dcm in _discountCategoryMappingRepository.Table on category.Id equals dcm.EntityId
                         where dcm.DiscountId == discountId.Value
                         select category;

        if (!showHidden)
            categories = categories.Where(category => !category.Deleted);

        categories = categories.OrderBy(category => category.DisplayOrder).ThenBy(category => category.Id);

        return await categories.ToPagedListAsync(pageIndex, pageSize);
    }



    /// <summary>
    /// Inserts category
    /// </summary>
    /// <param name="category">Category</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertCategoryAsync(Category category)
    {
        await _categoryRepository.InsertAsync(category);
    }

    /// <summary>
    /// Get a value indicating whether discount is applied to category
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <param name="discountId">Discount identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<DiscountCategoryMapping> GetDiscountAppliedToCategoryAsync(int categoryId, int discountId)
    {
        return await _discountCategoryMappingRepository.Table
            .FirstOrDefaultAsync(dcm => dcm.EntityId == categoryId && dcm.DiscountId == discountId);
    }

    /// <summary>
    /// Inserts a discount-category mapping record
    /// </summary>
    /// <param name="discountCategoryMapping">Discount-category mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertDiscountCategoryMappingAsync(DiscountCategoryMapping discountCategoryMapping)
    {
        await _discountCategoryMappingRepository.InsertAsync(discountCategoryMapping);
    }

    /// <summary>
    /// Deletes a discount-category mapping record
    /// </summary>
    /// <param name="discountCategoryMapping">Discount-category mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteDiscountCategoryMappingAsync(DiscountCategoryMapping discountCategoryMapping)
    {
        await _discountCategoryMappingRepository.DeleteAsync(discountCategoryMapping);
    }

    /// <summary>
    /// Updates the category
    /// </summary>
    /// <param name="category">Category</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateCategoryAsync(Category category)
    {
        if (category == null)
            throw new ArgumentNullException(nameof(category));

        //validate category hierarchy
        var parentCategory = await GetCategoryByIdAsync(category.ParentCategoryId);
        while (parentCategory != null)
        {
            if (category.Id == parentCategory.Id)
            {
                category.ParentCategoryId = 0;
                break;
            }

            parentCategory = await GetCategoryByIdAsync(parentCategory.ParentCategoryId);
        }

        var activityLogTypeRecord = from activityLogType in _activityLogTypeRepository.Table
                                    where activityLogType.SystemKeyword.Contains("EditCategory")
                                    select activityLogType;

        if (!activityLogTypeRecord.Any())
            activityLogTypeRecord = from activityLogType in _activityLogTypeRepository.Table
                                    where activityLogType.SystemKeyword.Contains("PleaseDefineSystemKeywordForYourLogType")
                                    select activityLogType;

        var activityLogTypeId = activityLogTypeRecord.Select(al => al.Id).FirstOrDefault();
        var customer = await _workContext.GetCurrentCustomerAsync();
        await _categoryRepository.UpdateAsync(category, true);
    }

    /// <summary>
    /// Deletes a product category mapping
    /// </summary>
    /// <param name="productCategory">Product category</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteProductCategoryAsync(ProductCategory productCategory)
    {
        await _productCategoryRepository.DeleteAsync(productCategory);
    }

    public virtual async Task DeleteAttributeCategoryAsync(SpecificationAttributeCategory attributeCategory)
    {
        await _attributeCategoryRepository.DeleteAsync(attributeCategory);
    }

    /// <summary>
    /// Gets product category mapping collection
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product a category mapping collection
    /// </returns>
    public virtual async Task<IPagedList<ProductCategory>> GetProductCategoriesByCategoryIdAsync(int categoryId,
        int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        if (categoryId == 0)
            return new PagedList<ProductCategory>(new List<ProductCategory>(), pageIndex, pageSize);

        var query = from pc in _productCategoryRepository.Table
                    join p in _productRepository.Table on pc.ProductId equals p.Id
                    where pc.CategoryId == categoryId && !p.Deleted
                    && p.VisibleIndividually
                    orderby pc.DisplayOrder, pc.Id
                    select pc;

        if (!showHidden)
        {
            var categoriesQuery = _categoryRepository.Table.Where(c => c.Published);

            //apply store mapping constraints
            var store = await _storeContext.GetCurrentStoreAsync();
            categoriesQuery = await _storeMappingService.ApplyStoreMapping(categoriesQuery, store.Id);

            //apply ACL constraints
            var customer = await _workContext.GetCurrentCustomerAsync();
            categoriesQuery = await _aclService.ApplyAcl(categoriesQuery, customer);

            query = query.Where(pc => categoriesQuery.Any(c => c.Id == pc.CategoryId));
        }

        return await query.ToPagedListAsync(pageIndex, pageSize);
    }











    /// <summary>
    /// 
    /// </summary>
    /// <param name="categoryId"></param>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <param name="showHidden"></param>
    /// <returns></returns>
    public virtual async Task<IPagedList<SpecificationAttributeCategory>> GetAttributeCategoriesByCategoryIdAsync(int categoryId,
int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false)
    {
        if (categoryId == 0)
            return new PagedList<SpecificationAttributeCategory>(new List<SpecificationAttributeCategory>(), pageIndex, pageSize);
        var query = from pc in _specificationAttributeCategoryRepository.Table
                        //join c in _specificationAttributeCategoryRepository.Table on pc.Id equals c.SpecificationAttributeGroupId
                    where pc.CategoryId == categoryId && !pc.Deleted
                    //orderby pc.DisplayOrder, pc.Id
                    select pc;
        return await query.ToPagedListAsync(pageIndex, pageSize);
    }

    /// <summary>
    /// Gets a product category mapping collection
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="showHidden"> A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product category mapping collection
    /// </returns>
    public virtual async Task<IList<ProductCategory>> GetProductCategoriesByProductIdAsync(int productId, bool showHidden = false)
    {
        return await GetProductCategoriesByProductIdAsync(productId, (await _storeContext.GetCurrentStoreAsync()).Id, showHidden);
    }

    /// <summary>
    /// Gets a product category mapping 
    /// </summary>
    /// <param name="productCategoryId">Product category mapping identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the product category mapping
    /// </returns>
    public virtual async Task<ProductCategory> GetProductCategoryByIdAsync(int productCategoryId)
    {
        return await _productCategoryRepository.GetByIdAsync(productCategoryId, cache => default);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="productCategoryId"></param>
    /// <returns></returns>
    public virtual async Task<SpecificationAttributeCategory> GetAttriuteCategoryByIdAsync(int attributeCategoryId)
    {
        return await _attributeCategoryRepository.GetByIdAsync(attributeCategoryId, cache => default);
    }

    /// <summary>
    /// Inserts a product category mapping
    /// </summary>
    /// <param name="productCategory">>Product category mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertProductCategoryAsync(ProductCategory productCategory)
    {
        await _productCategoryRepository.InsertAsync(productCategory);
    }

    ///
    public virtual async Task InsertAttributeCategoryAsync(SpecificationAttributeCategory attributeCategory)
    {
        await _attributeCategoryRepository.InsertAsync(attributeCategory);
    }

    /// <summary>
    /// Updates the product category mapping 
    /// </summary>
    /// <param name="productCategory">>Product category mapping</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateProductCategoryAsync(ProductCategory productCategory)
    {
        await _productCategoryRepository.UpdateAsync(productCategory);
    }

    /// <summary>
    /// Returns a list of names of not existing categories
    /// </summary>
    /// <param name="categoryIdsNames">The names and/or IDs of the categories to check</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of names and/or IDs not existing categories
    /// </returns>
    public virtual async Task<string[]> GetNotExistingCategoriesAsync(string[] categoryIdsNames)
    {
        if (categoryIdsNames == null)
            throw new ArgumentNullException(nameof(categoryIdsNames));

        var query = _categoryRepository.Table;
        var queryFilter = categoryIdsNames.Distinct().ToArray();
        //filtering by name
        var filter = await query.Select(c => c.Name)
            .Where(c => queryFilter.Contains(c))
            .ToListAsync();

        queryFilter = queryFilter.Except(filter).ToArray();

        //if some names not found
        if (!queryFilter.Any())
            return queryFilter.ToArray();

        //filtering by IDs
        filter = await query.Select(c => c.Id.ToString())
            .Where(c => queryFilter.Contains(c))
            .ToListAsync();

        return queryFilter.Except(filter).ToArray();
    }

    /// <summary>
    /// Get category IDs for products
    /// </summary>
    /// <param name="productIds">Products IDs</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the category IDs for products
    /// </returns>
    public virtual async Task<IDictionary<int, int[]>> GetProductCategoryIdsAsync(int[] productIds)
    {
        var query = _productCategoryRepository.Table;

        return (await query.Where(p => productIds.Contains(p.ProductId))
            .Select(p => new { p.ProductId, p.CategoryId })
            .ToListAsync())
            .GroupBy(a => a.ProductId)
            .ToDictionary(items => items.Key, items => items.Select(a => a.CategoryId).ToArray());
    }


    public virtual async Task<IList<ProductCategory>> GetProductCategoryByProductIdsAsync(int[] productIds)
    {
        var query = _productCategoryRepository.Table;

        return await query.Where(p => productIds.Contains(p.ProductId)).ToListAsync();
    }

    /// <summary>
    /// Gets categories by identifier
    /// </summary>
    /// <param name="categoryIds">Category identifiers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the categories
    /// </returns>
    public virtual async Task<IList<Category>> GetCategoriesByIdsAsync(int[] categoryIds)
    {
        return await _categoryRepository.GetByIdsAsync(categoryIds, includeDeleted: false);
    }

    /// <summary>
    /// Returns a ProductCategory that has the specified values
    /// </summary>
    /// <param name="source">Source</param>
    /// <param name="productId">Product identifier</param>
    /// <param name="categoryId">Category identifier</param>
    /// <returns>A ProductCategory that has the specified values; otherwise null</returns>
    public virtual ProductCategory FindProductCategory(IList<ProductCategory> source, int productId, int categoryId)
    {
        foreach (var productCategory in source)
            if (productCategory.ProductId == productId && productCategory.CategoryId == categoryId)
                return productCategory;

        return null;
    }

    /// <summary>
    /// Get formatted category breadcrumb 
    /// Note: ACL and store mapping is ignored
    /// </summary>
    /// <param name="category">Category</param>
    /// <param name="allCategories">All categories</param>
    /// <param name="separator">Separator</param>
    /// <param name="languageId">Language identifier for localization</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the formatted breadcrumb
    /// </returns>
    public virtual async Task<string> GetFormattedBreadCrumbAsync(Category category, IList<Category> allCategories = null,
        string separator = ">>", int languageId = 0)
    {
        var result = string.Empty;

        var breadcrumb = await GetCategoryBreadCrumbAsync(category, allCategories, true);
        for (var i = 0; i <= breadcrumb.Count - 1; i++)
        {
            var categoryName = await _localizationService.GetLocalizedAsync(breadcrumb[i], x => x.Name, languageId);
            result = string.IsNullOrEmpty(result) ? categoryName : $"{result} {separator} {categoryName}";
        }

        return result;
    }

    /// <summary>
    /// Get category breadcrumb 
    /// </summary>
    /// <param name="category">Category</param>
    /// <param name="allCategories">All categories</param>
    /// <param name="showHidden">A value indicating whether to load hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the category breadcrumb 
    /// </returns>
    public virtual async Task<IList<Category>> GetCategoryBreadCrumbAsync(Category category, IList<Category> allCategories = null, bool showHidden = false)
    {
        if (category == null)
            throw new ArgumentNullException(nameof(category));

        var breadcrumbCacheKey = _staticCacheManager.PrepareKeyForDefaultCache(SiteGeekCatalogDefaults.CategoryBreadcrumbCacheKey,
            category,
            await _customerService.GetCustomerRoleIdsAsync(await _workContext.GetCurrentCustomerAsync()),
            await _storeContext.GetCurrentStoreAsync(),
            await _workContext.GetWorkingLanguageAsync());

        return await _staticCacheManager.GetAsync(breadcrumbCacheKey, async () =>
        {
            var result = new List<Category>();

            //used to prevent circular references
            var alreadyProcessedCategoryIds = new List<int>();

            while (category != null && //not null
                   !category.Deleted && //not deleted
                   (showHidden || category.Published) && //published
                   (showHidden || await _aclService.AuthorizeAsync(category)) && //ACL
                   (showHidden || await _storeMappingService.AuthorizeAsync(category)) && //Store mapping
                   !alreadyProcessedCategoryIds.Contains(category.Id)) //prevent circular references
            {
                result.Add(category);

                alreadyProcessedCategoryIds.Add(category.Id);

                category = allCategories != null
                    ? allCategories.FirstOrDefault(c => c.Id == category.ParentCategoryId)
                    : await GetCategoryByIdAsync(category.ParentCategoryId);
            }

            result.Reverse();

            return result;
        });
    }

    public virtual async Task<SpecificationAttributeCategory> FindAttributeCategory(IList<SpecificationAttributeCategory> source, int groupId, int categoryId)
    {
        foreach (var attributeCategory in source)
            if (attributeCategory.SpecificationAttributeGroupId == groupId && attributeCategory.CategoryId == categoryId)
                return attributeCategory;

        return null;
    }

    public async Task<IPagedList<Category>> SearchCategorysAsync(int pageIndex = 0
        , int pageSize = int.MaxValue, string name = "", bool? published = null)
    {
        var query = _categoryRepository.Table;

        if (!string.IsNullOrEmpty(name))
        {
            query = from c in query
                    where c.Name.Contains(name)
                    select c;
        }

        query = from c in query
                where published == null || c.Published.Equals(published)
                select c;

        return await query.AsQueryable().ToPagedListAsync(pageIndex, pageSize);
    }

    public async Task<bool> HasParentCategory(int categoryId)
    {
        var query = (from c in _categoryRepository.Table
                     where c.Id == categoryId
                     select c.ParentCategoryId).FirstOrDefault();

        if (query == 0 || query == null)
            return false;

        return true;

    }

    public virtual async Task<IList<Category>> GetCategoriesByProductId(int productId, bool showHidden = false)
    {
        var query = from pc in _productCategoryRepository.Table
                    join c in _categoryRepository.Table on pc.CategoryId equals c.Id
                    where pc.ProductId == productId && !c.Deleted
                    orderby c.DisplayOrder, c.Id
                    select c;
        return await query.ToListAsync();
    }

    #endregion
}
