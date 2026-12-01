using Domain.Entities.Customers;
using Domain.Entities.Orders.Enums;
using Domain.Entities.Payments.Enums;
using Domain.Entities.Shipping.Enums;
using Domain.ReportLine.Customers;
using SharedKernel;
using SharedKernel.Enums;

namespace Application.Customers.Interfaces;

/// <summary>
/// Customer report service interface
/// </summary>
public partial interface ICustomerReportService
{
    /// <summary>
    /// Get best customers
    /// </summary>
    /// <param name="createdFromUtc">Order created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Order created date to (UTC); null to load all records</param>
    /// <param name="os">Order status; null to load all records</param>
    /// <param name="ps">Order payment status; null to load all records</param>
    /// <param name="ss">Order shipment status; null to load all records</param>
    /// <param name="orderBy">1 - order by order total, 2 - order by number of orders</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the report
    /// </returns>
    Task<IPagedList<BestCustomerReportLine>> GetBestCustomersReportAsync(DateTime? createdFromUtc,
        DateTime? createdToUtc, OrderStatus? os, PaymentStatus? ps, ShippingStatus? ss, OrderByEnum orderBy,
        int pageIndex = 0, int pageSize = 214748364, int? billingCityId = 0, int? billingProvinceId = 0);

    /// <summary>
    /// Gets a report of customers registered in the last days
    /// </summary>
    /// <param name="days">Customers registered in the last days</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the number of registered customers
    /// </returns>
    Task<int> GetRegisteredCustomersReportAsync(int days);

    /// <summary>
    /// Gets a report of customers registered in the last days
    /// </summary>
    /// <param name="days">Customers registered in the last days</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the number of registered customers
    /// </returns>
    Task<IPagedList<Customer>> GetCustomersWithNoOrder(DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        string email = null, string username = null, int pageIndex = 0, int pageSize = int.MaxValue);
}