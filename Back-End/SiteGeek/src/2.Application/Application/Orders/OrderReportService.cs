using Application.Catalog.Interfaces;
using Application.Directory.Interfaces;
using Application.ExportImport.ExcelItems;
using Application.Helpers;
using Application.Orders.Interfaces;
using Application.Stores;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Entities.Payments.Enums;
using Domain.Entities.Shipping.Enums;
using Domain.Interfaces.Persistence;
using Domain.ReportLine.Orders;
using SharedKernel;
using SharedKernel.Enums;
using SharedKernel.Extensions.Data;
using SharedKernel.Settings.Directory;
using System.Globalization;

namespace Application.Orders;

/// <summary>
/// Order report service
/// </summary>
public partial class OrderReportService : IOrderReportService
{
    #region Fields

    private readonly CurrencySettings _currencySettings;
    private readonly ICurrencyService _currencyService;
    private readonly IDateTimeHelper _dateTimeHelper;
    private readonly IPriceFormatter _priceFormatter;
    private readonly IRepository<Address> _addressRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<OrderItem> _orderItemRepository;
    private readonly IRepository<OrderNote> _orderNoteRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<ProductCategory> _productCategoryRepository;
    private readonly IRepository<ProductManufacturer> _productManufacturerRepository;
    private readonly IRepository<ProductWarehouseInventory> _productWarehouseInventoryRepository;
    private readonly IStoreMappingService _storeMappingService;
    private readonly IWorkContext _workContext;
    private readonly IRepository<ProductCategory> _categoryRepository;
    private readonly ICategoryService _categoryService;
    private readonly IManufacturerService _manufacturerService;
    private readonly IRepository<Category> _categoryRepositoryTable;
    private readonly IRepository<Manufacturer> _manufacturerRepository;

    #endregion

    #region Ctor

    public OrderReportService(
        CurrencySettings currencySettings,
        ICurrencyService currencyService,
        IDateTimeHelper dateTimeHelper,
        IPriceFormatter priceFormatter,
        IRepository<Address> addressRepository,
        IRepository<Order> orderRepository,
        IRepository<OrderItem> orderItemRepository,
        IRepository<OrderNote> orderNoteRepository,
        IRepository<Product> productRepository,
        IRepository<ProductCategory> productCategoryRepository,
        IRepository<ProductManufacturer> productManufacturerRepository,
        IRepository<ProductWarehouseInventory> productWarehouseInventoryRepository,
        IStoreMappingService storeMappingService,
        IWorkContext workContext,
        IRepository<ProductCategory> categoryRepository,
        IRepository<Customer> customerRepository,
        ICategoryService categoryService,
        IManufacturerService manufacturerService,
        IRepository<Category> categoryRepositoryTable,
        IRepository<Manufacturer> manufacturerRepository)
    {
        _currencySettings = currencySettings;
        _currencyService = currencyService;
        _dateTimeHelper = dateTimeHelper;
        _priceFormatter = priceFormatter;
        _addressRepository = addressRepository;
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _orderNoteRepository = orderNoteRepository;
        _productRepository = productRepository;
        _productCategoryRepository = productCategoryRepository;
        _productManufacturerRepository = productManufacturerRepository;
        _productWarehouseInventoryRepository = productWarehouseInventoryRepository;
        _storeMappingService = storeMappingService;
        _workContext = workContext;
        _categoryRepository = categoryRepository;
        _customerRepository = customerRepository;
        _categoryService = categoryService;
        _manufacturerService = manufacturerService;
        _categoryRepositoryTable = categoryRepositoryTable;
        _manufacturerRepository = manufacturerRepository;
    }

    #endregion

    #region Utils

    /// <summary>
    /// Search order items
    /// </summary>
    /// <param name="storeId">Store identifier (orders placed in a specific store); 0 to load all records</param>
    /// <param name="vendorId">Vendor identifier; 0 to load all records</param>
    /// <param name="categoryId">Category identifier; 0 to load all records</param>
    /// <param name="manufacturerId">Manufacturer identifier; 0 to load all records</param>
    /// <param name="createdFromUtc">Order created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Order created date to (UTC); null to load all records</param>
    /// <param name="os">Order status; null to load all records</param>
    /// <param name="ps">Order payment status; null to load all records</param>
    /// <param name="ss">Shipping status; null to load all records</param>
    /// <param name="billingStateProvinceId">Billing stateProvince identifier; 0 to load all records</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>Result query</returns>
    private IQueryable<OrderItem> SearchOrderItems(
        int categoryId = 0,
        int manufacturerId = 0,
        int storeId = 0,
        int vendorId = 0,
        DateTime? createdFromUtc = null,
        DateTime? createdToUtc = null,
        OrderStatus? os = null,
        PaymentStatus? ps = null,
        ShippingStatus? ss = null,
        int billingStateProvinceId = 0,
        bool showHidden = false,
        bool? customerType = null)
    {
        int? orderStatusId = null;
        if (os.HasValue)
            orderStatusId = (int)os.Value;

        int? paymentStatusId = null;
        if (ps.HasValue)
            paymentStatusId = (int)ps.Value;

        int? shippingStatusId = null;
        if (ss.HasValue)
            shippingStatusId = (int)ss.Value;

        var orderItems = from orderItem in _orderItemRepository.Table
                         join o in _orderRepository.Table on orderItem.OrderId equals o.Id
                         join p in _productRepository.Table on orderItem.ProductId equals p.Id
                         join oba in _addressRepository.Table on o.BillingAddressId equals oba.Id
                         join cus in _customerRepository.Table on o.CustomerId equals cus.Id
                         where (storeId == 0 || storeId == o.StoreId) &&
                             (!customerType.HasValue || cus.UseLegalInfo == customerType.Value) &&
                             (!orderStatusId.HasValue || orderStatusId == o.OrderStatusId) &&
                             (!paymentStatusId.HasValue || paymentStatusId == o.PaymentStatusId) &&
                             (!shippingStatusId.HasValue || shippingStatusId == o.ShippingStatusId) &&
                             !o.Deleted && !p.Deleted &&
                             (vendorId == 0 || p.VendorId == vendorId) &&
                             (billingStateProvinceId == 0 || oba.StateProvinceId == billingStateProvinceId) &&
                             (showHidden || p.Published)
                         select orderItem;

        if (categoryId > 0)
        {
            orderItems = from orderItem in orderItems
                         join p in _productRepository.Table on orderItem.ProductId equals p.Id
                         join pc in _productCategoryRepository.Table on p.Id equals pc.ProductId
                         into p_pc
                         from pc in p_pc.DefaultIfEmpty()
                         where pc.CategoryId == categoryId
                         select orderItem;
        }

        if (manufacturerId > 0)
        {
            orderItems = from orderItem in orderItems
                         join p in _productRepository.Table on orderItem.ProductId equals p.Id
                         join pm in _productManufacturerRepository.Table on p.Id equals pm.ProductId
                         into p_pm
                         from pm in p_pm.DefaultIfEmpty()
                         where pm.ManufacturerId == manufacturerId
                         select orderItem;
        }

        if (createdFromUtc.HasValue)
        {
            orderItems = from orderItem in orderItems
                         join o in _orderRepository.Table on orderItem.OrderId equals o.Id
                         where o.CreatedOnUtc >= createdFromUtc.Value
                         select orderItem;
        }

        if (createdToUtc.HasValue)
        {
            orderItems = from orderItem in orderItems
                         join o in _orderRepository.Table on orderItem.OrderId equals o.Id
                         where o.CreatedOnUtc <= createdToUtc.Value
                         select orderItem;
        }

        return orderItems;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Get "order by stateProvince" report
    /// </summary>
    /// <param name="storeId">Store identifier</param>
    /// <param name="os">Order status</param>
    /// <param name="ps">Payment status</param>
    /// <param name="ss">Shipping status</param>
    /// <param name="startTimeUtc">Start date</param>
    /// <param name="endTimeUtc">End date</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<IList<OrderByStateProvinceReportLine>> GetStateProvinceReportAsync(int storeId, OrderStatus? os,
        PaymentStatus? ps, ShippingStatus? ss, DateTime? startTimeUtc, DateTime? endTimeUtc)
    {
        int? orderStatusId = null;
        if (os.HasValue)
            orderStatusId = (int)os.Value;

        int? paymentStatusId = null;
        if (ps.HasValue)
            paymentStatusId = (int)ps.Value;

        int? shippingStatusId = null;
        if (ss.HasValue)
            shippingStatusId = (int)ss.Value;

        var query = _orderRepository.Table;
        query = query.Where(o => !o.Deleted);
        if (storeId > 0)
            query = query.Where(o => o.StoreId == storeId);
        if (orderStatusId.HasValue)
            query = query.Where(o => o.OrderStatusId == orderStatusId.Value);
        if (paymentStatusId.HasValue)
            query = query.Where(o => o.PaymentStatusId == paymentStatusId.Value);
        if (shippingStatusId.HasValue)
            query = query.Where(o => o.ShippingStatusId == shippingStatusId.Value);
        if (startTimeUtc.HasValue)
            query = query.Where(o => startTimeUtc.Value <= o.CreatedOnUtc);
        if (endTimeUtc.HasValue)
            query = query.Where(o => endTimeUtc.Value >= o.CreatedOnUtc);

        var report = await (from oq in query
                            join a in _addressRepository.Table on oq.BillingAddressId equals a.Id
                            group oq by a.CityId
                      into result
                            select new
                            {
                                StateProvinceId = result.Key,
                                TotalOrders = result.Count(),
                                SumOrders = result.Sum(o => o.OrderTotal)
                            })
            .OrderByDescending(x => x.SumOrders)
            .Select(r => new OrderByStateProvinceReportLine
            {
                StateProvinceId = r.StateProvinceId,
                TotalOrders = r.TotalOrders,
                SumOrders = r.SumOrders
            })
            .ToListAsync();

        return report;
    }

