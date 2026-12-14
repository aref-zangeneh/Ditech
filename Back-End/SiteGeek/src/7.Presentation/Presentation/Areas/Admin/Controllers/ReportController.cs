using Application.Configuration;
using Application.Customers.Interfaces;
using Application.ExportImport;
using Application.Helpers;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Orders.Interfaces;
using Application.Security;
using Domain;
using Domain.Entities.Customers;
using Domain.Entities.Orders.Enums;
using Domain.Entities.Payments.Enums;
using Framework.Controllers;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.Customers;
using Presentation.Areas.Admin.Models.Reports;
using SharedKernel;
using SharedKernel.Enums;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class ReportController : BaseAdminController
    {
        #region Fields

        private readonly IPermissionService _permissionService;
        private readonly IReportModelFactory _reportModelFactory;
        private readonly INotificationService _notificationService;
        private readonly IExportManager _exportManager;
        private readonly IOrderReportService _orderReportService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IWorkContext _workContext;
        private readonly ICustomerModelFactory _customerModelFactory;
        private readonly ICustomerReportService _customerReportService;
        private readonly ISettingService _settingService;
        private readonly ILocalizationService _localizationService;
        private readonly ILogger _logger;
        private readonly ICustomerService _customerService;

        #endregion

        #region Ctor

        public ReportController(
            IPermissionService permissionService,
            IReportModelFactory reportModelFactory,
            INotificationService notificationService,
            IExportManager exportManager,
            IOrderReportService orderReportService,
            IDateTimeHelper dateTimeHelper,
            IWorkContext workContext,
            ICustomerModelFactory customerModelFactory,
            ICustomerReportService customerReportService,
            ISettingService settingService,
            ILocalizationService localizationService,
            ILogger logger,
            ICustomerService customerService)
        {
            _permissionService = permissionService;
            _reportModelFactory = reportModelFactory;
            _notificationService = notificationService;
            _exportManager = exportManager;
            _orderReportService = orderReportService;
            _dateTimeHelper = dateTimeHelper;
            _workContext = workContext;
            _customerModelFactory = customerModelFactory;
            _customerReportService = customerReportService;
            _settingService = settingService;
            _localizationService = localizationService;
            _logger = logger;
            _customerService = customerService;
        }

        #endregion

        #region Methods

        #region Sales summary

        public virtual async Task<IActionResult> SalesSummary()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareSalesSummarySearchModelAsync(new SalesSummarySearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SalesSummaryList(SalesSummarySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareSalesSummaryListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost, ActionName("ExportExcel")]
        [FormValueRequired("exportexcel-all")]
        public virtual async Task<IActionResult> ExportExcelAll(SalesSummarySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var orderStatus = searchModel.OrderStatusId > 0 ? (OrderStatus?)searchModel.OrderStatusId : null;
            var paymentStatus = searchModel.PaymentStatusId > 0 ? (PaymentStatus?)searchModel.PaymentStatusId : null;
            var startDateValue = !searchModel.StartDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());
            var endDateValue = !searchModel.EndDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            //get sales summary
            var salesSummary = await _orderReportService.SalesSummaryReportAsync(
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                os: orderStatus,
                ps: paymentStatus,
                billingStateProvinceId: searchModel.BillingStateProvinceId,
                groupBy: (GroupByOptions)searchModel.SearchGroupId,
                categoryId: searchModel.CategoryId,
                productId: searchModel.ProductId,
                manufacturerId: searchModel.ManufacturerId,
                storeId: searchModel.StoreId);//,
                                              //pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);

            try
            {
                var bytes = await _exportManager.ExportSalesSummaryToXlsxAsync(salesSummary);
                return File(bytes, MimeTypes.TextXlsx, "SalesSummarys.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("SalesSummaryList");
            }
        }


        [HttpPost, ActionName("ExportAllBestSellersToExcel")]
        public virtual async Task<IActionResult> ExportAllBestSellersToExcel(BestsellerSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var orderStatus = searchModel.OrderStatusId > 0 ? (OrderStatus?)searchModel.OrderStatusId : null;
            var paymentStatus = searchModel.PaymentStatusId > 0 ? (PaymentStatus?)searchModel.PaymentStatusId : null;

            if (await _workContext.GetCurrentVendorAsync() != null)
                searchModel.VendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            var startDateValue = !searchModel.StartDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());
            var endDateValue = !searchModel.EndDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            //get order items best sellers
            var orderItems = await _orderReportService.BestSellersExcelReportAsync(showHidden: true,
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                os: orderStatus,
                ps: paymentStatus,
                billingStateProvinceId: searchModel.BillingStateProvinceId,
                orderBy: OrderByEnum.OrderByTotalAmount,
                vendorId: searchModel.VendorId,
                categoryId: searchModel.CategoryId,
                manufacturerId: searchModel.ManufacturerId,
                storeId: searchModel.StoreId);
            //pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize);
            var bestSellersReportLines = orderItems.ToList();

            try
            {
                var bytes = await _exportManager.ExportBestSellersToXlsxAsync(bestSellersReportLines);
                return File(bytes, MimeTypes.TextXlsx, "BestSellers.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("BestsellersList");
            }
        }


        [HttpPost, ActionName("ExportSellingProductExcelAll")]
        [FormValueRequired("exportsellingproductexcel-all")]
        public virtual async Task<IActionResult> ExportSellingProductExcel(SellingProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            var orderStatus = searchModel.OrderStatusId > 0 ? (OrderStatus?)searchModel.OrderStatusId : null;
            var paymentStatus = searchModel.PaymentStatusId > 0 ? (PaymentStatus?)searchModel.PaymentStatusId : null;
            if (await _workContext.GetCurrentVendorAsync() != null)
                searchModel.VendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            var startDateValue = !searchModel.StartDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());
            var endDateValue = !searchModel.EndDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            //get selling products item-based
            var sellingProducts = await _orderReportService.SellingProductsReportAsync(showHidden: true,
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                os: orderStatus,
                ps: paymentStatus,
                billingStateProvinceId: searchModel.BillingStateProvinceId,
                orderBy: OrderByEnum.OrderByTotalAmount,
                vendorId: searchModel.VendorId,
                categoryId: searchModel.CategoryId,
                manufacturerId: searchModel.ManufacturerId,
                storeId: searchModel.StoreId,
                customerType: searchModel.CustomerTypeId);
            try
            {
                var bytes = await _exportManager.ExportSellingProductToXlsxAsync(sellingProducts);
                return File(bytes, MimeTypes.TextXlsx, "SellingProducts.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("SellingProducts");
            }
        }

        [HttpPost, ActionName("ExportExcelBestCustomersByNumberOfOrders")]
        public virtual async Task<IActionResult> ExportExcelBestCustomersByNumberOfOrders(CustomerReportsSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var orderStatus = searchModel.BestCustomersByNumberOfOrders.OrderStatusId > 0 ? (OrderStatus?)searchModel.BestCustomersByNumberOfOrders.OrderStatusId : null;
            var paymentStatus = searchModel.BestCustomersByNumberOfOrders.PaymentStatusId > 0 ? (PaymentStatus?)searchModel.BestCustomersByNumberOfOrders.PaymentStatusId : null;
            var startDateValue = !searchModel.BestCustomersByNumberOfOrders.StartDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.BestCustomersByNumberOfOrders.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());
            var endDateValue = !searchModel.BestCustomersByNumberOfOrders.EndDate.HasValue ? null
                : (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.BestCustomersByNumberOfOrders.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            // ADD SETTING HERE TO CHECK THE DATE MONTHS LIMIT
            var dateLimitSetting = await _settingService.GetSettingAsync("excelbestcustomersbynumberoforders.datemonthlimit");
            var limitMonths = int.TryParse(dateLimitSetting?.Value, out var parsedMonths) && parsedMonths > 0 ? parsedMonths : 12;
            if (startDateValue == null && endDateValue == null)
            {
                startDateValue = DateTime.UtcNow.AddMonths(-limitMonths);
                endDateValue = DateTime.UtcNow;
            }
            else if (startDateValue == null)
            {
                var endDate = endDateValue.Value;
                startDateValue = endDate.AddMonths(-limitMonths);
            }
            else if (endDateValue == null)
            {
                var startDate = startDateValue.Value;
                endDateValue = startDate.AddMonths(limitMonths);
            }
            else
            {
                var startDate = startDateValue.Value;
                var endDate = endDateValue.Value;

                if (MonthDifferences(startDate, endDate) > limitMonths)
                {
                    _logger.Log(LogLevel.Error,
                        await _localizationService.GetResourceAsync("Admin.Report.ExportBestCustomersByNumberOfOrders.TheDateProvidedExceededNormalRangeError"));
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Report.ExportBestCustomersByNumberOfOrders.TheDateProvidedExceededNormalRange"));
                    return RedirectToAction("BestCustomersByNumberOfOrders");
                }
            }
            //get best customers by number of orders
            var bestCustomersByNumberOfOrders = await _customerReportService.GetBestCustomersReportAsync(startDateValue, endDateValue, orderStatus, paymentStatus, null, OrderByEnum.OrderByQuantity, billingCityId: searchModel.BestCustomersByNumberOfOrders.BillingCityId, billingProvinceId: searchModel.BestCustomersByNumberOfOrders.BillingProvinceId);

            // BE AWARE OF THIS PART OF CODE
            var adminCustomers = new List<Customer>();
            var customers = await _customerService.GetCustomersByIdsAsync(bestCustomersByNumberOfOrders.Select(c => c.CustomerId).ToArray());
            if (!customers.Any())
            {
                _logger.Log(LogLevel.Error,
                       await _localizationService.GetResourceAsync("Admin.Report.ExportBestCustomersByNumberOfOrders.TheDateProvidedExceededNormalRangeError"));
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Report.ExportBestCustomersByNumberOfOrders.TheDateProvidedExceededNormalRange"));
                return RedirectToAction("BestCustomersByNumberOfOrders");
            }
            try
            {
                var bytes = await _exportManager.ExportBestCusotmersByNumberOfOrdersToXlsxAsync(bestCustomersByNumberOfOrders);
                return File(bytes, MimeTypes.TextXlsx, "BestCustomersByNumberOfOrders.xlsx");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("BestCustomersByNumberOfOrders");
            }
        }


        #endregion

        #region Low stock

        public virtual async Task<IActionResult> LowStock()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareLowStockProductSearchModelAsync(new LowStockProductSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> LowStockList(LowStockProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProducts))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareLowStockProductListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region Bestsellers

        public virtual async Task<IActionResult> Bestsellers()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareBestsellerSearchModelAsync(new BestsellerSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> BestsellersList(BestsellerSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareBestsellerListModelAsync(searchModel);
            //var orderedData = model.Data.OrderByDescending(c => c.TotalQuantity);
            //model.Data = orderedData;
            return Json(model);
        }

        public virtual async Task<IActionResult> SellingProducts()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareSellingProductsSearchModelAsync(new SellingProductSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SellingProductsList(SellingProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareSellingProductListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SellingProductsReportAggregates(SellingProductSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var totalAmount = await _reportModelFactory.GetSellingProductTotalAmountAsync(searchModel);

            return Json(new { aggregatortotal = totalAmount });
        }
        [HttpPost]
        public virtual async Task<IActionResult> BestsellersReportAggregates(BestsellerSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var totalAmount = await _reportModelFactory.GetBestsellerTotalAmountAsync(searchModel);

            return Json(new { aggregatortotal = totalAmount });
        }

        #endregion

        #region Never Sold

        public virtual async Task<IActionResult> NeverSold()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareNeverSoldSearchModelAsync(new NeverSoldReportSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> NeverSoldList(NeverSoldReportSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareNeverSoldListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region StateProvince sales

        public virtual async Task<IActionResult> StateProvinceSales()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.OrderStateProvinceReport))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareStateProvinceSalesSearchModelAsync(new StateProvinceReportSearchModel());

            return View("CountrySales", model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> StateProvinceSalesList(StateProvinceReportSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.OrderStateProvinceReport))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareStateProvinceSalesListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #region Customer reports

        public virtual async Task<IActionResult> RegisteredCustomers()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareCustomerReportsSearchModelAsync(new CustomerReportsSearchModel());

            return View(model);
        }

        public virtual async Task<IActionResult> BestCustomersByOrderTotal()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareCustomerReportsSearchModelAsync(new CustomerReportsSearchModel());

            return View(model);
        }

        public virtual async Task<IActionResult> BestCustomersByNumberOfOrders()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return AccessDeniedView();

            //prepare model
            var model = await _reportModelFactory.PrepareCustomerReportsSearchModelAsync(new CustomerReportsSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ReportBestCustomersByOrderTotalList(BestCustomersReportSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareBestCustomersReportListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ReportBestCustomersByNumberOfOrdersList(BestCustomersReportSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareBestCustomersReportListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ReportRegisteredCustomersList(RegisteredCustomersReportSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareRegisteredCustomersReportListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> CustomerWithNoOrders()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return AccessDeniedView();

            //prepare model
            var model = await _customerModelFactory.PrepareCustomerSearchModelAsync(new CustomerSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SearchCustomerWithNoOrders(CustomerSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageCustomers))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _reportModelFactory.PrepareCustomerWithNoOrderListModelAsync(searchModel);

            return Json(model);
        }

        #endregion

        #endregion

        #region Utilities

        private int MonthDifferences(DateTime startDate, DateTime endDate)
        {
            var monthCount = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;
            return monthCount;
        }

        #endregion
    }
}
