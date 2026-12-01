using Application.Catalog.Interfaces;
using Application.Festivals.Results;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Security;
using Application.Stores;
using Domain;
using Domain.Defaults;
using Domain.Entities.Catalog;
using Domain.Entities.Festival;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using SharedKernel.Extensions.Data;
using System.Linq.Expressions;

namespace Application.Festivals;

public class FestivalService : IFestivalService
{

    #region Fields

    private readonly IRepository<Festival> _festivalRepository;
    private readonly IRepository<FestivalProduct> _productFestivalRepository;
    private readonly IRepository<FestivalItem> _festivalItemRepository;
    private readonly IProductService _productService;
    private readonly IStaticCacheManager _staticCacheManager;
    private readonly INotificationService _notificationService;
    private readonly ILocalizationService _localizationService;
    protected readonly IRepository<Product> _productRepository;
    private readonly IAclService _aclService;
    private readonly IStoreMappingService _storeMappingService;
    private readonly IProductAttributeService _productAttributeService;
    private readonly IRepository<ShoppingCartItem> _shoppingCartRepository;
    private readonly IWorkContext _workContext;

    #endregion

    #region Ctor

    public FestivalService(IRepository<Festival> festivalRepository,
        IRepository<FestivalItem> festivalItemRepository,
        IStaticCacheManager staticCacheManager,
        INotificationService notificationService,
        ILocalizationService localizationService,
        IRepository<FestivalProduct> productFestivalRepository,
        IRepository<Product> productRepository,
        IProductService productService,
        IAclService aclService,
        IStoreMappingService storeMappingService,
        IProductAttributeService productAttributeService,
        IRepository<ShoppingCartItem> shoppingCartRepository,
        IWorkContext workContext)
    {
        _festivalRepository = festivalRepository;
        _festivalItemRepository = festivalItemRepository;
        _staticCacheManager = staticCacheManager;
        _notificationService = notificationService;
        _localizationService = localizationService;
        _productFestivalRepository = productFestivalRepository;
        _productRepository = productRepository;
        _productService = productService;
        _aclService = aclService;
        _storeMappingService = storeMappingService;
        _productAttributeService = productAttributeService;
        _shoppingCartRepository = shoppingCartRepository;
        _workContext = workContext;
    }

    #endregion

    #region Festivals

    public async Task<Tuple<bool, string>> DeleteFestivalAsync(Festival festival)
    {
        if (festival == null)
            throw new ArgumentNullException(nameof(Festival));


        var festivalItems = await GetFestivalItemsByFestivalIdAsync(festival.Id);

        //await DeleteFestivalsProductAsync(productsFestival);

        //await _festivalRepository.DeleteAsync(festival);

        if (festival == null)
            throw new ArgumentNullException(nameof(Festival));
        festival.Deleted = true;
        await _festivalRepository.UpdateAsync(festival);

        await ClearCacheAsync();
        return new Tuple<bool, string>(true, "Admin.Configuration.Festivals.Deleted");
    }


    public async Task<Festival> GetFestivalByIdAsync(int festivalId)
    {
        return await _festivalRepository.GetByIdAsync(festivalId, cache => default);
    }

    public async Task<Festival> GetFestivalByIdDisplayedOnHomepageAsyncAsync(int festivalId)
    {
        var festival = await _festivalRepository.GetByIdAsync(festivalId, cache => default);
        if (await _aclService.AuthorizeAsync(festival))
        {
            return festival;
        }

        return null;
    }

    public virtual async Task InsertAsync(Festival festival)
    {
        if (festival == null)
            throw new ArgumentNullException(nameof(festival));

        await _festivalRepository.InsertAsync(festival);
        await ClearCacheAsync();
    }

    public virtual async Task UpdateAsync(Festival festival)
    {
        if (festival == null)
            throw new ArgumentNullException(nameof(festival));

        await _festivalRepository.UpdateAsync(festival);
        await ClearCacheAsync();
    }