    /// <summary>
    /// Get order average report
    /// </summary>
    /// <param name="storeId">Store identifier; pass 0 to ignore this parameter</param>
    /// <param name="vendorId">Vendor identifier; pass 0 to ignore this parameter</param>
    /// <param name="productId">Product identifier which was purchased in an order; 0 to load all orders</param>
    /// <param name="warehouseId">Warehouse identifier; pass 0 to ignore this parameter</param>
    /// <param name="billingStateProvinceId">Billing stateProvince identifier; 0 to load all orders</param>
    /// <param name="orderId">Order identifier; pass 0 to ignore this parameter</param>
    /// <param name="paymentMethodSystemName">Payment method system name; null to load all records</param>
    /// <param name="osIds">Order status identifiers</param>
    /// <param name="psIds">Payment status identifiers</param>
    /// <param name="ssIds">Shipping status identifiers</param>
    /// <param name="startTimeUtc">Start date</param>
    /// <param name="endTimeUtc">End date</param>
    /// <param name="billingPhone">Billing phone. Leave empty to load all records.</param>
    /// <param name="billingEmail">Billing email. Leave empty to load all records.</param>
    /// <param name="billingLastName">Billing last name. Leave empty to load all records.</param>
    /// <param name="orderNotes">Search in order notes. Leave empty to load all records.</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<OrderAverageReportLine> GetOrderAverageReportLineAsync(int storeId = 0,
        int vendorId = 0, int productId = 0, int warehouseId = 0, int billingStateProvinceId = 0,
        int billingCityId = 0,
        int billingCategoryId = 0,
        int billingManufacturerId = 0,
        int orderId = 0, string paymentMethodSystemName = null,
        List<int> osIds = null, List<int> psIds = null, List<int> ssIds = null,
        DateTime? startTimeUtc = null, DateTime? endTimeUtc = null,
        string billingPhone = null, string billingEmail = null, string billingLastName = "", string orderNotes = null)
    {
        var query = _orderRepository.Table;

        query = query.Where(o => !o.Deleted);
        if (storeId > 0)
            query = query.Where(o => o.StoreId == storeId);
        if (orderId > 0)
            query = query.Where(o => o.Id == orderId);

        if (vendorId > 0)
            query = from o in query
                    join oi in _orderItemRepository.Table on o.Id equals oi.OrderId
                    join p in _productRepository.Table on oi.ProductId equals p.Id
                    where p.VendorId == vendorId
                    select o;

        if (productId > 0)
            query = from o in query
                    join oi in _orderItemRepository.Table on o.Id equals oi.OrderId
                    where oi.ProductId == productId
                    select o;

        if (warehouseId > 0)
        {
            var manageStockInventoryMethodId = (int)ManageInventoryMethod.ManageStock;

            query = from o in query
                    join oi in _orderItemRepository.Table on o.Id equals oi.OrderId
                    join p in _productRepository.Table on oi.ProductId equals p.Id
                    join pwi in _productWarehouseInventoryRepository.Table on p.Id equals pwi.ProductId
                    where
                        //"Use multiple warehouses" enabled
                        //we search in each warehouse
                        (p.ManageInventoryMethodId == manageStockInventoryMethodId && p.UseMultipleWarehouses && pwi.WarehouseId == warehouseId) ||
                        //"Use multiple warehouses" disabled
                        //we use standard "warehouse" property
                        ((p.ManageInventoryMethodId != manageStockInventoryMethodId || !p.UseMultipleWarehouses) && p.WarehouseId == warehouseId)
                    select o;
        }

        query = from o in query
                join oba in _addressRepository.Table on o.BillingAddressId equals oba.Id
                where
                    (billingStateProvinceId <= 0 || oba.StateProvinceId == billingStateProvinceId) &&
                    (billingCityId <= 0 || oba.CityId == billingCityId) &&
                    (string.IsNullOrEmpty(billingPhone) || (!string.IsNullOrEmpty(oba.PhoneNumber) && oba.PhoneNumber.Contains(billingPhone))) &&
                    (string.IsNullOrEmpty(billingEmail) || (!string.IsNullOrEmpty(oba.Email) && oba.Email.Contains(billingEmail))) &&
                    (string.IsNullOrEmpty(billingLastName) || (!string.IsNullOrEmpty(oba.LastName) && oba.LastName.Contains(billingLastName)))
                select o;

        if (billingCategoryId > 0)
        {
            query = from p in query
                    join orderItem in _orderItemRepository.Table on p.Id equals orderItem.OrderId
                    join productCategory in _categoryRepository.Table on orderItem.ProductId equals productCategory.ProductId
                    where productCategory.CategoryId == billingCategoryId
                    select p;
        }

        if (billingManufacturerId > 0)
        {
            query = from p in query
                    join orderItem in _orderItemRepository.Table on p.Id equals orderItem.OrderId
                    join productManufacturer in _productManufacturerRepository.Table on orderItem.ProductId equals productManufacturer.ProductId
                    where productManufacturer.ManufacturerId == billingManufacturerId
                    select p;
        }

        if (!string.IsNullOrEmpty(paymentMethodSystemName))
            query = query.Where(o => o.PaymentMethodSystemName == paymentMethodSystemName);

        if (osIds != null && osIds.Any())
            query = query.Where(o => osIds.Contains(o.OrderStatusId));

        if (psIds != null && psIds.Any())
            query = query.Where(o => psIds.Contains(o.PaymentStatusId));

        if (ssIds != null && ssIds.Any())
            query = query.Where(o => ssIds.Contains(o.ShippingStatusId));

        if (startTimeUtc.HasValue)
            query = query.Where(o => startTimeUtc.Value <= o.CreatedOnUtc);

        if (endTimeUtc.HasValue)
            query = query.Where(o => endTimeUtc.Value >= o.CreatedOnUtc);

        if (!string.IsNullOrEmpty(orderNotes))
            query = from o in query
                    join n in _orderNoteRepository.Table on o.Id equals n.OrderId
                    where n.Note.Contains(orderNotes)
                    select o;

        var item = await (from oq in query
                          group oq by 1
            into result
                          select new
                          {
                              OrderCount = result.Count(),
                              OrderShippingExclTaxSum = result.Sum(o => o.OrderShippingExclTax),
                              OrderPaymentFeeExclTaxSum = result.Sum(o => o.PaymentMethodAdditionalFeeExclTax),
                              OrderTaxSum = result.Sum(o => o.OrderTax),
                              OrderTotalSum = result.Sum(o => o.OrderTotal),
                              OrederRefundedAmountSum = result.Sum(o => o.RefundedAmount),
                          }).Select(r => new OrderAverageReportLine
                          {
                              CountOrders = r.OrderCount,
                              SumShippingExclTax = r.OrderShippingExclTaxSum,
                              OrderPaymentFeeExclTaxSum = r.OrderPaymentFeeExclTaxSum,
                              SumTax = r.OrderTaxSum,
                              SumOrders = r.OrderTotalSum,
                              SumRefundedAmount = r.OrederRefundedAmountSum
                          })
            .FirstOrDefaultAsync();

        item ??= new OrderAverageReportLine
        {
            CountOrders = 0,
            SumShippingExclTax = decimal.Zero,
            OrderPaymentFeeExclTaxSum = decimal.Zero,
            SumTax = decimal.Zero,
            SumOrders = decimal.Zero
        };
        return item;
    }

    /// <summary>
    /// Get order average report
    /// </summary>
    /// <param name="storeId">Store identifier</param>
    /// <param name="os">Order status</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<OrderAverageReportLineSummary> OrderAverageReportAsync(int storeId, OrderStatus os)
    {
        var item = new OrderAverageReportLineSummary
        {
            OrderStatus = os
        };
        var orderStatuses = new List<int> { (int)os };

        var nowDt = await _dateTimeHelper.ConvertToUserTimeAsync(DateTime.Now);
        var timeZone = await _dateTimeHelper.GetCurrentTimeZoneAsync();

        //today
        var t1 = new DateTime(nowDt.Year, nowDt.Month, nowDt.Day);
        DateTime? startTime1 = _dateTimeHelper.ConvertToUtcTime(t1, timeZone);
        var todayResult = await GetOrderAverageReportLineAsync(storeId,
            osIds: orderStatuses,
            startTimeUtc: startTime1);
        item.SumTodayOrders = todayResult.SumOrders;
        item.CountTodayOrders = todayResult.CountOrders;

        //week
        var fdow = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
        var today = new DateTime(nowDt.Year, nowDt.Month, nowDt.Day);
        var t2 = today.AddDays(-(today.DayOfWeek - fdow));
        DateTime? startTime2 = _dateTimeHelper.ConvertToUtcTime(t2, timeZone);
        var weekResult = await GetOrderAverageReportLineAsync(storeId,
            osIds: orderStatuses,
            startTimeUtc: startTime2);
        item.SumThisWeekOrders = weekResult.SumOrders;
        item.CountThisWeekOrders = weekResult.CountOrders;

        //month
        var t3 = new DateTime(nowDt.Year, nowDt.Month, 1);
        DateTime? startTime3 = _dateTimeHelper.ConvertToUtcTime(t3, timeZone);
        var monthResult = await GetOrderAverageReportLineAsync(storeId,
            osIds: orderStatuses,
            startTimeUtc: startTime3);
        item.SumThisMonthOrders = monthResult.SumOrders;
        item.CountThisMonthOrders = monthResult.CountOrders;

        //year
        var t4 = new DateTime(nowDt.Year, 1, 1);
        DateTime? startTime4 = _dateTimeHelper.ConvertToUtcTime(t4, timeZone);
        var yearResult = await GetOrderAverageReportLineAsync(storeId,
            osIds: orderStatuses,
            startTimeUtc: startTime4);
        item.SumThisYearOrders = yearResult.SumOrders;
        item.CountThisYearOrders = yearResult.CountOrders;

        //all time
        var allTimeResult = await GetOrderAverageReportLineAsync(storeId, osIds: orderStatuses);
        item.SumAllTimeOrders = allTimeResult.SumOrders;
        item.CountAllTimeOrders = allTimeResult.CountOrders;

        return item;
    }

    /// <summary>
    /// Get sales summary report
    /// </summary>
    /// <param name="storeId">Store identifier (orders placed in a specific store); 0 to load all records</param>
    /// <param name="vendorId">Vendor identifier; 0 to load all records</param>
    /// <param name="categoryId">Category identifier; 0 to load all records</param>
    /// <param name="productId">Product identifier; 0 to load all records</param>
    /// <param name="manufacturerId">Manufacturer identifier; 0 to load all records</param>
    /// <param name="createdFromUtc">Order created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Order created date to (UTC); null to load all records</param>
    /// <param name="os">Order status; null to load all records</param>
    /// <param name="ps">Order payment status; null to load all records</param>
    /// <param name="billingStateProvinceId">Billing stateProvince identifier; 0 to load all records</param>
    /// <param name="groupBy">0 - group by day, 1 - group by week, 2 - group by total month</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    private IQueryable<SalesSummaryReportLine> ssReport;

    public virtual async Task<IPagedList<SalesSummaryReportLine>> SalesSummaryReportAsync(
        int categoryId = 0,
        int productId = 0,
        int manufacturerId = 0,
        int storeId = 0,
        int vendorId = 0,
        DateTime? createdFromUtc = null,
        DateTime? createdToUtc = null,
        OrderStatus? os = null,
        PaymentStatus? ps = null,
        int billingStateProvinceId = 0,
        GroupByOptions groupBy = GroupByOptions.Day,
        int pageIndex = 0,
        int pageSize = int.MaxValue)
    {
        int? orderStatusId = null;
        if (os.HasValue)
            orderStatusId = (int)os.Value;

        int? paymentStatusId = null;
        if (ps.HasValue)
            paymentStatusId = (int)ps.Value;

        //var orderItems = SearchOrderItems(categoryId, manufacturerId, storeId, vendorId, createdFromUtc, createdToUtc, os, ps, null, billingStateProvinceId);

        var query = _orderRepository.Table;
        query = query.Where(o => !o.Deleted);

        //filter by date
        if (createdFromUtc.HasValue)
            query = query.Where(o => createdFromUtc.Value <= o.CreatedOnUtc);

        if (createdToUtc.HasValue)
            query = query.Where(o => createdToUtc.Value >= o.CreatedOnUtc);

        //filter by order status
        if (orderStatusId.HasValue)
            query = query.Where(o => o.OrderStatusId == orderStatusId);

        //filter by payment status
        if (paymentStatusId.HasValue)
            query = query.Where(o => o.PaymentStatusId == paymentStatusId);

        //filter by category
        if (categoryId > 0)
            query = from o in query
                    join oi in _orderItemRepository.Table on o.Id equals oi.OrderId
                    join p in _productRepository.Table on oi.ProductId equals p.Id
                    join pc in _productCategoryRepository.Table on p.Id equals pc.ProductId
                    where pc.CategoryId == categoryId
                    select o;

        //filter by manufacturer
        if (manufacturerId > 0)
            query = from o in query
                    join oi in _orderItemRepository.Table on o.Id equals oi.OrderId
                    join p in _productRepository.Table on oi.ProductId equals p.Id
                    join pm in _productManufacturerRepository.Table on p.Id equals pm.ProductId
                    where pm.ManufacturerId == manufacturerId
                    select o;

        //filter by stateProvince
        if (billingStateProvinceId > 0)
            query = from o in query
                    join oba in _addressRepository.Table on o.BillingAddressId equals oba.Id
                    where
                        billingStateProvinceId <= 0 || oba.StateProvinceId == billingStateProvinceId
                    select o;

        //filter by product
        if (productId > 0)
            query = from o in query
                    join oi in _orderItemRepository.Table on o.Id equals oi.OrderId
                    where oi.ProductId == productId
                    select o;

        //filter by store
        if (storeId > 0)
            query = query.Where(o => o.StoreId == storeId);

        var primaryStoreCurrency = await _currencyService.GetCurrencyByIdAsync(_currencySettings.PrimaryStoreCurrencyId);

        var items = groupBy switch
        {
            GroupByOptions.Day => from oq in query
                                  group oq by $"{oq.CreatedOnUtc.Year}-{oq.CreatedOnUtc.Month}-{oq.CreatedOnUtc.Day}" into result
                                  let orderItems = _orderItemRepository.Table.Where(oi => oi.OrderId == result.FirstOrDefault().Id)
                                  select new
                                  {
                                      OrderSummary = result.Key,
                                      OrderSummaryType = groupBy,
                                      OrderCount = result.Count(),
                                      OrderShippingExclTaxSum = result.Sum(o => o.OrderShippingExclTax),
                                      OrderPaymentFeeExclTaxSum = result.Sum(o => o.PaymentMethodAdditionalFeeExclTax),
                                      OrderTaxSum = result.Sum(o => o.OrderTax),
                                      OrderTotalSum = result.Sum(o => o.OrderTotal),
                                      OrederRefundedAmountSum = result.Sum(o => o.RefundedAmount),
                                      OrderTotalCost = orderItems.Sum(oi => (decimal?)oi.OriginalProductCost * oi.Quantity)
                                  },
            GroupByOptions.Week => from oq in query
                                   group oq by $"{oq.CreatedOnUtc.Year}-{oq.CreatedOnUtc.Month}-{oq.CreatedOnUtc.Day - (int)oq.CreatedOnUtc.DayOfWeek}" into result
                                   let orderItems = _orderItemRepository.Table.Where(oi => oi.OrderId == result.FirstOrDefault().Id)
                                   select new
                                   {
                                       OrderSummary = result.Key,
                                       OrderSummaryType = groupBy,
                                       OrderCount = result.Count(),
                                       OrderShippingExclTaxSum = result.Sum(o => o.OrderShippingExclTax),
                                       OrderPaymentFeeExclTaxSum = result.Sum(o => o.PaymentMethodAdditionalFeeExclTax),
                                       OrderTaxSum = result.Sum(o => o.OrderTax),
                                       OrderTotalSum = result.Sum(o => o.OrderTotal),
                                       OrederRefundedAmountSum = result.Sum(o => o.RefundedAmount),
                                       OrderTotalCost = orderItems.Sum(oi => (decimal?)oi.OriginalProductCost * oi.Quantity)
                                   },
            GroupByOptions.Month => from oq in query
                                    group oq by $"{oq.CreatedOnUtc.Year}-{oq.CreatedOnUtc.Month}" into result
                                    let orderItems = _orderItemRepository.Table.Where(oi => oi.OrderId == result.FirstOrDefault().Id)
                                    select new
                                    {
                                        OrderSummary = result.Key,
                                        OrderSummaryType = groupBy,
                                        OrderCount = result.Count(),
                                        OrderShippingExclTaxSum = result.Sum(o => o.OrderShippingExclTax),
                                        OrderPaymentFeeExclTaxSum = result.Sum(o => o.PaymentMethodAdditionalFeeExclTax),
                                        OrderTaxSum = result.Sum(o => o.OrderTax),
                                        OrderTotalSum = result.Sum(o => o.OrderTotal),
                                        OrederRefundedAmountSum = result.Sum(o => o.RefundedAmount),
                                        OrderTotalCost = orderItems.Sum(oi => (decimal?)oi.OriginalProductCost * oi.Quantity)
                                    },
            _ => default
        };

        if (groupBy != GroupByOptions.Orders)
        {
            ssReport =
            from orderItem in items
            orderby orderItem.OrderSummary descending
            select new SalesSummaryReportLine
            {
                Summary = orderItem.OrderSummary,
                SummaryType = (int)orderItem.OrderSummaryType,
                NumberOfOrders = orderItem.OrderCount,
                Profit = orderItem.OrderTotalSum
                     - orderItem.OrderShippingExclTaxSum
                     - orderItem.OrderPaymentFeeExclTaxSum
                     - orderItem.OrderTaxSum
                     - orderItem.OrederRefundedAmountSum
                     - Convert.ToDecimal(orderItem.OrderTotalCost),
                Shipping = orderItem.OrderShippingExclTaxSum.ToString(CultureInfo.CurrentCulture),
                Tax = orderItem.OrderTaxSum.ToString(CultureInfo.CurrentCulture),
                OrderTotal = orderItem.OrderTotalSum.ToString(CultureInfo.CurrentCulture)
            };
        }
        else if (groupBy == GroupByOptions.Orders)
        {
            ssReport = from order in query
                       orderby order.Id descending
                       select new SalesSummaryReportLine
                       {
                           Profit = order.OrderTotal,
                           OrderTotal = order.OrderTotal.ToString(),
                           NumberOfOrders = 1,
                           Shipping = order.OrderShippingInclTax.ToString(),
                           SummaryType = (int)groupBy,
                           Summary = order.CreatedOnUtc.ToString("dd,MMMM,yyyy")
                       };
        }
        else
        {
            throw new ArgumentNullException();
        }

        var report = ssReport.ToPagedListAsync(pageIndex, pageSize);
        var dayFormat = "MMM dd, yyyy";

        foreach (var reportLine in report.Result)
        {
            var isCorrectDate =
                DateTime.TryParseExact(reportLine.Summary, "yyyy-MM-dd", null, DateTimeStyles.None, out var date) ||
                DateTime.TryParseExact(reportLine.Summary, "yyyy-M-d", null, DateTimeStyles.None, out date) ||
                DateTime.TryParseExact(reportLine.Summary, "yyyy-MM", null, DateTimeStyles.None, out date) ||
                DateTime.TryParseExact(reportLine.Summary, "yyyy-M", null, DateTimeStyles.None, out date);

            if (groupBy == GroupByOptions.Week)
            {
                if (!isCorrectDate)
                {
                    var data = reportLine.Summary.Replace("--", "-").Split("-").Select(int.Parse).ToList();
                    date = new DateTime(data[0], data[1], 1).AddDays((data[2] + 1) * -1);
                }

                var date1 = date.ToString(dayFormat);
                var date2 = date.AddDays(6).ToString(dayFormat);
                reportLine.Summary = $"{date1} - {date2}";
            }
            else if (isCorrectDate)
            {
                var dateFormat = groupBy switch
                {
                    GroupByOptions.Day => dayFormat,
                    GroupByOptions.Month => "MMMM, yyyy",
                    _ => ""
                };

                reportLine.Summary = date.ToString(dateFormat);
            }

            reportLine.ProfitStr = await _priceFormatter.FormatPriceAsync(reportLine.Profit, true, false);
            reportLine.Shipping = await _priceFormatter
                .FormatShippingPriceAsync(Convert.ToDecimal(reportLine.Shipping), true, primaryStoreCurrency, (await _workContext.GetWorkingLanguageAsync()).Id, false);
            reportLine.Tax = await _priceFormatter.FormatPriceAsync(Convert.ToDecimal(reportLine.Tax), true, false);
            reportLine.OrderTotal = await _priceFormatter.FormatPriceAsync(Convert.ToDecimal(reportLine.OrderTotal), true, false);
        }

        return report.Result;
    }

    /// <summary>
    /// Get best sellers report
    /// </summary>
    /// <param name="storeId">Store identifier (orders placed in a specific store); 0 to load all records</param>
    /// <param name="vendorId">Vendor identifier; 0 to load all records</param>
    /// <param name="categoryId">Category identifier; 0 to load all records</param>
    /// <param name="manufacturerId">Manufacturer identifier; 0 to load all records</param>
    /// <param name="createdFromUtc">Order created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Order created date to (UTC); null to load all records</param>
    /// <param name="os">Order status; null to load all records</param>
    /// <param name="ps">Order payment status; null to load all records</param>
    /// <param name="ss">Shipping status; null to load all records</param>
    /// <param name="billingStateProvinceId">Billing stateProvince identifier; 0 to load all records</param>
    /// <param name="orderBy">1 - order by quantity, 2 - order by total amount</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<IPagedList<BestsellersReportLine>> BestSellersReportAsync(
        int categoryId = 0,
        int manufacturerId = 0,
        int storeId = 0,
        int vendorId = 0,
        DateTime? createdFromUtc = null,
        DateTime? createdToUtc = null,
        OrderStatus? os = null,
        PaymentStatus? ps = null,
        ShippingStatus? ss = null,
        int billingStateProvinceId = 0,
        OrderByEnum orderBy = OrderByEnum.OrderByQuantity,
        int pageIndex = 0,
        int pageSize = int.MaxValue,
        bool showHidden = false)
    {

        var bestSellers = SearchOrderItems(categoryId, manufacturerId, storeId, vendorId, createdFromUtc, createdToUtc, os, ps, ss, billingStateProvinceId, showHidden);

        var bsReport =
            //group by products
            from orderItem in bestSellers
            group orderItem by orderItem.ProductId into g
            select new BestsellersReportLine
            {
                ProductId = g.Key,
                TotalAmount = g.Sum(x => x.PriceExclTax),
                TotalQuantity = g.Sum(x => x.Quantity)
            };

        bsReport = orderBy switch
        {
            OrderByEnum.OrderByQuantity => bsReport.OrderByDescending(x => x.TotalQuantity),
            OrderByEnum.OrderByTotalAmount => bsReport.OrderByDescending(x => x.TotalAmount),
            _ => throw new ArgumentException("Wrong orderBy parameter", nameof(orderBy)),
        };

        bsReport = bsReport.OrderByDescending(c => c.TotalQuantity);
        var result = await bsReport.ToPagedListAsync(pageIndex, pageSize);

        return result;
    }

    /// <summary>
    /// get best sellers report for excel
    /// </summary>
    /// <param name="categoryId"></param>
    /// <param name="manufacturerId"></param>
    /// <param name="storeId"></param>
    /// <param name="vendorId"></param>
    /// <param name="createdFromUtc"></param>
    /// <param name="createdToUtc"></param>
    /// <param name="os"></param>
    /// <param name="ps"></param>
    /// <param name="ss"></param>
    /// <param name="billingStateProvinceId"></param>
    /// <param name="orderBy"></param>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <param name="showHidden"></param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    /// <exception cref="ArgumentException"></exception>
    public virtual async Task<IPagedList<BestSellers>> BestSellersExcelReportAsync(
        int categoryId = 0,
        int manufacturerId = 0,
        int storeId = 0,
        int vendorId = 0,
        DateTime? createdFromUtc = null,
        DateTime? createdToUtc = null,
        OrderStatus? os = null,
        PaymentStatus? ps = null,
        ShippingStatus? ss = null,
        int billingStateProvinceId = 0,
        OrderByEnum orderBy = OrderByEnum.OrderByQuantity,
        int pageIndex = 0,
        int pageSize = int.MaxValue,
        bool showHidden = false)
    {

        var bestSellers = SearchOrderItems(categoryId, manufacturerId, storeId, vendorId, createdFromUtc, createdToUtc, os, ps, ss, billingStateProvinceId, showHidden);

        var bsReport =
            //group by products
            from orderItem in bestSellers
            group orderItem by orderItem.ProductId into g
            select new BestSellers
            {
                ProductId = g.Key,
                TotalAmount = g.Sum(x => x.PriceExclTax),
                TotalQuantity = g.Sum(x => x.Quantity),
            };

        bsReport = orderBy switch
        {
            OrderByEnum.OrderByQuantity => bsReport.OrderByDescending(x => x.TotalQuantity),
            OrderByEnum.OrderByTotalAmount => bsReport.OrderByDescending(x => x.TotalAmount),
            _ => throw new ArgumentException("Wrong orderBy parameter", nameof(orderBy)),
        };

        var result = await bsReport.ToPagedListAsync(pageIndex, pageSize);

        var products = _productRepository.Table;
        var productCategories = _productCategoryRepository.Table;
        var categories = _categoryRepositoryTable.Table;
        var productManufacturers = _productManufacturerRepository.Table;
        var manufacturers = _manufacturerRepository.Table;
        var reports = await result.SelectAwait(async r =>
        {
            var product = products.FirstOrDefault(p => p.Id == r.ProductId);
            if (product != null)
            {
                var productCategory = productCategories.FirstOrDefault(pc => pc.ProductId == product.Id);
                var productManufacturer = productManufacturers.FirstOrDefault(pm => pm.ProductId == product.Id);
                if (productCategory != null)
                {
                    var category = categories.FirstOrDefault(c => c.Id == productCategory.CategoryId);
                    if (productManufacturer == null)
                    {
                        return new BestSellers
                        {
                            ProductId = r.ProductId,
                            TotalAmount = r.TotalAmount,
                            TotalQuantity = r.TotalQuantity,
                            ProductName = product.Name,
                            GTIN = product.Gtin,
                            SKU = product.Sku,
                            CategoryName = category?.Name,
                            Manufacturer = ""

                        };
                    }
                    var manufacturer = manufacturers.FirstOrDefault(m => m.Id == productManufacturer.ManufacturerId);
                    return new BestSellers
                    {
                        ProductId = r.ProductId,
                        TotalAmount = r.TotalAmount,
                        TotalQuantity = r.TotalQuantity,
                        ProductName = product.Name,
                        GTIN = product.Gtin,
                        SKU = product.Sku,
                        CategoryName = category?.Name,
                        Manufacturer = manufacturer != null ? manufacturer.Name : null
                    };
                }
                else
                {
                    return new BestSellers
                    {
                        ProductId = r.ProductId,
                        TotalAmount = r.TotalAmount,
                        TotalQuantity = r.TotalQuantity,
                        ProductName = product.Name,
                        GTIN = product.Gtin,
                        SKU = product.Sku,
                        CategoryName = "",
                        Manufacturer = ""
                    };
                }
            }
            else
            {
                return null;
            }
        }).ToListAsync();

        reports = await reports.OrderByDescending(r => r.TotalQuantity).ToListAsync();
        return new PagedList<BestSellers>(reports, pageIndex, pageSize);
    }

    public virtual async Task<IPagedList<SellingProductsReportLine>> SellingProductsReportAsync(
        int categoryId = 0,
        int manufacturerId = 0,
        int storeId = 0,
        int vendorId = 0,
        DateTime? createdFromUtc = null,
        DateTime? createdToUtc = null,
        OrderStatus? os = null,
        PaymentStatus? ps = null,
        ShippingStatus? ss = null,
        int billingStateProvinceId = 0,
        OrderByEnum orderBy = OrderByEnum.OrderByQuantity,
        int pageIndex = 0,
        int pageSize = int.MaxValue,
        bool showHidden = false,
        bool? customerType = null)
    {

        var sellingProducts = SearchOrderItems(categoryId, manufacturerId, storeId, vendorId, createdFromUtc, createdToUtc, os, ps, ss, billingStateProvinceId, showHidden, customerType: customerType);

        //var productIds = sellingProducts.Select(sp => sp.ProductId).ToList();
        //var categoryNamesByProductId = from oi in sellingProducts
        //                               join product in _productRepository.Table on oi.ProductId equals product.Id
        //                               join pc in _productCategoryRepository.Table on product.Id equals pc.ProductId
        //                               join category in _categoryRepositoryTable.Table on pc.CategoryId equals category.Id
        //                               where productIds.Contains(oi.ProductId)
        //                               select new
        //                               {
        //                                   ProductId = oi.ProductId,
        //                                   CategoryName = category.Name
        //                               };
        //var categoryNamesResult = categoryNamesByProductId.ToList();


        var sellProductReport =
            from orderItem in sellingProducts
            join o in _orderRepository.Table on orderItem.OrderId equals o.Id
            join p in _productRepository.Table on orderItem.ProductId equals p.Id
            join pc in _productCategoryRepository.Table on p.Id equals pc.ProductId
            join category in _categoryRepositoryTable.Table on pc.CategoryId equals category.Id
            join pm in _productManufacturerRepository.Table on p.Id equals pm.ProductId
            join manufacturer in _manufacturerRepository.Table on pm.ManufacturerId equals manufacturer.Id
            join customer in _customerRepository.Table on o.CustomerId equals customer.Id
            select new SellingProductsReportLine
            {
                ProductId = orderItem.ProductId,
                Amount = orderItem.PriceExclTax,
                Quantity = orderItem.Quantity,
                OrderNumber = o.CustomOrderNumber,
                ProductName = p.Name,
                Sku = p.Sku,
                GTIN = p.Gtin,
                CategoryName = category.Name,
                Manufacturer = manufacturer.Name,
                CreatedOn = _dateTimeHelper.ConvertToUserTime(o.CreatedOnUtc, TimeZoneInfo.Utc, TimeZoneInfo.Local).ToString(),
                CustomerFullName = customer.Firstname + " " + customer.Lastname,
                Tax = o.TaxRates,
                DiscountAmount = o.OrderDiscount.ToString("0,####"),
                TotalPrice = (orderItem.Quantity * orderItem.PriceExclTax).ToString("0,####"),
                TotalPriceTaxInclude = (orderItem.Quantity * orderItem.PriceInclTax).ToString("0,####"),
                NationalCode = customer.NationalCode,
                NationalId = customer.NationalId,
                Phonenumber = customer.Username
            };

        sellProductReport = orderBy switch
        {
            OrderByEnum.OrderByQuantity => sellProductReport.OrderByDescending(x => x.Quantity),
            OrderByEnum.OrderByTotalAmount => sellProductReport.OrderByDescending(x => x.Amount),
            _ => throw new ArgumentException("Wrong orderBy parameter", nameof(orderBy)),
        };

        var result = await sellProductReport.ToPagedListAsync(pageIndex, pageSize);

        return result;
    }

    /// <summary>
    /// Get best sellers total amount
    /// </summary>
    /// <param name="storeId">Store identifier (orders placed in a specific store); 0 to load all records</param>
    /// <param name="vendorId">Vendor identifier; 0 to load all records</param>
    /// <param name="categoryId">Category identifier; 0 to load all records</param>
    /// <param name="manufacturerId">Manufacturer identifier; 0 to load all records</param>
    /// <param name="createdFromUtc">Order created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Order created date to (UTC); null to load all records</param>
    /// <param name="os">Order status; null to load all records</param>
    /// <param name="ps">Order payment status; null to load all records</param>
    /// <param name="ss">Shipping status; null to load all records</param>
    /// <param name="billingStateProvinceId">Billing stateProvince identifier; 0 to load all records</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<decimal> BestSellersReportTotalAmountAsync(
        int categoryId = 0,
        int manufacturerId = 0,
        int storeId = 0,
        int vendorId = 0,
        DateTime? createdFromUtc = null,
        DateTime? createdToUtc = null,
        OrderStatus? os = null,
        PaymentStatus? ps = null,
        ShippingStatus? ss = null,
        int billingStateProvinceId = 0,
        bool showHidden = false)
    {
        return await SearchOrderItems(categoryId, manufacturerId, storeId, vendorId, createdFromUtc, createdToUtc, os, ps, ss, billingStateProvinceId, showHidden: showHidden)
            .SumAsync(bestseller => bestseller.Quantity * bestseller.PriceExclTax);
    }

    public virtual async Task<decimal> SellingProductsReportTotalAmountAsync(
        int categoryId = 0,
        int manufacturerId = 0,
        int storeId = 0,
        int vendorId = 0,
        DateTime? createdFromUtc = null,
        DateTime? createdToUtc = null,
        OrderStatus? os = null,
        PaymentStatus? ps = null,
        ShippingStatus? ss = null,
        int billingStateProvinceId = 0,
        bool showHidden = false)
    {
        return await SearchOrderItems(categoryId, manufacturerId, storeId, vendorId, createdFromUtc, createdToUtc, os, ps, ss, billingStateProvinceId, showHidden: showHidden)
            .SumAsync(sellingProduct => sellingProduct.Quantity * sellingProduct.PriceExclTax);
    }

    /// <summary>
    /// Gets a list of products (identifiers) purchased by other customers who purchased a specified product
    /// </summary>
    /// <param name="storeId">Store identifier</param>
    /// <param name="productId">Product identifier</param>
    /// <param name="recordsToReturn">Records to return</param>
    /// <param name="visibleIndividuallyOnly">A values indicating whether to load only products marked as "visible individually"; "false" to load all records; "true" to load "visible individually" only</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the products
    /// </returns>
    public virtual async Task<int[]> GetAlsoPurchasedProductsIdsAsync(int storeId, int productId,
        int recordsToReturn = 5, bool visibleIndividuallyOnly = true, bool showHidden = false)
    {
        if (productId == 0)
            throw new ArgumentException("Product ID is not specified");

        //this inner query should retrieve all orders that contains a specified product ID
        var query1 = from orderItem in _orderItemRepository.Table
                     where orderItem.ProductId == productId
                     select orderItem.OrderId;

        var query2 = from orderItem in _orderItemRepository.Table
                     join p in _productRepository.Table on orderItem.ProductId equals p.Id
                     join o in _orderRepository.Table on orderItem.OrderId equals o.Id
                     where query1.Contains(orderItem.OrderId) &&
                     p.Id != productId &&
                     (showHidden || p.Published) &&
                     !o.Deleted &&
                     (storeId == 0 || o.StoreId == storeId) &&
                     !p.Deleted &&
                     (!visibleIndividuallyOnly || p.VisibleIndividually)
                     select new { orderItem, p };

        var query3 = from orderItem_p in query2
                     group orderItem_p by orderItem_p.p.Id into g
                     select new
                     {
                         ProductId = g.Key,
                         ProductsPurchased = g.Sum(x => x.orderItem.Quantity)
                     };
        query3 = query3.OrderByDescending(x => x.ProductsPurchased);

        if (recordsToReturn > 0)
            query3 = query3.Take(recordsToReturn);

        var report = await query3.ToListAsync();

        var ids = new List<int>();
        foreach (var reportLine in report)
            ids.Add(reportLine.ProductId);

        return ids.ToArray();
    }

    /// <summary>
    /// Gets a list of products that were never sold
    /// </summary>
    /// <param name="vendorId">Vendor identifier (filter products by a specific vendor); 0 to load all records</param>
    /// <param name="storeId">Store identifier (filter products by a specific store); 0 to load all records</param>
    /// <param name="categoryId">Category identifier; 0 to load all records</param>
    /// <param name="manufacturerId">Manufacturer identifier; 0 to load all records</param>
    /// <param name="createdFromUtc">Order created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Order created date to (UTC); null to load all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the products
    /// </returns>
    public virtual async Task<IPagedList<Product>> ProductsNeverSoldAsync(int vendorId = 0, int storeId = 0,
        int categoryId = 0, int manufacturerId = 0,
        DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false, bool searchInAvailableProducts = false)
    {
        var simpleProductTypeId = (int)ProductType.SimpleProduct;

        var availableProductsQuery =
            from oi in _orderItemRepository.Table
            join o in _orderRepository.Table on oi.OrderId equals o.Id
            where (!createdFromUtc.HasValue || createdFromUtc.Value <= o.CreatedOnUtc) &&
                  (!createdToUtc.HasValue || createdToUtc.Value >= o.CreatedOnUtc) &&
                  !o.Deleted
            select new { ProductId = oi.ProductId };

        var query =
            from p in _productRepository.Table
            join oi in availableProductsQuery on p.Id equals oi.ProductId
                into p_oi
            from oi in p_oi.DefaultIfEmpty()
            where oi == null &&
                  p.ProductTypeId == simpleProductTypeId &&
                  !p.Deleted &&
                  (vendorId == 0 || p.VendorId == vendorId) &&
                  (showHidden || p.Published)
            select p;

        if (categoryId > 0)
        {
            query = from p in query
                    join pc in _productCategoryRepository.Table on p.Id equals pc.ProductId
                        into p_pc
                    from pc in p_pc.DefaultIfEmpty()
                    where pc.CategoryId == categoryId
                    select p;
        }

        if (manufacturerId > 0)
        {
            query = from p in query
                    join pm in _productManufacturerRepository.Table on p.Id equals pm.ProductId
                        into p_pm
                    from pm in p_pm.DefaultIfEmpty()
                    where pm.ManufacturerId == manufacturerId
                    select p;
        }

        //apply store mapping constraints
        query = await _storeMappingService.ApplyStoreMapping(query, storeId);

        query = query.OrderBy(p => p.Name);

        if (searchInAvailableProducts)
        {
            query = query.Where(p => p.Price > 0 && p.StockQuantity > 0 && !p.DisableBuyButton);
        }

        var products = await query.ToPagedListAsync(pageIndex, pageSize);
        return products;
    }

    /// <summary>
    /// Get profit report
    /// </summary>
    /// <param name="storeId">Store identifier; pass 0 to ignore this parameter</param>
    /// <param name="vendorId">Vendor identifier; pass 0 to ignore this parameter</param>
    /// <param name="productId">Product identifier which was purchased in an order; 0 to load all orders</param>
    /// <param name="warehouseId">Warehouse identifier; pass 0 to ignore this parameter</param>
    /// <param name="orderId">Order identifier; pass 0 to ignore this parameter</param>
    /// <param name="billingStateProvinceId">Billing stateProvince identifier; 0 to load all orders</param>
    /// <param name="paymentMethodSystemName">Payment method system name; null to load all records</param>
    /// <param name="startTimeUtc">Start date</param>
    /// <param name="endTimeUtc">End date</param>
    /// <param name="osIds">Order status identifiers; null to load all records</param>
    /// <param name="psIds">Payment status identifiers; null to load all records</param>
    /// <param name="ssIds">Shipping status identifiers; null to load all records</param>
    /// <param name="billingPhone">Billing phone. Leave empty to load all records.</param>
    /// <param name="billingEmail">Billing email. Leave empty to load all records.</param>
    /// <param name="billingLastName">Billing last name. Leave empty to load all records.</param>
    /// <param name="orderNotes">Search in order notes. Leave empty to load all records.</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<decimal> ProfitReportAsync(int storeId = 0, int vendorId = 0, int productId = 0,
        int warehouseId = 0, int billingStateProvinceId = 0,
        int billingCityId = 0,
        int billingCategoryId = 0,
        int billingManufacturerId = 0,
        int orderId = 0, string paymentMethodSystemName = null,
        List<int> osIds = null, List<int> psIds = null, List<int> ssIds = null,
        DateTime? startTimeUtc = null, DateTime? endTimeUtc = null,
        string billingPhone = null, string billingEmail = null, string billingLastName = "", string orderNotes = null)
    {
        var dontSearchPhone = string.IsNullOrEmpty(billingPhone);
        var dontSearchEmail = string.IsNullOrEmpty(billingEmail);
        var dontSearchLastName = string.IsNullOrEmpty(billingLastName);
        var dontSearchOrderNotes = string.IsNullOrEmpty(orderNotes);
        var dontSearchPaymentMethods = string.IsNullOrEmpty(paymentMethodSystemName);

        var orders = _orderRepository.Table;
        if (osIds != null && osIds.Any())
            orders = orders.Where(o => osIds.Contains(o.OrderStatusId));
        if (psIds != null && psIds.Any())
            orders = orders.Where(o => psIds.Contains(o.PaymentStatusId));
        if (ssIds != null && ssIds.Any())
            orders = orders.Where(o => ssIds.Contains(o.ShippingStatusId));

        var manageStockInventoryMethodId = (int)ManageInventoryMethod.ManageStock;

        var query = from orderItem in _orderItemRepository.Table
                    join o in orders on orderItem.OrderId equals o.Id
                    join p in _productRepository.Table on orderItem.ProductId equals p.Id
                    join oba in _addressRepository.Table on o.BillingAddressId equals oba.Id
                    where (storeId == 0 || storeId == o.StoreId) &&
                          (orderId == 0 || orderId == o.Id) &&
                          (billingStateProvinceId == 0 || (oba.StateProvinceId == billingStateProvinceId)) &&
                          (billingCityId == 0 || (oba.CityId == billingCityId)) &&
                          (dontSearchPaymentMethods || paymentMethodSystemName == o.PaymentMethodSystemName) &&
                          (!startTimeUtc.HasValue || startTimeUtc.Value <= o.CreatedOnUtc) &&
                          (!endTimeUtc.HasValue || endTimeUtc.Value >= o.CreatedOnUtc) &&
                          !o.Deleted &&
                          (vendorId == 0 || p.VendorId == vendorId) &&
                          (productId == 0 || orderItem.ProductId == productId) &&
                          (warehouseId == 0 ||
                              //"Use multiple warehouses" enabled
                              //we search in each warehouse
                              p.ManageInventoryMethodId == manageStockInventoryMethodId &&
                              p.UseMultipleWarehouses &&
                              _productWarehouseInventoryRepository.Table.Any(pwi =>
                                  pwi.ProductId == orderItem.ProductId && pwi.WarehouseId == warehouseId)
                              ||
                              //"Use multiple warehouses" disabled
                              //we use standard "warehouse" property
                              (p.ManageInventoryMethodId != manageStockInventoryMethodId ||
                               !p.UseMultipleWarehouses) &&
                              p.WarehouseId == warehouseId) &&
                          //we do not ignore deleted products when calculating order reports
                          //(!p.Deleted)
                          (dontSearchPhone || (!string.IsNullOrEmpty(oba.PhoneNumber) &&
                                               oba.PhoneNumber.Contains(billingPhone))) &&
                          (dontSearchEmail || (!string.IsNullOrEmpty(oba.Email) && oba.Email.Contains(billingEmail))) &&
                          (dontSearchLastName ||
                           (!string.IsNullOrEmpty(oba.LastName) && oba.LastName.Contains(billingLastName))) &&
                          (dontSearchOrderNotes || _orderNoteRepository.Table.Any(oNote =>
                               oNote.OrderId == o.Id && oNote.Note.Contains(orderNotes)))
                    select orderItem;

        if (billingCategoryId > 0)
        {
            query = from p in query
                    join orderItem in _orderItemRepository.Table on p.Id equals orderItem.OrderId
                    join productCategory in _categoryRepository.Table on orderItem.ProductId equals productCategory.ProductId
                    where productCategory.CategoryId == billingCategoryId
                    select p;
        }

        if (billingManufacturerId > 0)
        {
            query = from p in query
                    join orderItem in _orderItemRepository.Table on p.Id equals orderItem.OrderId
                    join productManufacturer in _productManufacturerRepository.Table on orderItem.ProductId equals productManufacturer.ProductId
                    where productManufacturer.ManufacturerId == billingManufacturerId
                    select p;
        }

        var productCost = Convert.ToDecimal(await query.SumAsync(orderItem => (decimal?)orderItem.OriginalProductCost * orderItem.Quantity));

        var reportSummary = await GetOrderAverageReportLineAsync(
            storeId,
            vendorId,
            productId,
            warehouseId,
            billingStateProvinceId,
            billingCityId,
            billingCategoryId,
            billingManufacturerId,
            orderId,
            paymentMethodSystemName,
            osIds,
            psIds,
            ssIds,
            startTimeUtc,
            endTimeUtc,
            billingPhone,
            billingEmail,
            billingLastName,
            orderNotes);

        var profit = reportSummary.SumOrders
                     - reportSummary.SumShippingExclTax
                     - reportSummary.OrderPaymentFeeExclTaxSum
                     - reportSummary.SumTax
                     - reportSummary.SumRefundedAmount
                     - productCost;
        return profit;
    }

    #endregion
}