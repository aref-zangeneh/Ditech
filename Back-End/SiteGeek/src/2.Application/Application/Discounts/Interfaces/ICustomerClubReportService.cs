using Domain.Entities.Discounts.Enums;
using Domain.ReportLine.Customers;
using Domain.ReportLine.Discounts;

namespace Application.Discounts.Interfaces;

/// <summary>
/// CustomerClub service interface
/// </summary>
public partial interface ICustomerClubReportService
{
    /// <summary>
    /// Gets customer club items by brand report.
    /// </summary>
    /// <param name="manufacturerId">Manufacturer identifier</param>
    /// <param name="createdFromUtc">Start date to filter the report; null to ignore</param>
    /// <param name="createdToUtc">End date to filter the report; null to ignore</param>
    /// <param name="warehouseId">Array of warehouse identifiers</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the manufacturer customer club report line
    /// </returns>
    Task<ManufacturerCustomerClubReportLine> GetCustomerClubItemsByBrandReport(int manufacturerId,
        DateTime? createdFromUtc,
        DateTime? createdToUtc,
        int[] warehouseId,
        int pageIndex = 0,
        int pageSize = 214748364);

    /// <summary>
    /// Gets the customer club reports.
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <param name="manufacturerId">Manufacturer identifier</param>
    /// <param name="customerClubReportFilteringType">Filtering type for customer club report</param>
    /// <param name="warehouseId">Warehouse identifier</param>
    /// <param name="levelId">Customer level identifier</param>
    /// <param name="dateFrom">Start date for report</param>
    /// <param name="dateTo">End date for report</param>
    /// <param name="pagesize">Page size</param>
    /// <param name="pageindex">Page index</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of customer club report lines
    /// </returns>
    Task<IList<CustomerClubReportLine>> GetCustomerClubReportsAsync(int? categoryId,
        int? manufacturerId,
        CustomerClubReportFilteringType customerClubReportFilteringType,
        int warehouseId,
        int levelId,
        DateTime? dateFrom = null,
        DateTime? dateTo = null,
        int? pagesize = Int32.MaxValue,
        int? pageindex = 0);

    /// <summary>
    /// Gets customers in customer club reports for Excel export.
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <param name="manufacturerId">Manufacturer identifier</param>
    /// <param name="customerClubReportFilteringType">Filtering type for customer club report</param>
    /// <param name="warehouseId">Warehouse identifier</param>
    /// <param name="levelId">Customer level identifier</param>
    /// <param name="dateFrom">Start date for report</param>
    /// <param name="dateTo">End date for report</param>
    /// <param name="pagesize">Page size</param>
    /// <param name="pageindex">Page index</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of customers for Excel report
    /// </returns>
    Task<IList<CustomerClubReportLine.CustomerClubExcelReportLine>> GetCustomersInCustomerClubReportsForExcelAsync(int? categoryId,
        int? manufacturerId,
        CustomerClubReportFilteringType customerClubReportFilteringType,
        int warehouseId,
        int levelId,
        DateTime? dateFrom = null,
        DateTime? dateTo = null,
        int? pagesize = Int32.MaxValue,
        int? pageindex = 0);

    /// <summary>
    /// Gets customer club reports for Excel export.
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <param name="manufacturerId">Manufacturer identifier</param>
    /// <param name="customerClubReportFilteringType">Filtering type for customer club report</param>
    /// <param name="warehouseId">Warehouse identifier</param>
    /// <param name="levelId">Customer level identifier</param>
    /// <param name="dateFrom">Start date for report</param>
    /// <param name="dateTo">End date for report</param>
    /// <param name="pagesize">Page size</param>
    /// <param name="pageindex">Page index</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the list of customer club reports for Excel export
    /// </returns>
    Task<IList<CustomerClubReportLine.CustomerClubExcelReportLine>> GetCustomerClubReportsForExcelAsync(int? categoryId,
        int? manufacturerId,
        CustomerClubReportFilteringType customerClubReportFilteringType,
        int warehouseId,
        int levelId,
        DateTime? dateFrom = null,
        DateTime? dateTo = null,
        int? pagesize = int.MaxValue,
        int? pageindex = 0);
}