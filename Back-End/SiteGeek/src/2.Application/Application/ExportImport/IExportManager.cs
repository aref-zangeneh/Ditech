using Application.ExportImport.ExcelItems;
using Domain.Entities.Catalog;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Messages;
using Domain.Entities.Orders;
using Domain.ReportLine.Customers;
using Domain.ReportLine.Orders;

namespace Application.ExportImport;

/// <summary>
/// Export manager interface
/// </summary>
public partial interface IExportManager
{
    /// <summary>
    /// Export manufacturer list to XML
    /// </summary>
    /// <param name="manufacturers">Manufacturers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result in XML format
    /// </returns>
    Task<string> ExportManufacturersToXmlAsync(IList<Manufacturer> manufacturers);

    /// <summary>
    /// Export manufacturers to XLSX
    /// </summary>
    /// <param name="manufacturers">Manufactures</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<byte[]> ExportManufacturersToXlsxAsync(IEnumerable<Manufacturer> manufacturers);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="products"></param>
    /// <returns></returns>
    Task<byte[]> ExportProductsPriceToXlsxAsync(IEnumerable<Product> products);

    /// <summary>
    /// Export category list to XML
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result in XML format
    /// </returns>
    Task<string> ExportCategoriesToXmlAsync();

    /// <summary>
    /// Export categories to XLSX
    /// </summary>
    /// <param name="categories">Categories</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<byte[]> ExportCategoriesToXlsxAsync(IList<Category> categories);

    /// <summary>
    /// Export product list to XML
    /// </summary>
    /// <param name="products">Products</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result in XML format
    /// </returns>
    Task<string> ExportProductsToXmlAsync(IList<Product> products);

    /// <summary>
    /// Exports festival items to XLSX
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    Task<byte[]> ExportFestivalItemsPriceToXlsxAsync(IEnumerable<FestivalExcelItem> items);

    /// <summary>
    /// Export products to XLSX
    /// </summary>
    /// <param name="products">Products</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<byte[]> ExportProductsToXlsxAsync(IEnumerable<Product> products);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="products"></param>
    /// <returns></returns>
    Task<byte[]> ExportSkusPriceToXlsxAsync(IEnumerable<FestivalExcelSku> products);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="products"></param>
    /// <returns></returns>
    Task<byte[]> ExportProductFestivalPriceToXlsxAsync(IEnumerable<FestivalExcelProduct> products);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="products"></param>
    /// <returns></returns>

    Task<byte[]> ExportZoneToXlsxAsync(IEnumerable<Zone> products);

    /// <summary>
    /// Export order list to XML
    /// </summary>
    /// <param name="orders">Orders</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result in XML format
    /// </returns>
    Task<string> ExportOrdersToXmlAsync(IList<Order> orders);

    /// <summary>
    /// Export orders to XLSX
    /// </summary>
    /// <param name="orders">Orders</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<byte[]> ExportOrdersToXlsxAsync(IList<Order> orders);

    /// <summary>
    /// Export customer list to XLSX
    /// </summary>
    /// <param name="customers">Customers</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<byte[]> ExportCustomersToXlsxAsync(IList<Customer> customers);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="salesSummaryReportLines"></param>
    /// <returns></returns>
    Task<byte[]> ExportSalesSummaryToXlsxAsync(IList<SalesSummaryReportLine> salesSummaryReportLines);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sellingProductsReportLines"></param>
    /// <returns></returns>
    Task<byte[]> ExportSellingProductToXlsxAsync(IList<SellingProductsReportLine> sellingProductsReportLines);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="customers"></param>
    /// <returns></returns>
    Task<byte[]> ExportCustomersListToXlsxAsync(IList<Customer> customers);

    /// <summary>
    /// Export customer list to XML
    /// </summary>
    /// <param name="customers">Customers</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result in XML format
    /// </returns>
    Task<string> ExportCustomersToXmlAsync(IList<Customer> customers);

    /// <summary>
    /// Export newsletter subscribers to TXT
    /// </summary>
    /// <param name="subscriptions">Subscriptions</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result in TXT (string) format
    /// </returns>
    Task<string> ExportNewsletterSubscribersToTxtAsync(IList<NewsLetterSubscription> subscriptions);

    /// <summary>
    /// Export states to TXT
    /// </summary>
    /// <param name="states">States</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result in TXT (string) format
    /// </returns>
    Task<string> ExportStatesToTxtAsync(IList<City> states);

    /// <summary>
    /// Export customer info (GDPR request) to XLSX 
    /// </summary>
    /// <param name="customer">Customer</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the customer GDPR info
    /// </returns>
    Task<byte[]> ExportCustomerGdprInfoToXlsxAsync(Customer customer, int storeId);

    /// <summary>
    /// Export BestSellers into an Excel file
    /// </summary>
    /// <param name="bestSellerReportLines"></param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// This task will result best sellers store items to be imported into an excel file
    /// </returns>
    Task<byte[]> ExportBestSellersToXlsxAsync(IEnumerable<BestSellers> bestSellerReportLines);

    /// <summary>
    /// Export best customers by number of orders into an Excel file
    /// </summary>
    /// <param name="bestCustomerReportLines"></param>
    /// <returns></returns>
    Task<byte[]> ExportBestCusotmersByNumberOfOrdersToXlsxAsync(IEnumerable<BestCustomerReportLine> bestCustomerReportLines);

    /// <summary>
    /// Export customers in customer club report into an Excel file
    /// </summary>
    /// <param name="customerClubReportLines"></param>
    /// <returns>this task will result customers in customer club report to be exported into an excel file</returns>
    Task<byte[]> ExportCustomersInCustomerClubReportToXlsxAsync(IList<CustomerClubReportLine.CustomerClubExcelReportLine> customerClubReportLines);

    /// <summary>
    /// Export customer club report into an Excel file
    /// </summary>
    /// <param name="customerClubReportLines"></param>
    /// <returns>this task will result customer club report to be exported into an excel file</returns>
    Task<byte[]> ExportCustomerClubReportToXlsxAsync(IList<CustomerClubReportLine.CustomerClubExcelReportLine> customerClubReportLines);
}