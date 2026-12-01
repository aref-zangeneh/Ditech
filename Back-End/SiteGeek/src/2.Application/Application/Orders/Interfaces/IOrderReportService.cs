using Application.ExportImport.ExcelItems;
using Domain.Entities.Catalog;
using Domain.Entities.Orders.Enums;
using Domain.Entities.Payments.Enums;
using Domain.Entities.Shipping.Enums;
using Domain.ReportLine.Orders;
using SharedKernel;
using SharedKernel.Enums;

namespace Application.Orders.Interfaces;

/// <summary>
/// Order report service interface
/// </summary>
public partial interface IOrderReportService
{
    /// <summary>
    /// Get "order by stateProvince" report
    /// </summary>
    /// <param name="storeId">Store identifier; 0 to load all records</param>
    /// <param name="os">Order status</param>
    /// <param name="ps">Payment status</param>
    /// <param name="ss">Shipping status</param>
    /// <param name="startTimeUtc">Start date</param>
    /// <param name="endTimeUtc">End date</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    Task<IList<OrderByStateProvinceReportLine>> GetStateProvinceReportAsync(int storeId = 0, OrderStatus? os = null,
        PaymentStatus? ps = null, ShippingStatus? ss = null,
        DateTime? startTimeUtc = null, DateTime? endTimeUtc = null);

    /// <summary>
    /// Retrieves an order average report based on various filtering parameters such as store, vendor, product, customer billing details, and date range.
    /// </summary>
    /// <param name="storeId">Store identifier; set to 0 to include all stores.</param>
    /// <param name="vendorId">Vendor identifier; set to 0 to include all vendors.</param>
    /// <param name="productId">Product identifier which was purchased in an order; set to 0 to include all products.</param>
    /// <param name="warehouseId">Warehouse identifier; set to 0 to include all warehouses.</param>
    /// <param name="billingStateProvinceId">Billing state/province identifier; set to 0 to include all regions.</param>
    /// <param name="billingCityId">Billing city identifier; set to 0 to include all cities.</param>
    /// <param name="billingCategoryId">Billing category identifier; set to 0 to include all categories.</param>
    /// <param name="billingManufacturerId">Billing manufacturer identifier; set to 0 to include all manufacturers.</param>
    /// <param name="orderId">Order identifier; set to 0 to ignore this filter.</param>
    /// <param name="paymentMethodSystemName">Payment method system name; set to null to include all payment methods.</param>
    /// <param name="osIds">List of order status identifiers; set to null to include all statuses.</param>
    /// <param name="psIds">List of payment status identifiers; set to null to include all statuses.</param>
    /// <param name="ssIds">List of shipping status identifiers; set to null to include all statuses.</param>
    /// <param name="startTimeUtc">Start date of the report (UTC); set to null to include all dates.</param>
    /// <param name="endTimeUtc">End date of the report (UTC); set to null to include all dates.</param>
    /// <param name="billingPhone">Billing phone number; leave null or empty to include all.</param>
    /// <param name="billingEmail">Billing email address; leave null or empty to include all.</param>
    /// <param name="billingLastName">Billing last name; leave empty to include all.</param>
    /// <param name="orderNotes">Search keyword in order notes; leave empty to include all.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.  
    /// The task result contains the average order statistics.
    /// </returns>
    Task<OrderAverageReportLine> GetOrderAverageReportLineAsync(int storeId = 0, int vendorId = 0, int productId = 0,
        int warehouseId = 0, int billingStateProvinceId = 0,
        int billingCityId = 0,
        int billingCategoryId = 0,
        int billingManufacturerId = 0,
        int orderId = 0, string paymentMethodSystemName = null,
        List<int> osIds = null, List<int> psIds = null, List<int> ssIds = null,
        DateTime? startTimeUtc = null, DateTime? endTimeUtc = null,
        string billingPhone = null, string billingEmail = null, string billingLastName = "", string orderNotes = null);

    /// <summary>
    /// Get order average report
    /// </summary>
    /// <param name="storeId">Store identifier</param>
    /// <param name="os">Order status</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    Task<OrderAverageReportLineSummary> OrderAverageReportAsync(int storeId, OrderStatus os);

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
    Task<IPagedList<SalesSummaryReportLine>> SalesSummaryReportAsync(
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
        int pageSize = int.MaxValue);

    /// <summary>
    /// Get bestsellers report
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
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="showHidden">A value indicating whether to show hidden records</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    Task<IPagedList<BestsellersReportLine>> BestSellersReportAsync(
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
        bool showHidden = false);

    /// <summary>
    /// Retrieves a paginated list of selling products based on filtering criteria such as category, manufacturer, store, vendor, date range, order/payment/shipping statuses, and billing region.
    /// </summary>
    /// <param name="categoryId">Category identifier; set to 0 to include all categories.</param>
    /// <param name="manufacturerId">Manufacturer identifier; set to 0 to include all manufacturers.</param>
    /// <param name="storeId">Store identifier; set to 0 to include all stores.</param>
    /// <param name="vendorId">Vendor identifier; set to 0 to include all vendors.</param>
    /// <param name="createdFromUtc">Start date (UTC) for order creation; set to null to include all dates.</param>
    /// <param name="createdToUtc">End date (UTC) for order creation; set to null to include all dates.</param>
    /// <param name="os">Order status; set to null to include all statuses.</param>
    /// <param name="ps">Payment status; set to null to include all statuses.</param>
    /// <param name="ss">Shipping status; set to null to include all statuses.</param>
    /// <param name="billingStateProvinceId">Billing state/province identifier; set to 0 to include all regions.</param>
    /// <param name="orderBy">Specifies the order criteria: by quantity or total amount.</param>
    /// <param name="pageIndex">Page index of the results to return.</param>
    /// <param name="pageSize">Number of records per page.</param>
    /// <param name="showHidden">Indicates whether to include hidden products in the results.</param>
    /// <param name="customerType">Filter by customer type (true/false); null to include all types.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.  
    /// The task result contains a paginated list of selling product report lines.
    /// </returns>
    Task<IPagedList<SellingProductsReportLine>> SellingProductsReportAsync(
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
        bool? customerType = null);

    /// <summary>
    /// Get a total amount of bestsellers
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
    Task<decimal> BestSellersReportTotalAmountAsync(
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
        bool showHidden = false);

    /// <summary>
    /// Calculates the total sales amount for products based on specified filters such as category, manufacturer, store, vendor, order dates, and statuses.
    /// </summary>
    /// <param name="categoryId">Category identifier; set to 0 to include all categories.</param>
    /// <param name="manufacturerId">Manufacturer identifier; set to 0 to include all manufacturers.</param>
    /// <param name="storeId">Store identifier; set to 0 to include all stores.</param>
    /// <param name="vendorId">Vendor identifier; set to 0 to include all vendors.</param>
    /// <param name="createdFromUtc">Filter start date (UTC) for order creation; set to null to include all dates.</param>
    /// <param name="createdToUtc">Filter end date (UTC) for order creation; set to null to include all dates.</param>
    /// <param name="os">Order status; set to null to include all statuses.</param>
    /// <param name="ps">Payment status; set to null to include all statuses.</param>
    /// <param name="ss">Shipping status; set to null to include all statuses.</param>
    /// <param name="billingStateProvinceId">Billing state/province identifier; set to 0 to include all regions.</param>
    /// <param name="showHidden">Indicates whether to include hidden records.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.  
    /// The task result contains the total sales amount of the filtered selling products.
    /// </returns>
    Task<decimal> SellingProductsReportTotalAmountAsync(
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
        bool showHidden = false);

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
    Task<int[]> GetAlsoPurchasedProductsIdsAsync(int storeId, int productId,
        int recordsToReturn = 5, bool visibleIndividuallyOnly = true, bool showHidden = false);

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
    /// <param name="searchInAvailableProducts"></param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the products
    /// </returns>
    Task<IPagedList<Product>> ProductsNeverSoldAsync(int vendorId = 0, int storeId = 0,
        int categoryId = 0, int manufacturerId = 0,
        DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        int pageIndex = 0, int pageSize = int.MaxValue, bool showHidden = false, bool searchInAvailableProducts = false);

    /// <summary>
    /// Retrieves the total profit based on the specified filters such as store, vendor, product, order, billing details, and time range.
    /// </summary>
    /// <param name="storeId">Store identifier; set to 0 to include all stores.</param>
    /// <param name="vendorId">Vendor identifier; set to 0 to include all vendors.</param>
    /// <param name="productId">Product identifier involved in orders; set to 0 to include all products.</param>
    /// <param name="warehouseId">Warehouse identifier; set to 0 to include all warehouses.</param>
    /// <param name="billingStateProvinceId">Billing state/province identifier; set to 0 to include all regions.</param>
    /// <param name="billingCityId">Billing city identifier; set to 0 to include all cities.</param>
    /// <param name="billingCategoryId">Billing category identifier; set to 0 to include all categories.</param>
    /// <param name="billingManufacturerId">Billing manufacturer identifier; set to 0 to include all manufacturers.</param>
    /// <param name="orderId">Specific order identifier to filter; set to 0 to include all orders.</param>
    /// <param name="paymentMethodSystemName">Payment method system name; set to null to include all methods.</param>
    /// <param name="osIds">List of order status identifiers; set to null to include all statuses.</param>
    /// <param name="psIds">List of payment status identifiers; set to null to include all statuses.</param>
    /// <param name="ssIds">List of shipping status identifiers; set to null to include all statuses.</param>
    /// <param name="startTimeUtc">Start date of the filter range (UTC); set to null to ignore.</param>
    /// <param name="endTimeUtc">End date of the filter range (UTC); set to null to ignore.</param>
    /// <param name="billingPhone">Billing phone to filter orders; leave null or empty to ignore.</param>
    /// <param name="billingEmail">Billing email to filter orders; leave null or empty to ignore.</param>
    /// <param name="billingLastName">Billing last name to filter orders; leave null or empty to ignore.</param>
    /// <param name="orderNotes">Keyword to search within order notes; leave null or empty to ignore.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.  
    /// The task result contains the calculated total profit based on the filters provided.
    /// </returns>
    Task<decimal> ProfitReportAsync(int storeId = 0, int vendorId = 0, int productId = 0,
        int warehouseId = 0, int billingStateProvinceId = 0,
        int billingCityId = 0,
        int billingCategoryId = 0,
        int billingManufacturerId = 0,
        int orderId = 0, string paymentMethodSystemName = null,
        List<int> osIds = null, List<int> psIds = null, List<int> ssIds = null,
        DateTime? startTimeUtc = null, DateTime? endTimeUtc = null,
        string billingPhone = null, string billingEmail = null, string billingLastName = "", string orderNotes = null);

    /// <summary>
    /// Retrieves a paged list of best-selling products for export to Excel, based on the specified filters.
    /// </summary>
    /// <param name="categoryId">Category identifier to filter results; set to 0 to include all categories.</param>
    /// <param name="manufacturerId">Manufacturer identifier to filter results; set to 0 to include all manufacturers.</param>
    /// <param name="storeId">Store identifier to filter results; set to 0 to include all stores.</param>
    /// <param name="vendorId">Vendor identifier to filter results; set to 0 to include all vendors.</param>
    /// <param name="createdFromUtc">The start date (UTC) for filtering orders; set to null to ignore.</param>
    /// <param name="createdToUtc">The end date (UTC) for filtering orders; set to null to ignore.</param>
    /// <param name="os">Order status to filter results; set to null to include all statuses.</param>
    /// <param name="ps">Payment status to filter results; set to null to include all statuses.</param>
    /// <param name="ss">Shipping status to filter results; set to null to include all statuses.</param>
    /// <param name="billingStateProvinceId">Billing state/province identifier to filter results; set to 0 to include all.</param>
    /// <param name="orderBy">Specifies how to order results: by quantity or total amount.</param>
    /// <param name="pageIndex">Index of the page to return.</param>
    /// <param name="pageSize">Number of records per page.</param>
    /// <param name="showHidden">Indicates whether to include hidden records in the results.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains a paged list of bestsellers for export to Excel.
    /// </returns>
    Task<IPagedList<BestSellers>> BestSellersExcelReportAsync(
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
            bool showHidden = false);
}