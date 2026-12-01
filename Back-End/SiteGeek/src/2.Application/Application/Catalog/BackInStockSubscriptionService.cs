using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Messages.Interfaces;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Interfaces.Persistence;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Defaults;

namespace Application.Catalog;
public partial class BackInStockSubscriptionService : IBackInStockSubscriptionService
{
    #region Fields

    private readonly IGenericAttributeService _genericAttributeService;
    private readonly IRepository<BackInStockSubscription> _backInStockSubscriptionRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IWorkflowMessageService _workflowMessageService;
    private readonly IWorkflowSMSService _workflowSMSService;

    #endregion

    #region Ctor

    public BackInStockSubscriptionService(IGenericAttributeService genericAttributeService,
        IRepository<BackInStockSubscription> backInStockSubscriptionRepository,
        IRepository<Customer> customerRepository,
        IRepository<Product> productRepository,
        IWorkflowMessageService workflowMessageService, IWorkflowSMSService workflowSMSService)
    {
        _genericAttributeService = genericAttributeService;
        _backInStockSubscriptionRepository = backInStockSubscriptionRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _workflowMessageService = workflowMessageService;
        _workflowSMSService = workflowSMSService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Delete a back in stock subscription
    /// </summary>
    /// <param name="subscription">Subscription</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteSubscriptionAsync(BackInStockSubscription subscription)
    {
        await _backInStockSubscriptionRepository.DeleteAsync(subscription);
    }

    /// <summary>
    /// Gets all subscriptions
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="storeId">Store identifier; pass 0 to load all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the subscriptions
    /// </returns>
    public virtual async Task<IPagedList<BackInStockSubscription>> GetAllSubscriptionsByCustomerIdAsync(int customerId,
        int storeId = 0, int pageIndex = 0, int pageSize = int.MaxValue, int warehouseId = 1)
    {
        return await _backInStockSubscriptionRepository.GetAllPagedAsync(query =>
        {
            //customer
            if (customerId > 0)
                query = query.Where(biss => biss.CustomerId == customerId);

            //store
            if (storeId > 0)
                query = query.Where(biss => biss.StoreId == storeId);
            if (warehouseId > 0)
                query = query.Where(biss => biss.WarehouseId == warehouseId);

            //product
            query = from q in query
                    join p in _productRepository.Table on q.ProductId equals p.Id
                    where !p.Deleted
                    select q;

            query = query.OrderByDescending(biss => biss.CreatedOnUtc);

            return query;
        }, pageIndex, pageSize);
    }

    /// <summary>
    /// Gets all subscriptions
    /// </summary>
    /// <param name="customerId">Customer id</param>
    /// <param name="productId">Product identifier</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the subscriptions
    /// </returns>
    public virtual async Task<BackInStockSubscription> FindSubscriptionAsync(int customerId, int productId, int storeId)
    {
        var query = from biss in _backInStockSubscriptionRepository.Table
                    orderby biss.CreatedOnUtc descending
                    where biss.CustomerId == customerId &&
                          biss.ProductId == productId &&
                          biss.StoreId == storeId
                    select biss;

        var subscription = await query.FirstOrDefaultAsync();

        return subscription;
    }

    /// <summary>
    /// Gets a subscription
    /// </summary>
    /// <param name="subscriptionId">Subscription identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the subscription
    /// </returns>
    public virtual async Task<BackInStockSubscription> GetSubscriptionByIdAsync(int subscriptionId)
    {
        return await _backInStockSubscriptionRepository.GetByIdAsync(subscriptionId, cache => default);
    }

    /// <summary>
    /// Get a subscription by phonenumber and productid
    /// </summary>
    /// <param name="phoneNumber">phonenumber</param>
    /// <param name="productId">product identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the subscription
    /// </returns>
    public virtual async Task<BackInStockSubscription> FindSubscriptionByPhonenumberAndProductId(string phoneNumber,
        int productId)
    {
        //var query = from biss in _backInStockSubscriptionRepository.Table
        //            orderby biss.CreatedOnUtc descending
        //            where
        //                  biss.CustomerPhone == phoneNumber &&
        //                  biss.ProductId == productId
        //            select biss;

        //var subscription = await query.FirstOrDefaultAsync();

        //return subscription;
        return new BackInStockSubscription();
    }

    /// <summary>
    /// Inserts subscription
    /// </summary>
    /// <param name="subscription">Subscription</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertSubscriptionAsync(BackInStockSubscription subscription)
    {
        await _backInStockSubscriptionRepository.InsertAsync(subscription);
    }

    /// <summary>
    /// Send notification to subscribers
    /// </summary>
    /// <param name="product">Product</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the number of sent email
    /// </returns>
    public virtual async Task<int> SendNotificationsToSubscribersAsync(Product product, int warehouseid = 0)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        var result = 0;
        var subscriptions = await GetAllSubscriptionsByProductIdAsync(product.Id, warehouseId: warehouseid);

        foreach (var subscription in subscriptions)
        {
            var customerLanguageId = await _genericAttributeService.GetAttributeAsync<Customer, int>(subscription.CustomerId, SiteGeekCustomerDefaults.LanguageIdAttribute, subscription.StoreId);

            if (warehouseid == 0 || warehouseid == 1)
            {
                result += (await _workflowMessageService.SendBackInStockNotificationAsync(subscription, customerLanguageId)).Count;
                await _workflowSMSService.SendBackInStockNotificationAsync(subscription);
            }
            else
            {
                result += (await _workflowMessageService.SendBackInStockNotificationFromStoreAsync(subscription, customerLanguageId)).Count;
                await _workflowSMSService.SendBackInStockNotificationFromStoreAsync(subscription);
            }
        }

        for (var i = 0; i <= subscriptions.Count - 1; i++)
            await DeleteSubscriptionAsync(subscriptions[i]);

        return result;
    }

    /// <summary>
    /// Gets all subscriptions
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="storeId">Store identifier; pass 0 to load all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the subscriptions
    /// </returns>
    public virtual async Task<IPagedList<BackInStockSubscription>> GetAllSubscriptionsByProductIdAsync(int productId,
        int storeId = 0, int pageIndex = 0, int pageSize = int.MaxValue, int warehouseId = 0)
    {
        return await _backInStockSubscriptionRepository.GetAllPagedAsync(query =>
        {
            //product
            if (productId > 0)
                query = query.Where(biss => biss.ProductId == productId);

            //store
            if (storeId > 0)
                query = query.Where(biss => biss.StoreId == storeId);
            if (warehouseId > 0)
                query = query.Where(biss => biss.WarehouseId == warehouseId);

            //customer
            query = from biss in query
                    join c in _customerRepository.Table on biss.CustomerId equals c.Id
                    where c.Active && !c.Deleted
                    select biss;

            query = query.OrderByDescending(biss => biss.CreatedOnUtc);

            return query;
        }, pageIndex, pageSize);
    }

    #endregion
}