    public virtual async Task ClearCacheAsync()
    {
        await _staticCacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Festival>.Prefix);
    }

    public async Task<IList<Festival>> GetFestivalByIdsAsync(int[] festivalIds)
    {
        return await _festivalRepository.GetByIdsAsync(festivalIds, cache => default, false);
    }

    public Task<IList<Festival>> GetFestivalsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<IList<Festival>> GetAllFestivalsAsync()
    {
        var festivalProducts = await _festivalRepository.GetAllAsync(query =>
        {
            return from ea in query
                   orderby ea.Id
                   where !ea.Deleted && !ea.Name.Contains("Festival_For")
                   select ea;
        }, cache => default);

        return festivalProducts;
    }

    public async Task<IList<Festival>> GetActiveFestivalAsync(bool? showInHomePage = false)
    {
        var query = from f in _festivalRepository.Table
                    where (!showInHomePage.Value || f.ShowInHomePage.Value)
                    && f.Published && !f.Deleted
                    && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                    select f;

        return await query.ToListAsync();
    }

    public async Task<IList<Festival>> GetActiveFestivalDisplayedOnHomepageAsync(bool? showInHomePage = false)
    {
        var query = from f in _festivalRepository.Table
                    where (!showInHomePage.Value || f.ShowInHomePage.Value)
                    && f.Published && !f.Deleted
                    && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                    select f;

        return await query
            .WhereAwait(async c => await _aclService.AuthorizeAsync(c))
            .ToListAsync();
    }

    #endregion

    #region Festival Items

    public async Task<IList<ProductFestivalResult>> GetFestivalsByProductIdAsync(int productId)
    {
        var query = from fi in _festivalItemRepository.Table
                    join f in _festivalRepository.Table on fi.FestivalId equals f.Id
                    orderby fi.Id
                    where fi.ItemId == productId && fi.ItemName == "Product" && !f.Deleted
                    select new ProductFestivalResult { Festival = f, Price = fi.Price };

        return await query.ToListAsync();
    }

    public async Task<bool> IsFestivalProducts(int[] productIds)
    {
        var products = await _productService.GetProductsByIdsAsync(productIds);

        productIds = products.Select
            (x => x.ParentGroupedProductId == 0 ? x.Id : x.ParentGroupedProductId)
            .ToArray();

        #region pattern
        //var festivalProducts = await GetFestivalProductByProductIds(productIds);

        //foreach (var item in productIds)
        //{
        //    if (festivalProducts.Where(x => x.ProductId == item).Count() < 1)
        //        return false;
        //}
        #endregion

        var query = from fi in _festivalItemRepository.Table
                    join f in _festivalRepository.Table
                    on fi.FestivalId equals f.Id
                    where productIds.Contains(fi.ItemId)
                    && fi.ItemName == "Product"
                    && f.Published
                    && f.IsFreeShipping
                    && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                    select fi;

        foreach (var productId in productIds)
        {
            if (query.Where(x => x.ItemId == productId).Count() < 1)
                return false;
        }

        return true;
    }

    public async Task<bool> IsFestivalCombinations(int[] combinationIds)
    {
        var combinations = await _productAttributeService.GetProductAttributeCombinationsByIdsAsync(combinationIds);

        var query = from fi in _festivalItemRepository.Table
                    join f in _festivalRepository.Table
                    on fi.FestivalId equals f.Id
                    where combinationIds.Contains(fi.ItemId)
                    && fi.ItemName == "Combination"
                    && f.Published
                    && f.IsFreeShipping
                    && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                    select fi;

        var ids = combinations.Select(c => c.Id).ToArray();

        foreach (var combinationId in ids)
        {
            if (query.Where(x => x.ItemId == combinationId).Count() < 1)
                return false;
        }

        return true;
    }

    public async Task<bool> IsItemValid(int itemId, int festivalId, string itemName)
    {
        var festivalItems = _festivalItemRepository.Table;
        var festivals = _festivalRepository.Table;

        var selectedFestival = festivals.FirstOrDefault(f => f.Id == festivalId);

        return !await festivalItems.AnyAsync(fi => fi.FestivalId == selectedFestival.Id && fi.ItemId == itemId && fi.ItemName == itemName);
    }

    public async Task<bool> IsFreeShippingFestivalItems(IList<(string itemName, int itemId)> productCombinationIds)
    {
        //Get product ids
        var productIds = await productCombinationIds.Where(pci => pci.itemName == "Product").Select(_ => _.itemId).ToListAsync();

        //Get combination ids
        var combinationIds = await productCombinationIds.Where(pci => pci.itemName == "Combination").Select(_ => _.itemId).ToListAsync();

        //Get product festival items
        var productQuery = from fi in _festivalItemRepository.Table
                           join f in _festivalRepository.Table
                           on fi.FestivalId equals f.Id
                           where productIds.Contains(fi.ItemId)
                           && fi.ItemName == "Product"
                           && f.Published
                           && f.IsFreeShipping
                           && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                           select fi;

        //Get combination festival items
        var combinationQuery = from fi in _festivalItemRepository.Table
                               join f in _festivalRepository.Table
                               on fi.FestivalId equals f.Id
                               where combinationIds.Contains(fi.ItemId)
                               && fi.ItemName == "Combination"
                               && f.Published
                               && f.IsFreeShipping
                               && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                               select fi;

        //Check if any of the products or combinations are not in festival
        var productIsNotInFestival = ItemIsNotInFestival(productIds.ToArray(), productQuery);

        var combinationIsNotInFestival = ItemIsNotInFestival(combinationIds.ToArray(), combinationQuery);

        //If one of the is not in festival -> shipping is not free
        if (combinationIsNotInFestival || productIsNotInFestival)
            return false;

        return true;
    }

    protected bool ItemIsNotInFestival(int[] itemIds, IQueryable<FestivalItem> festivalItemsQuery)
    {
        if (itemIds.Count() < 1)
            return false;

        foreach (var itemId in itemIds)
        {
            if (festivalItemsQuery.Where(x => x.ItemId == itemId).Count() < 1)
                return true;
        }

        return false;
    }

    public async Task<IList<FestivalItem>> GetFestivalItemsByFestivalIdAsync(int festivalId)
    {
        var query = from ft in _festivalItemRepository.Table
                    join f in _festivalRepository.Table on ft.FestivalId equals f.Id
                    where ft.FestivalId == festivalId
                    orderby ft.Id
                    select ft;

        return await query.ToListAsync();
    }

    public async Task<IList<FestivalItem>> GetFestivalItemsByItemIds(int[] itemIds, int festivalId)
    {
        var query = from fi in _festivalItemRepository.Table
                    where fi.FestivalId == festivalId && itemIds.Contains(fi.ItemId)
                    orderby fi.Id descending
                    select fi;

        return await query.ToListAsync();
    }

    /// <summary>
    /// Gets a festival item by item id and item name
    /// </summary>
    /// <param name="itemId"></param>
    /// <param name="itemName"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public async Task<FestivalItem> GetFestivalItemByItemIdAndItemName(int itemId, string itemName)
    {
        var query = from fi in _festivalItemRepository.Table
                    where fi.ItemId == itemId && fi.ItemName == itemName
                    select fi;

        return await query.FirstOrDefaultAsync();
    }

    public async Task<FestivalItem> GetFestivalItemByProductId(int productId)
    {
        var query = from fi in _festivalItemRepository.Table
                    where fi.ItemId == productId
                    orderby fi.Id descending
                    select fi;
        return (await query.ToListAsync()).FirstOrDefault();
    }

    public async Task<FestivalItem> GetFestivalItemByIdAsync(int id)
    {
        return await _festivalItemRepository.GetByIdAsync(id, cache => default);
    }

    public async Task<IList<FestivalItem>> GetFestivalItemsByIdsAsync(int[] ids)
    {
        var query = from fi in _festivalItemRepository.Table
                    where ids.Contains(fi.Id)
                    orderby fi.Id descending
                    select fi;

        return await query.ToListAsync();
    }

    public async Task InsertFestivalItemAsync(FestivalItem festivalItem)
    {
        await _festivalItemRepository.InsertAsync(festivalItem);
    }

    public async Task InsertBulkFestivalItemsAsync(IList<FestivalItem> festivalItems)
    {
        await _festivalItemRepository.InsertAsync(festivalItems);
    }

    public async Task UpdateFestivalItemAsync(FestivalItem festivalItem)
    {
        await _festivalItemRepository.UpdateAsync(festivalItem);
    }

    public async Task DeleteFestivalItemAsync(FestivalItem festivalItem)
    {
        await _festivalItemRepository.DeleteAsync(festivalItem);
    }

    public async Task DeleteBulkFestivalItemsAsync(Expression<Func<FestivalItem, bool>> predicate)
    {
        await _festivalItemRepository.DeleteAsync(predicate);
    }

    public async Task DeleteFestivalItemsAsync(IList<FestivalItem> festivalItems)
    {
        await _festivalItemRepository.DeleteAsync(festivalItems);
    }

    public async Task<Festival> GetActiveFestivalByItemIdAndItemName(string itemName, int itemId)
    {
        var query = from f in _festivalRepository.Table
                    join fi in _festivalItemRepository.Table
                    on f.Id equals fi.FestivalId
                    where fi.ItemId == itemId && fi.ItemName == itemName
                    && f.Published && !f.Deleted
                    && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                    select f;

        return await query.FirstOrDefaultAsync();
    }

    public async Task<FestivalItem> GetActiveFestivalItemByItemNameAndItemIds(string itemName, int[] itemIds)
    {
        var query = from f in _festivalRepository.Table
                    join fi in _festivalItemRepository.Table
                    on f.Id equals fi.FestivalId
                    where fi.ItemName == itemName && itemIds.Contains(fi.ItemId)
                    && f.Published && !f.Deleted
                    && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                    select fi;

        return await query.FirstOrDefaultAsync();
    }

    public async Task<FestivalItem> GetActiveFestivalItemByItemNameAndItemId(string itemName, int itemId)
    {
        var query = from f in _festivalRepository.Table
                    join fi in _festivalItemRepository.Table
                    on f.Id equals fi.FestivalId
                    where fi.ItemName == itemName && fi.ItemId == itemId
                    && f.Published && !f.Deleted
                    && f.StartDate <= DateTime.UtcNow && f.EndDate >= DateTime.UtcNow
                    select new { fi, f };

        return await query.Select(q => q.fi).FirstOrDefaultAsync();
    }

    public async Task<bool> FestivalItemInCartQuantityValidate(int festivalId, int festivalItemId)
    {
        var customerId = (await _workContext.GetCurrentCustomerAsync()).Id;
        var cart = from sci in _shoppingCartRepository.Table
                   where sci.CustomerId == customerId && sci.ShoppingCartTypeId == (int)ShoppingCartType.ShoppingCart
                   select sci;
        var product = await _productService.GetProductByFestivalId(festivalId);
        if (cart.Any(sci => sci.ProductId == product.Id))
        {
            if (cart.Any(sci => sci.ProductId == festivalItemId))
            {
                return cart.Where(ci => ci.ProductId == festivalItemId).FirstOrDefault().Quantity <= 1;
            }
            return true;
        }
        return false;
    }

    public async Task<string> FestivalItemsExistsInOtherFestival(int itemId, int festivalId)
    {
        var query = from f in _festivalRepository.Table
                    join fi in _festivalItemRepository.Table
                    on f.Id equals fi.FestivalId
                    where fi.ItemId == itemId && f.Id != festivalId
                    select fi;

        var queryResult = await query.ToListAsync();

        if (queryResult.Any())
        {
            var festival = await _festivalRepository.GetByIdAsync(queryResult.FirstOrDefault().FestivalId);

            return festival.Name;
        }

        return string.Empty;
    }

    #endregion
}

