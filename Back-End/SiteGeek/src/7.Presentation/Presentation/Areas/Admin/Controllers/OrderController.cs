using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.ExportImport;
using Application.Helpers;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Media.Interfaces;
using Application.Messages.Interfaces;
using Application.Orders.Interfaces;
using Application.Orders.Parameters;
using Application.Payments.Interfaces;
using Application.Security;
using Application.Shipping;
using Application.Stores;
using Domain;
using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Guaranties;
using Domain.Entities.Media;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Entities.Shipping;
using Domain.Extensions.Catalog;
using Domain.Interfaces.Persistence;
using Framework.Controllers;
using Framework.Invoices;
using Framework.Mvc;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Areas.Admin.Services;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Orders;
using Presentation.Areas.Admin.Models.Payments;
using Presentation.Areas.Admin.Models.Reports;
using SharedKernel;
using SharedKernel.Exceptions;
using SharedKernel.Extensions.Data;
using SharedKernel.Helpers;
using SharedKernel.Settings.Orders;
using SharedKernel.Settings.Payment;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class OrderController : BaseAdminController
    {
        #region Fields

        private readonly IAddressAttributeParser _addressAttributeParser;
        private readonly IAddressService _addressService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ICustomerService _customerService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IDownloadService _downloadService;
        private readonly IEncryptionService _encryptionService;
        private readonly IExportManager _exportManager;
        private readonly IGiftCardService _giftCardService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IOrderModelFactory _orderModelFactory;
        private readonly IPaymentModelFactory _paymentModelFactory;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly IOrderService _orderService;
        private readonly IPaymentTransactionService _paymentTransactionService;
        private readonly IPaymentService _paymentService;
        private readonly IPdfService _pdfService;
        private readonly IPermissionService _permissionService;
        private readonly IPriceCalculationService _priceCalculationService;
        private readonly IProductAttributeFormatter _productAttributeFormatter;
        private readonly IProductAttributeParser _productAttributeParser;
        private readonly IProductAttributeService _productAttributeService;
        private readonly IProductService _productService;
        private readonly IShipmentService _shipmentService;
        private readonly IShippingService _shippingService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IWorkContext _workContext;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly IWorkflowSMSService _workflowSMSService;
        private readonly OrderSettings _orderSettings;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IStoreService _storeService;
        private readonly ISettingService _settingService;
        private readonly ICustomerClubService _customerClubService;

        #endregion

        #region Ctor

        public OrderController(IAddressAttributeParser addressAttributeParser,
            IAddressService addressService,
            ICustomerActivityService customerActivityService,
            ICustomerService customerService,
            IDateTimeHelper dateTimeHelper,
            IDownloadService downloadService,
            IEncryptionService encryptionService,
            IExportManager exportManager,
            IGiftCardService giftCardService,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IOrderModelFactory orderModelFactory,
            IOrderProcessingService orderProcessingService,
            IOrderService orderService,
            IPaymentService paymentService,
            IPdfService pdfService,
            IPermissionService permissionService,
            IPriceCalculationService priceCalculationService,
            IProductAttributeFormatter productAttributeFormatter,
            IProductAttributeParser productAttributeParser,
            IProductAttributeService productAttributeService,
            IProductService productService,
            IShipmentService shipmentService,
            IShippingService shippingService,
            IShoppingCartService shoppingCartService,
            IWorkContext workContext,
            IWorkflowMessageService workflowMessageService,
            OrderSettings orderSettings, IWorkflowSMSService workflowSMSService,
            IPaymentTransactionService paymentTransactionService, IPaymentModelFactory paymentModelFactory,
            ISettingService settingService,
            ICustomerClubService customerClubService,
            IGenericAttributeService genericAttributeService)
        {
            _addressAttributeParser = addressAttributeParser;
            _addressService = addressService;
            _customerActivityService = customerActivityService;
            _customerService = customerService;
            _dateTimeHelper = dateTimeHelper;
            _downloadService = downloadService;
            _encryptionService = encryptionService;
            _exportManager = exportManager;
            _giftCardService = giftCardService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _orderModelFactory = orderModelFactory;
            _orderProcessingService = orderProcessingService;
            _orderService = orderService;
            _paymentService = paymentService;
            _pdfService = pdfService;
            _permissionService = permissionService;
            _priceCalculationService = priceCalculationService;
            _productAttributeFormatter = productAttributeFormatter;
            _productAttributeParser = productAttributeParser;
            _productAttributeService = productAttributeService;
            _productService = productService;
            _shipmentService = shipmentService;
            _shippingService = shippingService;
            _shoppingCartService = shoppingCartService;
            _workContext = workContext;
            _workflowMessageService = workflowMessageService;
            _orderSettings = orderSettings;
            _workflowSMSService = workflowSMSService;
            _paymentTransactionService = paymentTransactionService;
            _paymentModelFactory = paymentModelFactory;
            _settingService = settingService;
            _customerClubService = customerClubService;
            _genericAttributeService = genericAttributeService;
        }

        #endregion

        #region Utilities

        protected virtual async ValueTask<bool> HasAccessToOrderAsync(Order order)
        {
            return order != null && await HasAccessToOrderAsync(order.Id);
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task<bool> HasAccessToOrderAsync(int orderId)
        {
            if (orderId == 0)
                return false;

            if (await _workContext.GetCurrentVendorAsync() == null)
                //not a vendor; has access
                return true;

            var vendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            var hasVendorProducts = (await _orderService.GetOrderItemsAsync(orderId, vendorId: vendorId)).Any();

            return hasVendorProducts;
        }

        protected virtual async ValueTask<bool> HasAccessToProductAsync(OrderItem orderItem)
        {
            if (orderItem == null || orderItem.ProductId == 0)
                return false;

            if (await _workContext.GetCurrentVendorAsync() == null)
                //not a vendor; has access
                return true;

            var vendorId = (await _workContext.GetCurrentVendorAsync()).Id;

            return (await _productService.GetProductByIdAsync(orderItem.ProductId))?.VendorId == vendorId;
        }

        protected virtual async ValueTask<bool> HasAccessToShipmentAsync(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            if (await _workContext.GetCurrentVendorAsync() == null)
                //not a vendor; has access
                return true;

            return await HasAccessToOrderAsync(shipment.OrderId);
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task LogEditOrderAsync(Order order = null, OrderModel lastmodel = null,
            Address lastAddress = null)
        {
            if (lastmodel != null)
            {
                if (order.OrderSubtotalInclTax != lastmodel.OrderSubtotalInclTaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderSubtotalInclTax")
                                    , lastmodel.OrderSubtotalInclTaxValue != 0 ? lastmodel.OrderSubtotalInclTaxValue : decimal.Zero
                                    , order.OrderSubtotalInclTax != 0 ? order.OrderSubtotalInclTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.OrderSubTotalDiscountInclTax != lastmodel.OrderSubTotalDiscountInclTaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderSubTotalDiscountInclTax")
                                    , lastmodel.OrderSubTotalDiscountInclTaxValue != 0 ? lastmodel.OrderSubTotalDiscountInclTaxValue : decimal.Zero
                                    , order.OrderSubTotalDiscountInclTax != 0 ? order.OrderSubTotalDiscountInclTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.OrderSubTotalDiscountExclTax != lastmodel.OrderSubTotalDiscountExclTaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderSubTotalDiscountExclTax")
                                    , lastmodel.OrderSubTotalDiscountExclTaxValue != 0 ? lastmodel.OrderSubTotalDiscountExclTaxValue : decimal.Zero
                                    , order.OrderSubTotalDiscountExclTax != 0 ? order.OrderSubTotalDiscountExclTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.OrderSubtotalExclTax != lastmodel.OrderSubtotalExclTaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderSubtotalExclTax")
                                    , lastmodel.OrderSubtotalExclTaxValue != 0 ? lastmodel.OrderSubtotalExclTaxValue : decimal.Zero
                                    , order.OrderSubtotalExclTax != 0 ? order.OrderSubtotalExclTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.OrderShippingInclTax != lastmodel.OrderShippingInclTaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderShippingInclTax")
                                    , lastmodel.OrderShippingInclTaxValue != 0 ? lastmodel.OrderShippingInclTaxValue : decimal.Zero
                                    , order.OrderShippingInclTax != 0 ? order.OrderShippingInclTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.OrderShippingExclTax != lastmodel.OrderShippingExclTaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderShippingExclTax")
                                    , lastmodel.OrderShippingExclTaxValue != 0 ? lastmodel.OrderShippingExclTaxValue : decimal.Zero
                                    , order.OrderShippingExclTax != 0 ? order.OrderShippingExclTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.PaymentMethodAdditionalFeeInclTax != lastmodel.PaymentMethodAdditionalFeeInclTaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderPaymentMethodAdditionalFeeInclTax")
                                    , lastmodel.PaymentMethodAdditionalFeeInclTaxValue != 0 ? lastmodel.PaymentMethodAdditionalFeeInclTaxValue : decimal.Zero
                                    , order.PaymentMethodAdditionalFeeInclTax != 0 ? order.PaymentMethodAdditionalFeeInclTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.PaymentMethodAdditionalFeeExclTax != lastmodel.PaymentMethodAdditionalFeeExclTaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderPaymentMethodAdditionalFeeExclTax")
                                    , lastmodel.PaymentMethodAdditionalFeeExclTaxValue != 0 ? lastmodel.PaymentMethodAdditionalFeeExclTaxValue : decimal.Zero
                                    , order.PaymentMethodAdditionalFeeExclTax != 0 ? order.PaymentMethodAdditionalFeeExclTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.TaxRates != lastmodel.TaxRatesValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderTaxRates")
                                    , !string.IsNullOrEmpty(lastmodel.TaxRatesValue) ? lastmodel.TaxRatesValue : " "
                                    , !string.IsNullOrEmpty(order.TaxRates) ? order.TaxRates : "", order.CustomOrderNumber), order);
                }

                if (order.OrderTax != lastmodel.TaxValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderTax")
                                    , lastmodel.TaxValue != 0 ? lastmodel.TaxValue : decimal.Zero
                                    , order.OrderTax != 0 ? order.OrderTax : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.OrderDiscount != lastmodel.OrderTotalDiscountValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderDiscount")
                                    , lastmodel.OrderTotalDiscountValue != 0 ? lastmodel.OrderTotalDiscountValue : decimal.Zero
                                    , order.OrderDiscount != 0 ? order.OrderDiscount : decimal.Zero, order.CustomOrderNumber), order);
                }

                if (order.OrderTotal != lastmodel.OrderTotalValue)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderTotal")
                                    , lastmodel.OrderTotalValue != 0 ? lastmodel.OrderTotalValue : decimal.Zero
                                    , order.OrderTotal != 0 ? order.OrderTotal : decimal.Zero, order.CustomOrderNumber), order);
                }
            }

            // address log 
            if (lastAddress != null)
            {
                var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
                if (billingAddress.Address1 != lastAddress.Address1)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingAddress1")
                                        , !string.IsNullOrEmpty(lastAddress.Address1) ? lastAddress.Address1 : " "
                                        , !string.IsNullOrEmpty(billingAddress.Address1) ? billingAddress.Address1 : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.Address2 != lastAddress.Address2)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingAddress2")
                                        , !string.IsNullOrEmpty(lastAddress.Address2) ? lastAddress.Address2 : " "
                                        , !string.IsNullOrEmpty(billingAddress.Address2) ? billingAddress.Address2 : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.City != lastAddress.City)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingCity")
                                        , !string.IsNullOrEmpty(lastAddress.City) ? lastAddress.City : " "
                                        , !string.IsNullOrEmpty(billingAddress.City) ? billingAddress.City : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.County != lastAddress.County)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingCounty")
                                        , !string.IsNullOrEmpty(lastAddress.County) ? lastAddress.County : " "
                                        , !string.IsNullOrEmpty(billingAddress.County) ? billingAddress.County : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.Email != lastAddress.Email)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingEmail")
                                        , !string.IsNullOrEmpty(lastAddress.Email) ? lastAddress.Email : " "
                                        , !string.IsNullOrEmpty(billingAddress.Email) ? billingAddress.Email : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.FirstName != lastAddress.FirstName)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingFirstName")
                                        , !string.IsNullOrEmpty(lastAddress.FirstName) ? lastAddress.FirstName : " "
                                        , !string.IsNullOrEmpty(billingAddress.FirstName) ? billingAddress.FirstName : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.LastName != lastAddress.LastName)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingLastName")
                                        , !string.IsNullOrEmpty(lastAddress.LastName) ? lastAddress.LastName : " "
                                        , !string.IsNullOrEmpty(billingAddress.LastName) ? billingAddress.LastName : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.PhoneNumber != lastAddress.PhoneNumber)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingPhoneNumber")
                                        , !string.IsNullOrEmpty(lastAddress.PhoneNumber) ? lastAddress.PhoneNumber : " "
                                        , !string.IsNullOrEmpty(billingAddress.PhoneNumber) ? billingAddress.PhoneNumber : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.ZipPostalCode != lastAddress.ZipPostalCode)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingZipPostalCode")
                                        , !string.IsNullOrEmpty(lastAddress.ZipPostalCode) ? lastAddress.ZipPostalCode : " "
                                        , !string.IsNullOrEmpty(billingAddress.ZipPostalCode) ? billingAddress.ZipPostalCode : "", order.CustomOrderNumber), order);
                }

                if (billingAddress.Company != lastAddress.Company)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                        string.Format(await _localizationService.GetResourceAsync
                                        ("ActivityLog.EditOrder.EditOrderBillingCompany")
                                        , !string.IsNullOrEmpty(lastAddress.Company) ? lastAddress.Company : " "
                                        , !string.IsNullOrEmpty(billingAddress.Company) ? billingAddress.Company : "", order.CustomOrderNumber), order);
                }
            }
        }

        #endregion

        #region Order list

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List(List<int> orderStatuses = null, List<int> paymentStatuses = null, List<int> shippingStatuses = null)
        {
            //prepare model
            var model = await _orderModelFactory.PrepareOrderSearchModelAsync(new OrderSearchModel
            {
                OrderStatusIds = orderStatuses,
                PaymentStatusIds = paymentStatuses,
                ShippingStatusIds = shippingStatuses
            });

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> OrderList(OrderSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _orderModelFactory.PrepareOrderListModelAsync(searchModel);
            foreach (var item in model.Data)
            {
                item.OrderStatus =
                    $"{item.OrderStatus} - {(!item.IsLoggedInAsVendor ? item.ShippingStatus : "")}";

                var txCode = !string.IsNullOrWhiteSpace(item.AuthorizationTransactionCode)
                    ? item.AuthorizationTransactionCode
                    : item.AuthorizationTransactionId;
                item.PaymentStatusTransactionCode = !string.IsNullOrWhiteSpace(txCode)
                    ? $"{item.PaymentStatus} - ({txCode})"
                    : item.PaymentStatus;

                item.BillingAddressPaymentMethod = $"{item.OrderBillingAddress} - {item.PaymentMethod}";
                item.ShippingAddressMethod = $"{item.OrderShippingAddress} -  {item.ShippingMethod}";
            }
            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ReportAggregates(OrderSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _orderModelFactory.PrepareOrderAggregatorModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost, ActionName("List")]
        [FormValueRequired("go-to-order-by-number")]
        public virtual async Task<IActionResult> GoToOrderId(OrderSearchModel model)
        {
            var order = await _orderService.GetOrderByCustomOrderNumberAsync(model.GoDirectlyToCustomOrderNumber);

            if (order == null)
                return await List();

            return RedirectToAction("Edit", "Order", new { id = order.Id });
        }

        #endregion

        #region Export / Import

        [HttpPost, ActionName("ExportXml")]
        [FormValueRequired("exportxml-all")]
        public virtual async Task<IActionResult> ExportXmlAll(OrderSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var startDateValue = model.StartDate == null ? null
                            : (DateTime?)_dateTimeHelper.ConvertToUtcTime(model.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());

            var endDateValue = model.EndDate == null ? null
                            : (DateTime?)_dateTimeHelper.ConvertToUtcTime(model.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                model.VendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            var orderStatusIds = model.OrderStatusIds != null && !model.OrderStatusIds.Contains(0)
                ? model.OrderStatusIds.ToList()
                : null;
            var paymentStatusIds = model.PaymentStatusIds != null && !model.PaymentStatusIds.Contains(0)
                ? model.PaymentStatusIds.ToList()
                : null;
            var shippingStatusIds = model.ShippingStatusIds != null && !model.ShippingStatusIds.Contains(0)
                ? model.ShippingStatusIds.ToList()
                : null;

            var filterByProductId = 0;
            var product = await _productService.GetProductByIdAsync(model.ProductId);
            if (product != null && (await _workContext.GetCurrentVendorAsync() == null || product.VendorId == (await _workContext.GetCurrentVendorAsync()).Id))
                filterByProductId = model.ProductId;

            //load orders
            var orders = await _orderService.SearchOrdersAsync(storeId: model.StoreId,
                vendorId: model.VendorId,
                productId: filterByProductId,
                warehouseId: model.WarehouseId,
                paymentMethodSystemName: model.PaymentMethodSystemName,
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                osIds: orderStatusIds,
                psIds: paymentStatusIds,
                ssIds: shippingStatusIds,
                billingPhone: model.BillingPhone,
                billingEmail: model.BillingEmail,
                billingLastName: model.BillingLastName,
                billingStateProvinceId: model.BillingStateProvinceId,
                orderNotes: model.OrderNotes);

            //ensure that we at least one order selected
            if (!orders.Any())
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Orders.NoOrders"));
                return RedirectToAction("List");
            }

            try
            {
                var xml = await _exportManager.ExportOrdersToXmlAsync(orders);
                return File(Encoding.UTF8.GetBytes(xml), MimeTypes.ApplicationXml, "orders.xml");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ExportXmlSelected(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var orders = new List<Order>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await (await _orderService.GetOrdersByIdsAsync(ids))
                    .WhereAwait(HasAccessToOrderAsync).ToListAsync());
            }

            try
            {
                var xml = await _exportManager.ExportOrdersToXmlAsync(orders);
                return File(Encoding.UTF8.GetBytes(xml), MimeTypes.ApplicationXml, "orders.xml");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost, ActionName("ExportExcel")]
        [FormValueRequired("exportexcel-all")]
        public virtual async Task<IActionResult> ExportExcelAll(OrderSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var startDateValue = model.StartDate == null ? null
                            : (DateTime?)_dateTimeHelper.ConvertToUtcTime(model.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());

            var endDateValue = model.EndDate == null ? null
                            : (DateTime?)_dateTimeHelper.ConvertToUtcTime(model.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                model.VendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            var orderStatusIds = model.OrderStatusIds != null && !model.OrderStatusIds.Contains(0)
                ? model.OrderStatusIds.ToList()
                : null;
            var paymentStatusIds = model.PaymentStatusIds != null && !model.PaymentStatusIds.Contains(0)
                ? model.PaymentStatusIds.ToList()
                : null;
            var shippingStatusIds = model.ShippingStatusIds != null && !model.ShippingStatusIds.Contains(0)
                ? model.ShippingStatusIds.ToList()
                : null;

            var filterByProductId = 0;
            var product = await _productService.GetProductByIdAsync(model.ProductId);
            if (product != null && (await _workContext.GetCurrentVendorAsync() == null || product.VendorId == (await _workContext.GetCurrentVendorAsync()).Id))
                filterByProductId = model.ProductId;

            //load orders
            var orders = await _orderService.SearchOrdersAsync(storeId: model.StoreId,
                vendorId: model.VendorId,
                productId: filterByProductId,
                warehouseId: model.WarehouseId,
                paymentMethodSystemName: model.PaymentMethodSystemName,
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                osIds: orderStatusIds,
                psIds: paymentStatusIds,
                ssIds: shippingStatusIds,
                billingPhone: model.BillingPhone,
                billingEmail: model.BillingEmail,
                billingLastName: model.BillingLastName,
                billingStateProvinceId: model.BillingStateProvinceId,
                orderNotes: model.OrderNotes);

            //ensure that we at least one order selected
            if (!orders.Any())
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Orders.NoOrders"));
                return RedirectToAction("List");
            }

            try
            {
                var universalExcel = HttpContext.RequestServices.GetRequiredService<IAdminUniversalExcelService>();
                var (bytes, fileName) = await universalExcel.ExportEntityAsync("order", orders.Select(o => o.Id).ToList());
                return File(bytes, MimeTypes.TextXlsx, fileName);
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> ExportExcelSelected(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var orders = new List<Order>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await (await _orderService.GetOrdersByIdsAsync(ids)).WhereAwait(HasAccessToOrderAsync).ToListAsync());
            }

            try
            {
                var universalExcel = HttpContext.RequestServices.GetRequiredService<IAdminUniversalExcelService>();
                var (bytes, fileName) = await universalExcel.ExportEntityAsync("order", orders.Select(o => o.Id).ToList());
                return File(bytes, MimeTypes.TextXlsx, fileName);
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        #endregion

        #region Order details

        #region Payments and other order workflow

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("cancelorder")]
        public virtual async Task<IActionResult> CancelOrder(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                await _orderProcessingService.CancelOrderAsync(order, true);
                //activity log
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                string.Format(await _localizationService.GetResourceAsync
                                ("ActivityLog.EditOrder.CancelOrder")
                                , order.CustomOrderNumber), order);
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("captureorder")]
        public virtual async Task<IActionResult> CaptureOrder(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                var errors = await _orderProcessingService.CaptureAsync(order);
                //activity log
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.CaptureOrder")
                                    , order.CustomOrderNumber), order);
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                foreach (var error in errors)
                    _notificationService.ErrorNotification(error);

                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("markorderaspaid")]
        public virtual async Task<IActionResult> MarkOrderAsPaid(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                await _orderProcessingService.MarkOrderAsPaidAsync(order);
                // activity log
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.MarkOrderAsPaid")
                                    , order.CustomOrderNumber), order);

                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                // send customer club welcoming notification if customer has only One Order / CustomerClub record
                //var customerOrders = await _orderService.GetCustomerOrdersAsync(order.CustomerId);
                //var customerClubRecord = await _customerClubService.GetCustomerClubByCustomerId(order.CustomerId); 
                //if (customerOrders.Count == 1 && customerClubRecord == null)
                //    await _workflowSMSService.SendCustomerClubWelcomingMessageAsync(order.CustomerId);

                var customer = await _workContext.GetCurrentCustomerAsync();
                await _orderService.InsertOrderNoteAsync(new OrderNote
                {
                    OrderId = order.Id,
                    Note = string.Format(await _localizationService.GetResourceAsync("Admin.Order.Total.MarkOrderAsPaid"), customer.Username),
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });


                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("refundorder")]
        public virtual async Task<IActionResult> RefundOrder(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                var errors = await _orderProcessingService.RefundAsync(order);
                // activity log
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.RefundOrder")
                                    , order.CustomOrderNumber), order);

                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                foreach (var error in errors)
                    _notificationService.ErrorNotification(error);

                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("refundorderoffline")]
        public virtual async Task<IActionResult> RefundOrderOffline(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                await _orderProcessingService.RefundOfflineAsync(order);
                // activity log
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.RefundOrderOffline")
                                    , order.CustomOrderNumber), order);
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("voidorder")]
        public virtual async Task<IActionResult> VoidOrder(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                var errors = await _orderProcessingService.VoidAsync(order);
                //await LogEditOrderAsync(order.Id);

                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                foreach (var error in errors)
                    _notificationService.ErrorNotification(error);

                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("voidorderoffline")]
        public virtual async Task<IActionResult> VoidOrderOffline(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                await _orderProcessingService.VoidOfflineAsync(order);
                //await LogEditOrderAsync(order.Id);

                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        public virtual async Task<IActionResult> PartiallyRefundOrderPopup(int id, bool online)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            //prepare model
            var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

            return View(model);
        }

        [HttpPost]
        [FormValueRequired("partialrefundorder")]
        public virtual async Task<IActionResult> PartiallyRefundOrderPopup(int id, bool online, OrderModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                var amountToRefund = model.AmountToRefund;
                if (amountToRefund <= decimal.Zero)
                    throw new SiteGeekException("Enter amount to refund");

                var maxAmountToRefund = order.OrderTotal - order.RefundedAmount;
                if (amountToRefund > maxAmountToRefund)
                    amountToRefund = maxAmountToRefund;

                var errors = new List<string>();
                if (online)
                    errors = (await _orderProcessingService.PartiallyRefundAsync(order, amountToRefund)).ToList();
                else
                    await _orderProcessingService.PartiallyRefundOfflineAsync(order, amountToRefund);

                //await LogEditOrderAsync(order.Id);

                if (!errors.Any())
                {
                    //success
                    ViewBag.RefreshPage = true;

                    //prepare model
                    model = await _orderModelFactory.PrepareOrderModelAsync(model, order);

                    return View(model);
                }

                //prepare model
                model = await _orderModelFactory.PrepareOrderModelAsync(model, order);

                foreach (var error in errors)
                    _notificationService.ErrorNotification(error);

                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                model = await _orderModelFactory.PrepareOrderModelAsync(model, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        private static OrderStatus ThisOrderStatus { get; set; }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("btnSaveOrderStatus")]
        public virtual async Task<IActionResult> ChangeOrderStatus(int id, OrderModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            var lastOrderStatus = order.OrderStatus;
            if (order == null)
                return RedirectToAction("List");
            ThisOrderStatus = order.OrderStatus;
            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            try
            {
                if (order.OrderStatus != OrderStatus.Complete && model.OrderStatusId == (int)OrderStatus.Complete)
                {
                    var orderCustomerClub = await _customerClubService.GetCustomerClubByOrderId(order.Id);

                    if (orderCustomerClub == null)
                        await _orderProcessingService.InsertCustomerClubForStoreOrderAsync(order.Id);
                }

                order.OrderStatusId = model.OrderStatusId;
                await _orderService.UpdateOrderAsync(order);

                //add a note
                await _orderService.InsertOrderNoteAsync(new OrderNote
                {
                    OrderId = order.Id,
                    Note = $"Order status has been edited. New status: {await _localizationService.GetLocalizedEnumAsync(order.OrderStatus)}",
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });

                var customer = await _workContext.GetCurrentCustomerAsync();
                await _orderService.InsertOrderNoteAsync(new OrderNote
                {
                    //await _localizationService.GetResourceAsync("ActivityLog.DeleteOrder")
                    OrderId = order.Id,
                    Note = string.Format(await _localizationService.GetResourceAsync("ActivityLog.Change.Order.OrderStatus"),
                        await _localizationService.GetLocalizedEnumAsync(order.OrderStatus),
                        await _localizationService.GetLocalizedEnumAsync(ThisOrderStatus),
                        customer.Username),
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });

                //activity log
                if (order.OrderStatus != lastOrderStatus)
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.ChangeOrderStatus")
                                    , lastOrderStatus‌ != null ? lastOrderStatus‌ : "بدون تغییر"
                                    , order.OrderStatus != null ? order.OrderStatus : "بدون وضعیت", order.CustomOrderNumber), order);
                }

                //prepare model
                model = await _orderModelFactory.PrepareOrderModelAsync(model, order);

                return View(model);
            }
            catch (Exception exc)
            {
                //prepare model
                model = await _orderModelFactory.PrepareOrderModelAsync(model, order);

                await _notificationService.ErrorNotificationAsync(exc);
                return View(model);
            }
        }

        #endregion

        #region Edit, delete

        public virtual async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null || order.Deleted)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToOrderAsync(order))
                return RedirectToAction("List");

            //prepare model
            var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            await _orderProcessingService.DeleteOrderAsync(order);

            //activity log
            await _customerActivityService.InsertActivityAsync("DeleteOrder",
                string.Format(await _localizationService.GetResourceAsync("ActivityLog.DeleteOrder"), order.Id), order);

            return RedirectToAction("List");
        }

        private async Task<DaiTechInvoiceModel> BuildDaiTechInvoiceModelAsync(Order order)
        {
            var settingRepo = HttpContext.RequestServices.GetService<IRepository<Setting>>();
            var picBinaryRepo = HttpContext.RequestServices.GetService<IRepository<PictureBinary>>();
            var guarantyRepo = HttpContext.RequestServices.GetService<IRepository<Guaranty>>();
            var giftUsageRepo = HttpContext.RequestServices.GetService<IRepository<GiftCardUsageHistory>>();

            string? sellerJson = null;
            string? payMethodsJson = null;
            if (settingRepo != null)
            {
                var sellerSetting = (await settingRepo.GetAllAsync(
                    q => q.Where(s => s.Name.ToLower() == InvoiceSellerConfig.SettingKey && s.StoreId == 0),
                    includeDeleted: false)).FirstOrDefault();
                sellerJson = sellerSetting?.Value;

                var paySetting = (await settingRepo.GetAllAsync(
                    q => q.Where(s => s.Name.ToLower() == PaymentMethodConfig.SettingKey && s.StoreId == 0),
                    includeDeleted: false)).FirstOrDefault();
                payMethodsJson = paySetting?.Value;
            }
            else
            {
                sellerJson = await _settingService.GetSettingByKeyAsync<string>(InvoiceSellerConfig.SettingKey);
                payMethodsJson = await _settingService.GetSettingByKeyAsync<string>(PaymentMethodConfig.SettingKey);
            }

            var seller = InvoiceSellerConfig.DeserializeOrDefault(sellerJson);
            byte[]? stampBytes = null;
            if (seller.StampPictureId.HasValue && seller.StampPictureId.Value > 0 && picBinaryRepo != null)
            {
                var bin = (await picBinaryRepo.GetAllAsync(
                    q => q.Where(b => b.PictureId == seller.StampPictureId.Value))).FirstOrDefault();
                stampBytes = bin?.BinaryData;
            }

            var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);
            var billingAddress = order.BillingAddressId > 0
                ? await _addressService.GetAddressByIdAsync(order.BillingAddressId)
                : null;
            var shipAddrId = order.ShippingAddressId ?? order.PickupAddressId;
            var shippingAddress = shipAddrId.HasValue && shipAddrId.Value > 0
                ? await _addressService.GetAddressByIdAsync(shipAddrId.Value)
                : billingAddress;

            var snapshotJson = _genericAttributeService != null
                ? await _genericAttributeService.GetAttributeAsync<string>(order, OrderBillingSnapshot.GenericAttributeKey)
                : null;
            var snapshot = OrderBillingSnapshot.Deserialize(snapshotJson);

            var payMetaJson = _genericAttributeService != null
                ? await _genericAttributeService.GetAttributeAsync<string>(order, OrderPaymentMeta.GenericAttributeKey)
                : null;
            var payMeta = OrderPaymentMeta.Deserialize(payMetaJson);

            var configuredPayMethods = PaymentMethodConfig.DeserializeOrDefault(payMethodsJson);
            var matchedPayCfg = configuredPayMethods.FirstOrDefault(m =>
                m.SystemName.Equals(order.PaymentMethodSystemName, StringComparison.OrdinalIgnoreCase));

            var orderItems = await _orderService.GetOrderItemsAsync(order.Id);
            var guarantiesById = new Dictionary<int, string>();
            var itemTuples = new List<(OrderItem Item, Product? Product, string WarrantyName)>();

            var products = new Dictionary<int, Product>();
            foreach (var oi in orderItems)
            {
                if (!products.ContainsKey(oi.ProductId))
                {
                    var p = await _productService.GetProductByIdAsync(oi.ProductId);
                    if (p != null) products[oi.ProductId] = p;
                }
            }

            if (guarantyRepo != null)
            {
                var allG = (await guarantyRepo.GetAllAsync(q => q.Where(g => !g.IsDeleted))).ToList();
                var gById = allG.ToDictionary(g => g.Id);
                foreach (var g in allG)
                {
                    if (string.IsNullOrWhiteSpace(g.Name)) continue;
                    var nm = g.Name.Trim();
                    if (g.ParentId.HasValue && gById.TryGetValue(g.ParentId.Value, out var par) && !string.IsNullOrWhiteSpace(par.Name))
                    {
                        var pnm = par.Name.Trim();
                        guarantiesById[g.Id] = nm.Contains(pnm, StringComparison.OrdinalIgnoreCase)
                            ? nm
                            : $"{nm} ({pnm})";
                    }
                    else
                    {
                        guarantiesById[g.Id] = nm;
                    }
                }
            }

            foreach (var oi in orderItems)
            {
                products.TryGetValue(oi.ProductId, out var prod);
                var warranty = prod?.GuarantyId.HasValue == true && guarantiesById.TryGetValue(prod.GuarantyId.Value, out var gName)
                    ? gName
                    : string.Empty;
                itemTuples.Add((oi, prod, warranty));
            }

            decimal giftCardDiscount = 0m;
            if (giftUsageRepo != null)
            {
                var usages = await giftUsageRepo.GetAllAsync(q => q.Where(u => u.UsedWithOrderId == order.Id));
                giftCardDiscount = usages.Sum(u => u.UsedValue);
            }

            return DaiTechInvoiceBuilder.Build(
                order,
                seller,
                stampBytes,
                customer,
                billingAddress,
                shippingAddress,
                snapshot,
                payMeta,
                matchedPayCfg,
                itemTuples,
                giftCardDiscount);
        }

        public virtual async Task<IActionResult> PdfInvoice(int orderId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return RedirectToAction("List");

            var invoiceModel = await BuildDaiTechInvoiceModelAsync(order);
            var bytes = DaiTechInvoicePdfGenerator.GeneratePdf(invoiceModel);
            var safeNumber = Regex.Replace(invoiceModel.OrderNumber, @"[^A-Za-z0-9\-_]", "");
            if (string.IsNullOrWhiteSpace(safeNumber))
                safeNumber = order.Id.ToString();

            return File(bytes, MimeTypes.ApplicationPdf, $"DaiTech-Invoice-{safeNumber}.pdf");
        }

        [AuthorizeAdmin(ignore: true)]
        public virtual async Task<IActionResult> CustomPdfInvoice(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return AccessDeniedView();

            var customer = await _workContext.GetCurrentCustomerAsync();
            if (order.CustomerId != customer.Id)
            {
                if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                    return AccessDeniedView();
            }

            var invoiceModel = await BuildDaiTechInvoiceModelAsync(order);
            return View(invoiceModel);
        }

        public virtual async Task<IActionResult> CustomPdfPackagingSlip(int orderId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //ensure that we at least one shipment selected
            var shipments = await _shipmentService.GetShipmentsByOrderIdAsync(orderId);
            if (!shipments.Any())
            {
                _notificationService.WarningNotification("برای این سفارش هنوز محموله‌ای ثبت نشده است؛ ابتدا از بخش حمل‌ونقل محموله ثبت کنید.");
                return RedirectToAction("Edit", new { id = orderId });
            }

            try
            {
                var shipmentsModel = new ShipmentModel();
                var order = await _orderService.GetOrderByIdAsync(orderId);
                var shipmentModel1 = await _orderModelFactory.PrepareShipmentModelAsync(shipmentsModel, shipments.FirstOrDefault(), order);
                var orderModel = new OrderModel();
                shipmentModel1.CustomerModel = await _customerService.GetCustomerByIdAsync(order.CustomerId);

                return View(shipmentModel1);
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("ShipmentList");
            }
        }

        [HttpPost, ActionName("PdfInvoice")]
        [FormValueRequired("pdf-invoice-all")]
        public virtual async Task<IActionResult> PdfInvoiceAll(OrderSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                model.VendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            var startDateValue = model.StartDate == null ? null
                            : (DateTime?)_dateTimeHelper.ConvertToUtcTime(model.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());

            var endDateValue = model.EndDate == null ? null
                            : (DateTime?)_dateTimeHelper.ConvertToUtcTime(model.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            var orderStatusIds = model.OrderStatusIds != null && !model.OrderStatusIds.Contains(0)
                ? model.OrderStatusIds.ToList()
                : null;
            var paymentStatusIds = model.PaymentStatusIds != null && !model.PaymentStatusIds.Contains(0)
                ? model.PaymentStatusIds.ToList()
                : null;
            var shippingStatusIds = model.ShippingStatusIds != null && !model.ShippingStatusIds.Contains(0)
                ? model.ShippingStatusIds.ToList()
                : null;

            var filterByProductId = 0;
            var product = await _productService.GetProductByIdAsync(model.ProductId);
            if (product != null && (await _workContext.GetCurrentVendorAsync() == null || product.VendorId == (await _workContext.GetCurrentVendorAsync()).Id))
                filterByProductId = model.ProductId;

            //load orders
            var orders = await _orderService.SearchOrdersAsync(storeId: model.StoreId,
                vendorId: model.VendorId,
                productId: filterByProductId,
                warehouseId: model.WarehouseId,
                paymentMethodSystemName: model.PaymentMethodSystemName,
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                osIds: orderStatusIds,
                psIds: paymentStatusIds,
                ssIds: shippingStatusIds,
                billingPhone: model.BillingPhone,
                billingEmail: model.BillingEmail,
                billingLastName: model.BillingLastName,
                billingStateProvinceId: model.BillingStateProvinceId,
                orderNotes: model.OrderNotes);

            //ensure that we at least one order selected
            if (!orders.Any())
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Orders.NoOrders"));
                return RedirectToAction("List");
            }

            try
            {
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _pdfService.PrintOrdersToPdfAsync(stream, orders, _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? 0 : (await _workContext.GetWorkingLanguageAsync()).Id, model.VendorId);
                    bytes = stream.ToArray();
                }

                return File(bytes, MimeTypes.ApplicationPdf, "orders.pdf");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> PdfInvoiceSelected(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var orders = new List<Order>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                orders.AddRange(await _orderService.GetOrdersByIdsAsync(ids));
            }

            //a vendor should have access only to his products
            var vendorId = 0;
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                orders = await orders.WhereAwait(HasAccessToOrderAsync).ToListAsync();
                vendorId = (await _workContext.GetCurrentVendorAsync()).Id;
            }

            try
            {
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _pdfService.PrintOrdersToPdfAsync(stream, orders, _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? 0 : (await _workContext.GetWorkingLanguageAsync()).Id, vendorId);
                    bytes = stream.ToArray();
                }

                return File(bytes, MimeTypes.ApplicationPdf, "orders.pdf");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("List");
            }
        }

        //currently we use this method on the add product to order details pages
        [HttpPost]
        public virtual async Task<IActionResult> ProductDetails_AttributeChange(int productId, bool validateAttributeConditions, IFormCollection form)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
                return new NullJsonResult();

            var errors = new List<string>();
            var attributeXml = await _productAttributeParser.ParseProductAttributesAsync(product, form, errors);

            //conditional attributes
            var enabledAttributeMappingIds = new List<int>();
            var disabledAttributeMappingIds = new List<int>();
            if (validateAttributeConditions)
            {
                var attributes = await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(product.Id);
                foreach (var attribute in attributes)
                {
                    var conditionMet = await _productAttributeParser.IsConditionMetAsync(attribute, attributeXml);
                    if (!conditionMet.HasValue)
                        continue;

                    if (conditionMet.Value)
                        enabledAttributeMappingIds.Add(attribute.Id);
                    else
                        disabledAttributeMappingIds.Add(attribute.Id);
                }
            }

            return Json(new
            {
                enabledattributemappingids = enabledAttributeMappingIds.ToArray(),
                disabledattributemappingids = disabledAttributeMappingIds.ToArray(),
                message = errors.Any() ? errors.ToArray() : null
            });
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("btnSaveCC")]
        public virtual async Task<IActionResult> EditCreditCardInfo(int id, OrderModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            if (order.AllowStoringCreditCardNumber)
            {
                var cardType = model.CardType;
                var cardName = model.CardName;
                var cardNumber = model.CardNumber;
                var cardCvv2 = model.CardCvv2;
                var cardExpirationMonth = model.CardExpirationMonth;
                var cardExpirationYear = model.CardExpirationYear;

                order.CardType = _encryptionService.EncryptText(cardType);
                order.CardName = _encryptionService.EncryptText(cardName);
                order.CardNumber = _encryptionService.EncryptText(cardNumber);
                order.MaskedCreditCardNumber = _encryptionService.EncryptText(_paymentService.GetMaskedCreditCardNumber(cardNumber));
                order.CardCvv2 = _encryptionService.EncryptText(cardCvv2);
                order.CardExpirationMonth = _encryptionService.EncryptText(cardExpirationMonth);
                order.CardExpirationYear = _encryptionService.EncryptText(cardExpirationYear);
                await _orderService.UpdateOrderAsync(order);
            }

            //add a note
            await _orderService.InsertOrderNoteAsync(new OrderNote
            {
                OrderId = order.Id,
                Note = "Credit card info has been edited",
                DisplayToCustomer = false,
                CreatedOnUtc = DateTime.UtcNow
            });

            //await LogEditOrderAsync(order.Id);

            //prepare model
            model = await _orderModelFactory.PrepareOrderModelAsync(model, order);

            return View(model);
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("btnSaveOrderTotals")]
        public virtual async Task<IActionResult> EditOrderTotals(int id, OrderModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            // last values gfor
            var lastModelValues = new OrderModel
            {
                OrderSubtotalInclTaxValue = order.OrderSubtotalInclTax,
                OrderSubtotalExclTaxValue = order.OrderSubtotalExclTax,
                OrderSubTotalDiscountInclTaxValue = order.OrderSubTotalDiscountInclTax,
                OrderSubTotalDiscountExclTaxValue = order.OrderSubTotalDiscountExclTax,
                OrderShippingInclTaxValue = order.OrderShippingInclTax,
                OrderShippingExclTaxValue = order.OrderShippingExclTax,
                PaymentMethodAdditionalFeeInclTaxValue = order.PaymentMethodAdditionalFeeInclTax,
                PaymentMethodAdditionalFeeExclTaxValue = order.PaymentMethodAdditionalFeeExclTax,
                TaxRatesValue = order.TaxRates,
                TaxValue = order.OrderTax,
                OrderTotalDiscountValue = order.OrderDiscount + order.CustomerClubDiscount,
                OrderTotalValue = order.OrderTotal
            };



            if (model.OrderSubtotalInclTaxValue != lastModelValues.OrderSubtotalInclTaxValue ||
                model.OrderSubtotalExclTaxValue != lastModelValues.OrderSubtotalExclTaxValue ||
                model.OrderSubTotalDiscountInclTaxValue != lastModelValues.OrderSubTotalDiscountInclTaxValue ||
                model.OrderSubTotalDiscountExclTaxValue != lastModelValues.OrderSubTotalDiscountExclTaxValue ||
                model.OrderShippingInclTaxValue != lastModelValues.OrderShippingInclTaxValue ||
                model.OrderShippingExclTaxValue != lastModelValues.OrderShippingExclTaxValue ||
                model.PaymentMethodAdditionalFeeInclTaxValue != lastModelValues.PaymentMethodAdditionalFeeInclTaxValue ||
                model.PaymentMethodAdditionalFeeExclTaxValue != lastModelValues.PaymentMethodAdditionalFeeExclTaxValue ||
                model.TaxRatesValue != lastModelValues.TaxRatesValue ||
                model.TaxValue != lastModelValues.TaxValue ||
                model.OrderTotalDiscountValue != lastModelValues.OrderTotalDiscountValue ||
                model.OrderTotalValue != lastModelValues.OrderTotalValue)
            {
                // update lastModelValues
                order.OrderSubtotalInclTax = model.OrderSubtotalInclTaxValue;
                order.OrderSubtotalExclTax = model.OrderSubtotalExclTaxValue;
                order.OrderSubTotalDiscountInclTax = model.OrderSubTotalDiscountInclTaxValue;
                order.OrderSubTotalDiscountExclTax = model.OrderSubTotalDiscountExclTaxValue;
                order.OrderShippingInclTax = model.OrderShippingInclTaxValue;
                order.OrderShippingExclTax = model.OrderShippingExclTaxValue;
                order.PaymentMethodAdditionalFeeInclTax = model.PaymentMethodAdditionalFeeInclTaxValue;
                order.PaymentMethodAdditionalFeeExclTax = model.PaymentMethodAdditionalFeeExclTaxValue;
                order.TaxRates = model.TaxRatesValue;
                order.OrderTax = model.TaxValue;
                order.OrderDiscount = model.OrderTotalDiscountValue;
                order.OrderTotal = model.OrderTotalValue;
            }


            decimal orderTotalDiscount = order.CustomerClubDiscount
                                         + order.OrderSubTotalDiscountInclTax
                                         + order.OrderSubTotalDiscountExclTax
                                         + order.OrderDiscount;

            decimal newOrderTotal = order.OrderSubtotalInclTax
                                    - order.OrderSubTotalDiscountInclTax
                                    - order.CustomerClubDiscount
                                    - order.OrderDiscount
                                    + order.OrderShippingInclTax
                                    + order.PaymentMethodAdditionalFeeInclTax
                                    + order.OrderTax;

            order.OrderTotal = newOrderTotal;
            order.OrderDiscount = orderTotalDiscount;

            await _orderService.UpdateOrderAsync(order);

            //add a note
            var customer = await _workContext.GetCurrentCustomerAsync();
            await _orderService.InsertOrderNoteAsync(new OrderNote
            {
                OrderId = order.Id,
                Note = string.Format(await _localizationService.GetResourceAsync("Admin.Order.Total.EditOrderTotals"), customer.Username),
                DisplayToCustomer = false,
                CreatedOnUtc = DateTime.UtcNow
            });


            await LogEditOrderAsync(order, lastModelValues);

            //prepare model
            model = await _orderModelFactory.PrepareOrderModelAsync(model, order);

            return View(model);
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired("save-shipping-method")]
        public virtual async Task<IActionResult> EditShippingMethod(int id, OrderModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //last shipping method for activity log
            var lastShippingMethod = order.ShippingMethod;

            var shipments = await _shipmentService.GetShipmentsByOrderIdAsync(order.Id);
            foreach (var shipment in shipments)
            {
                if (shipment.ShippedDateUtc.HasValue)
                {
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Orders.Shipping.CannotChangeShippingMethodOrderShipped"));
                    return RedirectToAction("Edit", "Order", new { order.Id });
                }
            }

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });
            var customerBillingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
            order.ShippingMethod = model.ShippingMethod;
            if (model.ShippingMethod.Contains("حضوری"))
            {
                var shippingMethodSetting = await _settingService.GetSettingByKeyAsync<bool>("shippingmethod.pickupinstore.addresseditable");
                var newPickupPointAddress = new Address();
                if (shippingMethodSetting)
                {
                    newPickupPointAddress = new Address
                    {
                        Address1 = "تهران، میدان ولی‌عصر، مجتمع ایرانیان، طبقه ۶، واحد ۴",
                        City = "تهران",
                        County = "",
                        CityId = 7096,
                        ZipPostalCode = "",
                        CreatedOnUtc = DateTime.UtcNow
                    };
                }
                else
                {
                    // 4116 is an id for a static address in the database for pickupinstore
                    var pickupPointAddress = await _addressService.GetAddressByIdAsync(4116);
                    newPickupPointAddress = new Address
                    {
                        Address1 = newPickupPointAddress.Address1,
                        City = newPickupPointAddress.City,
                        County = newPickupPointAddress.County,
                        CityId = newPickupPointAddress.CityId,
                        ZipPostalCode = newPickupPointAddress.ZipPostalCode,
                        CreatedOnUtc = DateTime.UtcNow
                    };
                }
                await _addressService.InsertAddressAsync(newPickupPointAddress);
                order.ShippingAddressId = null;
                order.PickupAddressId = newPickupPointAddress.Id;
                order.PickupInStore = true;
            }
            else
            {
                order.PickupInStore = false;
                if (customerBillingAddress == null)
                {
                    _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Orders.Shipping.CustomerBillingAddressEmpty"));
                }
                else
                {
                    order.ShippingAddressId = order.BillingAddressId;
                }
            }
            await _orderService.UpdateOrderAsync(order);

            // activity log
            if (order.ShippingMethod != lastShippingMethod)
            {
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderShippingMethod")
                                    , !string.IsNullOrEmpty(lastShippingMethod) ? lastShippingMethod : " "
                                    , !string.IsNullOrEmpty(order.ShippingMethod) ? order.ShippingMethod : " "
                                    , order.CustomOrderNumber), order);
            }

            //add a note
            await _orderService.InsertOrderNoteAsync(new OrderNote
            {
                OrderId = order.Id,
                Note = "Shipping method has been edited",
                DisplayToCustomer = false,
                CreatedOnUtc = DateTime.UtcNow
            });

            //await LogEditOrderAsync(order.Id);

            //prepare model
            model = await _orderModelFactory.PrepareOrderModelAsync(model, order);

            //selected card
            SaveSelectedCardName("order-billing-shipping", persistForTheNextRequest: false);

            return View(model);
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired(FormValueRequirement.StartsWith, "btnSaveOrderItem")]
        public virtual async Task<IActionResult> EditOrderItem(int id, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            //get order item identifier
            var orderItemId = 0;
            foreach (var formValue in form.Keys)
                if (formValue.StartsWith("btnSaveOrderItem", StringComparison.InvariantCultureIgnoreCase))
                    orderItemId = Convert.ToInt32(formValue["btnSaveOrderItem".Length..]);

            var orderItem = await _orderService.GetOrderItemByIdAsync(orderItemId)
                ?? throw new ArgumentException("No order item found with the specified id");

            if (!decimal.TryParse(form["pvUnitPriceInclTax" + orderItemId], out var unitPriceInclTax))
                unitPriceInclTax = orderItem.UnitPriceInclTax;
            if (!decimal.TryParse(form["pvUnitPriceExclTax" + orderItemId], out var unitPriceExclTax))
                unitPriceExclTax = orderItem.UnitPriceExclTax;
            if (!int.TryParse(form["pvQuantity" + orderItemId], out var quantity))
                quantity = orderItem.Quantity;
            if (!decimal.TryParse(form["pvDiscountInclTax" + orderItemId], out var discountInclTax))
                discountInclTax = orderItem.DiscountAmountInclTax;
            if (!decimal.TryParse(form["pvDiscountExclTax" + orderItemId], out var discountExclTax))
                discountExclTax = orderItem.DiscountAmountExclTax;
            if (!decimal.TryParse(form["pvPriceInclTax" + orderItemId], out var priceInclTax))
                priceInclTax = orderItem.PriceInclTax;
            if (!decimal.TryParse(form["pvPriceExclTax" + orderItemId], out var priceExclTax))
                priceExclTax = orderItem.PriceExclTax;

            var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

            if (quantity > 0)
            {
                var qtyDifference = orderItem.Quantity - quantity;

                if (!_orderSettings.AutoUpdateOrderTotalsOnEditingOrder)
                {
                    orderItem.UnitPriceInclTax = unitPriceInclTax;
                    orderItem.UnitPriceExclTax = unitPriceExclTax;
                    orderItem.Quantity = quantity;
                    orderItem.DiscountAmountInclTax = discountInclTax;
                    orderItem.DiscountAmountExclTax = discountExclTax;
                    orderItem.PriceInclTax = priceInclTax;
                    orderItem.PriceExclTax = priceExclTax;
                    await _orderService.UpdateOrderItemAsync(orderItem);
                }

                //adjust inventory
                await _productService.AdjustInventoryAsync(product, qtyDifference, orderItem.AttributesXml,
                    string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.EditOrder"), order.Id));
            }
            else
            {
                //adjust inventory
                await _productService.AdjustInventoryAsync(product, orderItem.Quantity, orderItem.AttributesXml,
                    string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.DeleteOrderItem"), order.Id));

                //delete item
                await _orderService.DeleteOrderItemAsync(orderItem);
            }

            //update order totals
            var updateOrderParameters = new UpdateOrderParameters(order, orderItem)
            {
                PriceInclTax = unitPriceInclTax,
                PriceExclTax = unitPriceExclTax,
                DiscountAmountInclTax = discountInclTax,
                DiscountAmountExclTax = discountExclTax,
                SubTotalInclTax = priceInclTax,
                SubTotalExclTax = priceExclTax,
                Quantity = quantity
            };
            await _orderProcessingService.UpdateOrderTotalsAsync(updateOrderParameters);

            //add a note
            await _orderService.InsertOrderNoteAsync(new OrderNote
            {
                OrderId = order.Id,
                Note = "Order item has been edited",
                DisplayToCustomer = false,
                CreatedOnUtc = DateTime.UtcNow
            });

            //await LogEditOrderAsync(order.Id);

            //prepare model
            var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

            foreach (var warning in updateOrderParameters.Warnings)
                _notificationService.WarningNotification(warning);

            //selected card
            SaveSelectedCardName("order-products", persistForTheNextRequest: false);

            return View(model);
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired(FormValueRequirement.StartsWith, "btnDeleteOrderItem")]
        public virtual async Task<IActionResult> DeleteOrderItem(int id, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id });

            //get order item identifier
            var orderItemId = 0;
            foreach (var formValue in form.Keys)
                if (formValue.StartsWith("btnDeleteOrderItem", StringComparison.InvariantCultureIgnoreCase))
                    orderItemId = Convert.ToInt32(formValue["btnDeleteOrderItem".Length..]);

            var orderItem = await _orderService.GetOrderItemByIdAsync(orderItemId)
                ?? throw new ArgumentException("No order item found with the specified id");

            if ((await _giftCardService.GetGiftCardsByPurchasedWithOrderItemIdAsync(orderItem.Id)).Any())
            {
                //we cannot delete an order item with associated gift cards
                //a store owner should delete them first

                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Orders.OrderItem.DeleteAssociatedGiftCardRecordError"));

                //selected card
                SaveSelectedCardName("order-products", persistForTheNextRequest: false);

                return View(model);
            }
            else
            {
                var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

                await DeleteBundleOrderItems(product, orderItem, order);
                //adjust inventory
                await _productService.AdjustInventoryAsync(product, orderItem.Quantity, orderItem.AttributesXml,
                    string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.DeleteOrderItem"), order.Id));

                //delete item
                await _orderService.DeleteOrderItemAsync(orderItem);

                var productItem = await _productService.GetProductByIdAsync(orderItem.ProductId);
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.DeleteProductFromOrderDetails")
                                    , !string.IsNullOrEmpty(productItem.Name) ? productItem.Name : ""
                                    , order.CustomOrderNumber), order);

                //update order totals
                var updateOrderParameters = new UpdateOrderParameters(order, orderItem);
                await _orderProcessingService.UpdateOrderTotalsAsync(updateOrderParameters);

                //add a note
                var customer = await _workContext.GetCurrentCustomerAsync();

                // we need the order customer for calculating the correct CC point 
                var orderCustomer = await _customerService.GetCustomerByIdAsync(order.CustomerId);
                // we have to update customers' customer club point if an OrderItem being deleted. So, we get the product's CC point below
                if (orderItem.Quantity != 0)
                    await _customerClubService.DecreaseClubPointsOnOrderItemDeletion(orderCustomer, orderItem, orderItem.Quantity);

                await _orderService.InsertOrderNoteAsync(new OrderNote
                {
                    OrderId = order.Id,
                    Note = string.Format(await _localizationService.GetResourceAsync("Admin.Order.ItemDeleted"), customer.Username),
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });

                //prepare model
                var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

                foreach (var warning in updateOrderParameters.Warnings)
                    _notificationService.WarningNotification(warning);

                //selected card
                SaveSelectedCardName("order-products", persistForTheNextRequest: false);

                return View(model);
            }
        }
        protected virtual async Task DeleteBundleOrderItems(Product product, OrderItem orderItem, Order order)
        {
            if (product.Forced && product.FestivalId.HasValue)
            {
                var childOrderItems = (await _orderService.GetOrderItemsAsync(orderItem.OrderId)).Where(oi => oi.BundleParentId == orderItem.Id);
                foreach (var childOrderItem in childOrderItems)
                {
                    var childProduct = await _productService.GetProductByIdAsync(childOrderItem.ProductId);
                    await _productService.AdjustInventoryAsync(childProduct, childOrderItem.Quantity, childOrderItem.AttributesXml,
                string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.DeleteOrderItem"), order.Id));

                    //delete item
                    await _orderService.DeleteOrderItemAsync(childOrderItem);
                }
            }
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired(FormValueRequirement.StartsWith, "btnResetDownloadCount")]
        public virtual async Task<IActionResult> ResetDownloadCount(int id, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //get order item identifier
            var orderItemId = 0;
            foreach (var formValue in form.Keys)
                if (formValue.StartsWith("btnResetDownloadCount", StringComparison.InvariantCultureIgnoreCase))
                    orderItemId = Convert.ToInt32(formValue["btnResetDownloadCount".Length..]);

            var orderItem = await _orderService.GetOrderItemByIdAsync(orderItemId)
                ?? throw new ArgumentException("No order item found with the specified id");

            //ensure a vendor has access only to his products 
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToProductAsync(orderItem))
                return RedirectToAction("List");

            orderItem.DownloadCount = 0;
            await _orderService.UpdateOrderItemAsync(orderItem);
            //await LogEditOrderAsync(order.Id);

            //prepare model
            var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

            //selected card
            SaveSelectedCardName("order-products", persistForTheNextRequest: false);

            return View(model);
        }

        [HttpPost, ActionName("Edit")]
        [FormValueRequired(FormValueRequirement.StartsWith, "btnPvActivateDownload")]
        public virtual async Task<IActionResult> ActivateDownloadItem(int id, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //get order item identifier
            var orderItemId = 0;
            foreach (var formValue in form.Keys)
                if (formValue.StartsWith("btnPvActivateDownload", StringComparison.InvariantCultureIgnoreCase))
                    orderItemId = Convert.ToInt32(formValue["btnPvActivateDownload".Length..]);

            var orderItem = await _orderService.GetOrderItemByIdAsync(orderItemId)
                ?? throw new ArgumentException("No order item found with the specified id");

            //ensure a vendor has access only to his products 
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToProductAsync(orderItem))
                return RedirectToAction("List");

            orderItem.IsDownloadActivated = !orderItem.IsDownloadActivated;
            await _orderService.UpdateOrderItemAsync(orderItem);

            //await LogEditOrderAsync(order.Id);

            //prepare model
            var model = await _orderModelFactory.PrepareOrderModelAsync(null, order);

            //selected card
            SaveSelectedCardName("order-products", persistForTheNextRequest: false);
            return View(model);
        }

        public virtual async Task<IActionResult> UploadLicenseFilePopup(int id, int orderItemId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //try to get an order item with the specified id
            var orderItem = await _orderService.GetOrderItemByIdAsync(orderItemId)
                ?? throw new ArgumentException("No order item found with the specified id");

            var product = await _productService.GetProductByIdAsync(orderItem.ProductId)
                ?? throw new ArgumentException("No product found with the specified order item id");

            if (!product.IsDownload)
                throw new ArgumentException("Product is not downloadable");

            //ensure a vendor has access only to his products 
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToProductAsync(orderItem))
                return RedirectToAction("List");

            //prepare model
            var model = await _orderModelFactory.PrepareUploadLicenseModelAsync(new UploadLicenseModel(), order, orderItem);

            return View(model);
        }

        [HttpPost]
        [FormValueRequired("uploadlicense")]
        public virtual async Task<IActionResult> UploadLicenseFilePopup(UploadLicenseModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(model.OrderId);
            if (order == null)
                return RedirectToAction("List");

            var orderItem = await _orderService.GetOrderItemByIdAsync(model.OrderItemId)
                ?? throw new ArgumentException("No order item found with the specified id");

            //ensure a vendor has access only to his products 
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToProductAsync(orderItem))
                return RedirectToAction("List");

            //attach license
            if (model.LicenseDownloadId > 0)
                orderItem.LicenseDownloadId = model.LicenseDownloadId;
            else
                orderItem.LicenseDownloadId = null;

            await _orderService.UpdateOrderItemAsync(orderItem);

            //await LogEditOrderAsync(order.Id);

            //success
            ViewBag.RefreshPage = true;

            return View(model);
        }

        [HttpPost, ActionName("UploadLicenseFilePopup")]
        [FormValueRequired("deletelicense")]
        public virtual async Task<IActionResult> DeleteLicenseFilePopup(UploadLicenseModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(model.OrderId);
            if (order == null)
                return RedirectToAction("List");

            var orderItem = await _orderService.GetOrderItemByIdAsync(model.OrderItemId)
                ?? throw new ArgumentException("No order item found with the specified id");

            //ensure a vendor has access only to his products 
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToProductAsync(orderItem))
                return RedirectToAction("List");

            //attach license
            orderItem.LicenseDownloadId = null;

            await _orderService.UpdateOrderItemAsync(orderItem);

            //await LogEditOrderAsync(order.Id);

            //success
            ViewBag.RefreshPage = true;

            return View(model);
        }

        public virtual async Task<IActionResult> AddProductToOrder(int orderId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id = orderId });

            //prepare model
            var model = await _orderModelFactory.PrepareAddProductToOrderSearchModelAsync(new AddProductToOrderSearchModel(), order);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AddProductToOrder(AddProductToOrderSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(searchModel.OrderId)
                ?? throw new ArgumentException("No order found with the specified id");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return Content(string.Empty);

            //prepare model
            var model = await _orderModelFactory.PrepareAddProductToOrderListModelAsync(searchModel, order);

            return Json(model);
        }

        public virtual async Task<IActionResult> AddProductToOrderDetails(int orderId, int productId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(orderId)
                ?? throw new ArgumentException("No order found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId)
                ?? throw new ArgumentException("No product found with the specified id");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id = orderId });

            //prepare model
            var model = await _orderModelFactory.PrepareAddProductToOrderModelAsync(new AddProductToOrderModel(), order, product);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AddProductToOrderDetails(int orderId, int productId, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id = orderId });

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(orderId)
                ?? throw new ArgumentException("No order found with the specified id");

            //try to get a product with the specified id
            var product = await _productService.GetProductByIdAsync(productId)
                ?? throw new ArgumentException("No product found with the specified id");

            //try to get a customer with the specified id
            var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId)
                ?? throw new ArgumentException("No customer found with the specified id");

            //basic properties
            decimal.TryParse(form["UnitPriceInclTax"], out var unitPriceInclTax);
            decimal.TryParse(form["UnitPriceExclTax"], out var unitPriceExclTax);
            int.TryParse(form["Quantity"], out var quantity);
            decimal.TryParse(form["SubTotalInclTax"], out var priceInclTax);
            decimal.TryParse(form["SubTotalExclTax"], out var priceExclTax);

            //warnings
            var warnings = new List<string>();

            //attributes
            var attributesXml = await _productAttributeParser.ParseProductAttributesAsync(product, form, warnings);

            //rental product
            ProductAttributeParserExtensions.ParseRentalDates(product, form, out var rentalStartDate, out var rentalEndDate);

            //warnings
            warnings.AddRange(await _shoppingCartService.GetShoppingCartItemAttributeWarningsAsync(customer, ShoppingCartType.ShoppingCart, product, quantity, attributesXml));
            warnings.AddRange(await _shoppingCartService.GetShoppingCartItemGiftCardWarningsAsync(ShoppingCartType.ShoppingCart, product, attributesXml));
            warnings.AddRange(await _shoppingCartService.GetRentalProductWarningsAsync(product, rentalStartDate, rentalEndDate));
            if (!warnings.Any())
            {
                //no errors

                //attributes
                var attributeDescription = await _productAttributeFormatter.FormatAttributesAsync(product, attributesXml, customer);

                //weight
                var itemWeight = await _shippingService.GetShoppingCartItemWeightAsync(product, attributesXml);

                //save item
                var orderItem = new OrderItem
                {
                    OrderItemGuid = Guid.NewGuid(),
                    OrderId = order.Id,
                    ProductId = product.Id,
                    UnitPriceInclTax = unitPriceInclTax,
                    UnitPriceExclTax = unitPriceExclTax,
                    PriceInclTax = priceInclTax,
                    PriceExclTax = priceExclTax,
                    OriginalProductCost = await _priceCalculationService.GetProductCostAsync(product, attributesXml),
                    AttributeDescription = attributeDescription,
                    AttributesXml = attributesXml,
                    Quantity = quantity,
                    DiscountAmountInclTax = decimal.Zero,
                    DiscountAmountExclTax = decimal.Zero,
                    DownloadCount = 0,
                    IsDownloadActivated = false,
                    LicenseDownloadId = 0,
                    ItemWeight = itemWeight,
                    RentalStartDateUtc = rentalStartDate,
                    RentalEndDateUtc = rentalEndDate
                };

                await _orderService.InsertOrderItemAsync(orderItem);

                //adjust inventory
                await _productService.AdjustInventoryAsync(product, -orderItem.Quantity, orderItem.AttributesXml,
                    string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.EditOrder"), order.Id));

                //update order totals
                var updateOrderParameters = new UpdateOrderParameters(order, orderItem)
                {
                    PriceInclTax = unitPriceInclTax,
                    PriceExclTax = unitPriceExclTax,
                    SubTotalInclTax = priceInclTax,
                    SubTotalExclTax = priceExclTax,
                    Quantity = quantity
                };
                await _orderProcessingService.UpdateOrderTotalsAsync(updateOrderParameters);

                // we have to update customers' customer club point if an OrderItem being added. So, we do as below
                var newOrderItemProduct = await _productService.GetProductByIdAsync(productId);
                if (newOrderItemProduct != null)
                    await _customerClubService.IncreaseClubPointsOnOrderItemAddition(customer, newOrderItemProduct, quantity);

                //add a note
                await _orderService.InsertOrderNoteAsync(new OrderNote
                {
                    OrderId = order.Id,
                    Note = "A new order item has been added",
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });

                // activity log 
                var newAddedProduct = await _productService.GetProductByIdAsync(productId);
                if (!string.IsNullOrEmpty(newAddedProduct.Name))
                {
                    await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.AddProductToOrderDetails")
                                    , newAddedProduct.Id
                                    , newAddedProduct.Name
                                    , order.CustomOrderNumber), order);
                }

                //gift cards
                if (product.IsGiftCard)
                {
                    _productAttributeParser.GetGiftCardAttribute(
                        attributesXml, out var recipientName, out var recipientEmail, out var senderName, out var senderEmail, out var giftCardMessage);

                    for (var i = 0; i < orderItem.Quantity; i++)
                    {
                        var gc = new GiftCard
                        {
                            GiftCardType = product.GiftCardType,
                            PurchasedWithOrderItemId = orderItem.Id,
                            Amount = unitPriceExclTax,
                            IsGiftCardActivated = false,
                            GiftCardCouponCode = _giftCardService.GenerateGiftCardCode(),
                            RecipientName = recipientName,
                            RecipientEmail = recipientEmail,
                            SenderName = senderName,
                            SenderEmail = senderEmail,
                            Message = giftCardMessage,
                            IsRecipientNotified = false,
                            CreatedOnUtc = DateTime.UtcNow
                        };
                        await _giftCardService.InsertGiftCardAsync(gc);
                    }
                }

                //redirect to order details page
                foreach (var warning in updateOrderParameters.Warnings)
                    _notificationService.WarningNotification(warning);

                //selected card
                SaveSelectedCardName("order-products");
                return RedirectToAction("Edit", "Order", new { id = order.Id });
            }

            //prepare model
            var model = await _orderModelFactory.PrepareAddProductToOrderModelAsync(new AddProductToOrderModel(), order, product);
            model.Warnings.AddRange(warnings);

            return View(model);
        }

        #endregion

        #endregion

        #region Addresses

        public virtual async Task<IActionResult> AddressEdit(int addressId, int orderId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id = orderId });

            //try to get an address with the specified id
            var address = await _addressService.GetAddressByIdAsync(addressId)
                ?? throw new ArgumentException("No address found with the specified id", nameof(addressId));

            //prepare model
            var model = await _orderModelFactory.PrepareOrderAddressModelAsync(new OrderAddressModel(), order, address);

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AddressEdit(OrderAddressModel model, IFormCollection form)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(model.OrderId);
            if (order == null)
                return RedirectToAction("List");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id = order.Id });

            //try to get an address with the specified id
            var address = await _addressService.GetAddressByIdAsync(model.Address.Id)
                ?? throw new ArgumentException("No address found with the specified id");

            Address lastAddress = new Address
            {
                Address1 = address.Address1,
                Address2 = address.Address2,
                City = address.City,
                Company = address.Company,
                FirstName = address.FirstName,
                LastName = address.LastName,
                County = address.County,
                NationalCode = address.NationalCode,
                CitizenCode = address.CitizenCode,
                ZipPostalCode = address.ZipPostalCode,
                Zone = address.Zone
            };

            //custom address attributes
            var customAttributes = await _addressAttributeParser.ParseCustomAddressAttributesAsync(form);
            var customAttributeWarnings = await _addressAttributeParser.GetAttributeWarningsAsync(customAttributes);
            foreach (var error in customAttributeWarnings)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            if (!string.IsNullOrEmpty(model.Address.NationalCode))
            {
                model.Address.NationalCode = CommonHelper.ToEnglishNumber(model.Address.NationalCode);

                if (!CommonHelper.IsValidNationalCode(model.Address.NationalCode))
                {
                    ModelState.AddModelError(string.Empty, await _localizationService.GetResourceAsync("Account.CustomerInformation.InvalidNationalCodeFormat"));
                }
            }

            if (string.IsNullOrEmpty(model.Address.NationalCode) && !string.IsNullOrEmpty(model.Address.CitizenCode))
            {
                model.Address.CitizenCode = CommonHelper.ToEnglishNumber(model.Address.CitizenCode);

                if (!CommonHelper.IsValidNationalCode(model.Address.CitizenCode))
                {
                    ModelState.AddModelError(string.Empty, await _localizationService.GetResourceAsync("Account.CustomerInformation.InvalidCitizenCodeFormat"));
                }
            }

            if (ModelState.IsValid)
            {
                address = model.Address.ToEntity(address);
                address.CitizenCode = (string.IsNullOrEmpty(model.Address.NationalCode)) ? model.Address.CitizenCode : null;
                address.CustomAttributes = customAttributes;
                await _addressService.UpdateAddressAsync(address);
                // activity log 
                await LogEditOrderAsync(order, null, lastAddress);


                //add a note
                await _orderService.InsertOrderNoteAsync(new OrderNote
                {
                    OrderId = order.Id,
                    Note = "Address has been edited",
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });

                //await LogEditOrderAsync(order.Id);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Customers.Customers.Addresses.Updated"));

                return RedirectToAction("AddressEdit", new { addressId = model.Address.Id, orderId = model.OrderId });
            }

            //prepare model
            model = await _orderModelFactory.PrepareOrderAddressModelAsync(model, order, address);

            //if we got this far, something failed, redisplay form
            return View(model);
        }

        #endregion

        #region Shipments

        public virtual async Task<IActionResult> ShipmentList()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //prepare model
            var model = await _orderModelFactory.PrepareShipmentSearchModelAsync(new ShipmentSearchModel());

            return View(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ShipmentListSelect(ShipmentSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _orderModelFactory.PrepareShipmentListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ShipmentsByOrder(OrderShipmentSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(searchModel.OrderId)
                ?? throw new ArgumentException("No order found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToOrderAsync(order))
                return Content(string.Empty);

            //prepare model
            var model = await _orderModelFactory.PrepareOrderShipmentListModelAsync(searchModel, order);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> ShipmentsItemsByShipmentId(ShipmentItemSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(searchModel.ShipmentId)
                ?? throw new ArgumentException("No shipment found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return Content(string.Empty);

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(shipment.OrderId)
                ?? throw new ArgumentException("No order found with the specified id");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToOrderAsync(order))
                return Content(string.Empty);

            //prepare model
            searchModel.SetGridPageSize();
            var model = await _orderModelFactory.PrepareShipmentItemListModelAsync(searchModel, shipment);

            return Json(model);
        }

        public virtual async Task<IActionResult> AddShipment(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToOrderAsync(order))
                return RedirectToAction("List");

            //prepare model
            var model = await _orderModelFactory.PrepareShipmentModelAsync(new ShipmentModel(), null, order);

            return View(model);
        }

        [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
        [FormValueRequired("save", "save-continue")]
        public virtual async Task<IActionResult> AddShipment(ShipmentModel model, IFormCollection form, bool continueEditing)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(model.OrderId);
            if (order == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToOrderAsync(order))
                return RedirectToAction("List");

            var orderItems = await _orderService.GetOrderItemsAsync(order.Id, isShipEnabled: true);
            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                orderItems = await orderItems.WhereAwait(HasAccessToProductAsync).ToListAsync();
            }
            PersianCalendar pc = new PersianCalendar();
            var shipmentTrackingCustomCode = $"FBL-{pc.GetYear(order.CreatedOnUtc).ToString().Substring(2)}{pc.GetMonth(order.CreatedOnUtc)}{order.Id}";

            var shipment = new Shipment
            {
                OrderId = order.Id,
                TrackingNumber = shipmentTrackingCustomCode,
                DeliveryCode = CommonHelper.GenerateRandomDigitCode(6),
                TotalWeight = null,
                AdminComment = model.AdminComment,
                CreatedOnUtc = DateTime.UtcNow
            };

            var shipmentItems = new List<ShipmentItem>();

            decimal? totalWeight = null;

            foreach (var orderItem in orderItems)
            {
                var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

                //ensure that this product can be shipped (have at least one item to ship)
                var maxQtyToAdd = await _orderService.GetTotalNumberOfItemsCanBeAddedToShipmentAsync(orderItem);
                if (maxQtyToAdd <= 0)
                    continue;

                var qtyToAdd = 0; //parse quantity
                foreach (var formKey in form.Keys)
                    if (formKey.Equals($"qtyToAdd{orderItem.Id}", StringComparison.InvariantCultureIgnoreCase))
                    {
                        int.TryParse(form[formKey], out qtyToAdd);
                        break;
                    }

                var warehouseId = 0;
                if (product.ManageInventoryMethod == ManageInventoryMethod.ManageStock &&
                    product.UseMultipleWarehouses)
                {
                    //multiple warehouses supported
                    //warehouse is chosen by a store owner
                    foreach (var formKey in form.Keys)
                        if (formKey.Equals($"warehouse_{orderItem.Id}", StringComparison.InvariantCultureIgnoreCase))
                        {
                            int.TryParse(form[formKey], out warehouseId);
                            break;
                        }
                }
                else
                {
                    //multiple warehouses are not supported
                    warehouseId = product.WarehouseId;
                }

                //validate quantity
                if (qtyToAdd <= 0)
                    continue;
                if (qtyToAdd > maxQtyToAdd)
                    qtyToAdd = maxQtyToAdd;

                //ok. we have at least one item. let's create a shipment (if it does not exist)

                var orderItemTotalWeight = orderItem.ItemWeight * qtyToAdd;
                if (orderItemTotalWeight.HasValue)
                {
                    if (!totalWeight.HasValue)
                        totalWeight = 0;
                    totalWeight += orderItemTotalWeight.Value;
                }

                //create a shipment item
                shipmentItems.Add(new ShipmentItem
                {
                    OrderItemId = orderItem.Id,
                    Quantity = qtyToAdd,
                    WarehouseId = warehouseId
                });
            }

            //if we have at least one item in the shipment, then save it
            if (shipmentItems.Any())
            {
                shipment.TotalWeight = totalWeight;
                await _shipmentService.InsertShipmentAsync(shipment);

                foreach (var shipmentItem in shipmentItems)
                {
                    shipmentItem.ShipmentId = shipment.Id;
                    await _shipmentService.InsertShipmentItemAsync(shipmentItem);
                }

                //add a note
                await _orderService.InsertOrderNoteAsync(new OrderNote
                {
                    OrderId = order.Id,
                    Note = "A shipment has been added",
                    DisplayToCustomer = false,
                    CreatedOnUtc = DateTime.UtcNow
                });

                if (model.CanShip)
                    await _orderProcessingService.ShipAsync(shipment, true);

                if (model.CanShip && model.CanDeliver)
                    await _orderProcessingService.DeliverAsync(shipment, true);

                //await LogEditOrderAsync(order.Id);

                _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Orders.Shipments.Added"));
                return continueEditing
                        ? RedirectToAction("ShipmentDetails", new { id = shipment.Id })
                        : RedirectToAction("Edit", new { id = model.OrderId });
            }

            _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Orders.Shipments.NoProductsSelected"));

            return RedirectToAction("AddShipment", model);
        }

        public virtual async Task<IActionResult> ShipmentDetails(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null)
                return RedirectToAction("List");

            var order = await _orderService.GetOrderByIdAsync(shipment.OrderId);

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            //prepare model
            var model = await _orderModelFactory.PrepareShipmentModelAsync(null, shipment, order);

            return View(model);
        }

        [HttpPost, ActionName("ShipmentDetails")]
        [FormValueRequired("setposttrackingnumber")]
        public virtual async Task<IActionResult> SetPostTrackingNumber(ShipmentModel model)
        {
            bool isSendToCustomer = false;
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(model.Id);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            if (string.IsNullOrEmpty(model.PostTrackingNumber))
            {
                _notificationService.ErrorNotification
                    (await _localizationService.GetResourceAsync
                    ("Admin.Order.Shipment.Record.PostTrackingNumberIsEmpty"));

                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }

            //send sms to customer
            if (shipment.PostTrackingNumber != model.PostTrackingNumber)
            {
                isSendToCustomer = true;
            }


            shipment.PostTrackingNumber = model.PostTrackingNumber;
            await _shipmentService.UpdateShipmentAsync(shipment);

            if (isSendToCustomer)
                await _workflowSMSService.SendOrderPostTrackingNumberAsync(shipment);

            return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
        }

        [HttpPost, ActionName("ShipmentDetails")]
        [FormValueRequired("settipaxposttrackingnumber")]
        public virtual async Task<IActionResult> SetTipaxPostTrackingNumber(ShipmentModel model)
        {
            bool isSendToCustomer = false;
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(model.Id);
            if (shipment == null)
                return RedirectToAction("List");

            var order = await _orderService.GetOrderByIdAsync(shipment.OrderId);
            var lastTipaxPostTrackingNumber = shipment.TipaxPostTrackingNumber;

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            if (string.IsNullOrEmpty(model.TipaxPostTrackingNumber))
            {
                _notificationService.ErrorNotification
                    (await _localizationService.GetResourceAsync
                    ("Admin.Order.Shipment.Record.TipaxPostTrackingNumberIsEmpty"));

                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }

            // sending sms to customer for TIPAX Tracking number 
            if (shipment.TipaxPostTrackingNumber != model.TipaxPostTrackingNumber)
            {
                isSendToCustomer = true;
            }

            shipment.TipaxPostTrackingNumber = model.TipaxPostTrackingNumber;
            await _shipmentService.UpdateShipmentAsync(shipment);

            //activity log
            if (lastTipaxPostTrackingNumber != shipment.TipaxPostTrackingNumber)
            {
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderTrackingNumber")
                                    , !string.IsNullOrEmpty(lastTipaxPostTrackingNumber) ? lastTipaxPostTrackingNumber : " "
                                    , !string.IsNullOrEmpty(shipment.TipaxPostTrackingNumber) ? shipment.TipaxPostTrackingNumber : " "
                                    , order.CustomOrderNumber), order);
            }

            if (isSendToCustomer)
                await _workflowSMSService.SendOrderTipaxPostTrackingNumberAsync(shipment);

            return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
        }

        [HttpPost]
        public virtual async Task<IActionResult> DeleteShipment(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            foreach (var shipmentItem in await _shipmentService.GetShipmentItemsByShipmentIdAsync(shipment.Id))
            {
                var orderItem = await _orderService.GetOrderItemByIdAsync(shipmentItem.OrderItemId);
                if (orderItem == null)
                    continue;

                var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

                await _productService.ReverseBookedInventoryAsync(product, shipmentItem,
                    string.Format(await _localizationService.GetResourceAsync("Admin.StockQuantityHistory.Messages.DeleteShipment"), shipment.OrderId));
            }

            var orderId = shipment.OrderId;
            await _shipmentService.DeleteShipmentAsync(shipment);

            var order = await _orderService.GetOrderByIdAsync(orderId);
            //add a note
            await _orderService.InsertOrderNoteAsync(new OrderNote
            {
                OrderId = order.Id,
                Note = "A shipment has been deleted",
                DisplayToCustomer = false,
                CreatedOnUtc = DateTime.UtcNow
            });

            //await LogEditOrderAsync(order.Id);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Orders.Shipments.Deleted"));
            return RedirectToAction("Edit", new { id = orderId });
        }

        [HttpPost, ActionName("ShipmentDetails")]
        [FormValueRequired("settrackingnumber")]
        public virtual async Task<IActionResult> SetTrackingNumber(ShipmentModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(model.Id);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            var order = await _orderService.GetOrderByIdAsync(shipment.OrderId);
            var lastShipmentTrackingNumber = shipment.TrackingNumber;

            shipment.TrackingNumber = model.TrackingNumber;
            await _shipmentService.UpdateShipmentAsync(shipment);

            //activity log
            if (lastShipmentTrackingNumber != shipment.TrackingNumber)
            {
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.EditOrderTrackingNumber")
                                    , !string.IsNullOrEmpty(lastShipmentTrackingNumber) ? lastShipmentTrackingNumber : " "
                                    , !string.IsNullOrEmpty(shipment.TrackingNumber) ? shipment.TrackingNumber : " "
                                    , order.CustomOrderNumber), order);
            }

            return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
        }

        [HttpPost, ActionName("ShipmentDetails")]
        [FormValueRequired("setadmincomment")]
        public virtual async Task<IActionResult> SetShipmentAdminComment(ShipmentModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(model.Id);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            shipment.AdminComment = model.AdminComment;
            await _shipmentService.UpdateShipmentAsync(shipment);

            return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
        }

        [HttpPost, ActionName("ShipmentDetails")]
        [FormValueRequired("setasshipped")]
        public virtual async Task<IActionResult> SetAsShipped(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            try
            {
                await _orderProcessingService.ShipAsync(shipment, true);
                //await LogEditOrderAsync(shipment.OrderId);
                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }
            catch (Exception exc)
            {
                //error
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }
        }

        [HttpPost, ActionName("ShipmentDetails")]
        [FormValueRequired("saveshippeddate")]
        public virtual async Task<IActionResult> EditShippedDate(ShipmentModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(model.Id);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            try
            {
                if (!model.ShippedDateUtc.HasValue)
                {
                    throw new Exception("Enter shipped date");
                }

                shipment.ShippedDateUtc = model.ShippedDateUtc;
                await _shipmentService.UpdateShipmentAsync(shipment);
                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }
            catch (Exception exc)
            {
                //error
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }
        }

        [HttpPost, ActionName("ShipmentDetails")]
        [FormValueRequired("setasdelivered")]
        public virtual async Task<IActionResult> SetAsDelivered(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(id);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            try
            {
                await _orderProcessingService.DeliverAsync(shipment, true);
                // await LogEditOrderAsync(shipment.OrderId);
                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }
            catch (Exception exc)
            {
                //error
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }
        }

        [HttpPost, ActionName("ShipmentDetails")]
        [FormValueRequired("savedeliverydate")]
        public virtual async Task<IActionResult> EditDeliveryDate(ShipmentModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(model.Id);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            try
            {
                if (!model.DeliveryDateUtc.HasValue)
                {
                    throw new Exception("Enter delivery date");
                }

                shipment.DeliveryDateUtc = model.DeliveryDateUtc;
                await _shipmentService.UpdateShipmentAsync(shipment);
                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }
            catch (Exception exc)
            {
                //error
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("ShipmentDetails", new { id = shipment.Id });
            }
        }

        public virtual async Task<IActionResult> PdfPackagingSlip(int shipmentId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get a shipment with the specified id
            var shipment = await _shipmentService.GetShipmentByIdAsync(shipmentId);
            if (shipment == null)
                return RedirectToAction("List");

            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null && !await HasAccessToShipmentAsync(shipment))
                return RedirectToAction("List");

            var shipments = new List<Shipment>
            {
                shipment
            };

            byte[] bytes;
            await using (var stream = new MemoryStream())
            {
                await _pdfService.PrintPackagingSlipsToPdfAsync(stream, shipments, _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? 0 : (await _workContext.GetWorkingLanguageAsync()).Id);
                bytes = stream.ToArray();
            }

            return File(bytes, MimeTypes.ApplicationPdf, $"packagingslip_{shipment.Id}.pdf");
        }

        [HttpPost, ActionName("ShipmentList")]
        [FormValueRequired("exportpackagingslips-all")]
        public virtual async Task<IActionResult> PdfPackagingSlipAll(ShipmentSearchModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var startDateValue = model.StartDate == null ? null
                            : (DateTime?)_dateTimeHelper.ConvertToUtcTime(model.StartDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync());

            var endDateValue = model.EndDate == null ? null
                            : (DateTime?)_dateTimeHelper.ConvertToUtcTime(model.EndDate.Value, await _dateTimeHelper.GetCurrentTimeZoneAsync()).AddDays(1);

            //a vendor should have access only to his products
            var vendorId = 0;
            if (await _workContext.GetCurrentVendorAsync() != null)
                vendorId = (await _workContext.GetCurrentVendorAsync()).Id;

            //load shipments
            var shipments = await _shipmentService.GetAllShipmentsAsync(vendorId: vendorId,
                warehouseId: model.WarehouseId,
                shippingStateProvinceId: model.StateProvinceId,
                shippingStateId: model.CityId,
                shippingCounty: model.County,
                shippingCity: model.City,
                trackingNumber: model.TrackingNumber,
                loadNotShipped: model.LoadNotShipped,
                createdFromUtc: startDateValue,
                createdToUtc: endDateValue,
                customOrderNumber: null);

            //ensure that we at least one shipment selected
            if (!shipments.Any())
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("Admin.Orders.Shipments.NoShipmentsSelected"));
                return RedirectToAction("ShipmentList");
            }

            try
            {
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _pdfService.PrintPackagingSlipsToPdfAsync(stream, shipments, _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? 0 : (await _workContext.GetWorkingLanguageAsync()).Id);
                    bytes = stream.ToArray();
                }

                return File(bytes, MimeTypes.ApplicationPdf, "packagingslips.pdf");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("ShipmentList");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> PdfPackagingSlipSelected(string selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var shipments = new List<Shipment>();
            if (selectedIds != null)
            {
                var ids = selectedIds
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToArray();
                shipments.AddRange(await _shipmentService.GetShipmentsByIdsAsync(ids));
            }
            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                shipments = await shipments.WhereAwait(HasAccessToShipmentAsync).ToListAsync();
            }

            try
            {
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _pdfService.PrintPackagingSlipsToPdfAsync(stream, shipments, _orderSettings.GeneratePdfInvoiceInCustomerLanguage ? 0 : (await _workContext.GetWorkingLanguageAsync()).Id);
                    bytes = stream.ToArray();
                }

                return File(bytes, MimeTypes.ApplicationPdf, "packagingslips.pdf");
            }
            catch (Exception exc)
            {
                await _notificationService.ErrorNotificationAsync(exc);
                return RedirectToAction("ShipmentList");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> SetAsShippedSelected(ICollection<int> selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var shipments = new List<Shipment>();
            if (selectedIds != null)
            {
                shipments.AddRange(await _shipmentService.GetShipmentsByIdsAsync(selectedIds.ToArray()));
            }
            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                shipments = await shipments.WhereAwait(HasAccessToShipmentAsync).ToListAsync();
            }

            foreach (var shipment in shipments)
            {
                try
                {
                    await _orderProcessingService.ShipAsync(shipment, true);
                }
                catch
                {
                    //ignore any exception
                }
            }

            return Json(new { Result = true });
        }

        [HttpPost]
        public virtual async Task<IActionResult> SetAsDeliveredSelected(ICollection<int> selectedIds)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            var shipments = new List<Shipment>();
            if (selectedIds != null)
            {
                shipments.AddRange(await _shipmentService.GetShipmentsByIdsAsync(selectedIds.ToArray()));
            }
            //a vendor should have access only to his products
            if (await _workContext.GetCurrentVendorAsync() != null)
            {
                shipments = await shipments.WhereAwait(HasAccessToShipmentAsync).ToListAsync();
            }

            foreach (var shipment in shipments)
            {
                try
                {
                    await _orderProcessingService.DeliverAsync(shipment, true);
                }
                catch
                {
                    //ignore any exception
                }
            }

            return Json(new { Result = true });
        }

        #endregion

        #region Order notes

        [HttpPost]
        public virtual async Task<IActionResult> OrderNotesSelect(OrderNoteSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(searchModel.OrderId)
                ?? throw new ArgumentException("No order found with the specified id");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return Content(string.Empty);

            //prepare model
            var model = await _orderModelFactory.PrepareOrderNoteListModelAsync(searchModel, order);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> PaymentTransaction(PaymentTransactionSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return Content(string.Empty);

            //prepare model
            var model = await _paymentModelFactory.PaymentTransactionListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> OrderNoteAdd(int orderId, int downloadId, bool displayToCustomer, string message, bool sendSMSOrderNoteToCustomer)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            if (string.IsNullOrEmpty(message))
                return ErrorJson(await _localizationService.GetResourceAsync("Admin.Orders.OrderNotes.Fields.Note.Validation"));

            //try to get an order with the specified id
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return ErrorJson("Order cannot be loaded");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return ErrorJson("No access for vendors");

            var orderNote = new OrderNote
            {
                OrderId = order.Id,
                DisplayToCustomer = displayToCustomer,
                Note = message,
                DownloadId = downloadId,
                CreatedOnUtc = DateTime.UtcNow
            };

            await _orderService.InsertOrderNoteAsync(orderNote);

            if (!string.IsNullOrEmpty(message))
            {
                await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.AddOrderNote")
                                    , message
                                    , order.CustomOrderNumber), order);
            }

            //new order notification
            if (displayToCustomer)
            {
                //email
                await _workflowMessageService.SendNewOrderNoteAddedCustomerNotificationAsync(orderNote, (await _workContext.GetWorkingLanguageAsync()).Id);
            }

            if (sendSMSOrderNoteToCustomer)
            {
                await _workflowSMSService.SendNewOrderNoteAddedCustomerNotificationAsync(orderNote);
            }

            return Json(new { Result = true });
        }

        [HttpPost]
        public virtual async Task<IActionResult> OrderNoteDelete(int id, int orderId)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return AccessDeniedView();

            //try to get an order with the specified id
            _ = await _orderService.GetOrderByIdAsync(orderId)
                ?? throw new ArgumentException("No order found with the specified id");

            //a vendor does not have access to this functionality
            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("Edit", "Order", new { id = orderId });
            var order = await _orderService.GetOrderByIdAsync(orderId);
            //try to get an order note with the specified id
            var orderNote = await _orderService.GetOrderNoteByIdAsync(id)
                ?? throw new ArgumentException("No order note found with the specified id");

            await _customerActivityService.InsertActivityAsync("EditOrder",
                                    string.Format(await _localizationService.GetResourceAsync
                                    ("ActivityLog.EditOrder.OrderNoteDelete")
                                    , !string.IsNullOrEmpty(orderNote.Note) ? orderNote.Note : ""
                                    , order.CustomOrderNumber), order);

            await _orderService.DeleteOrderNoteAsync(orderNote);

            return new NullJsonResult();
        }

        #endregion

        #region Reports

        [HttpPost]
        public virtual async Task<IActionResult> BestsellersBriefReportByQuantityList(BestsellerBriefSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _orderModelFactory.PrepareBestsellerBriefListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> BestsellersBriefReportByAmountList(BestsellerBriefSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _orderModelFactory.PrepareBestsellerBriefListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> OrderAverageReportList(OrderAverageReportSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //a vendor doesn't have access to this report
            if (await _workContext.GetCurrentVendorAsync() != null)
                return Content(string.Empty);

            //prepare model
            var model = await _orderModelFactory.PrepareOrderAverageReportListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> OrderIncompleteReportList(OrderIncompleteReportSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return await AccessDeniedDataTablesJson();

            //a vendor doesn't have access to this report
            if (await _workContext.GetCurrentVendorAsync() != null)
                return Content(string.Empty);

            //prepare model
            var model = await _orderModelFactory.PrepareOrderIncompleteReportListModelAsync(searchModel);

            return Json(model);
        }

        public virtual async Task<IActionResult> LoadOrderStatistics(string period)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageOrders))
                return Content(string.Empty);

            //a vendor doesn't have access to this report
            if (await _workContext.GetCurrentVendorAsync() != null)
                return Content(string.Empty);

            var result = new List<object>();

            var tehranTz = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran");
            var pc = new PersianCalendar();
            var months = new[] { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند" };
            var nowDt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tehranTz);

            switch (period)
            {
                case "year":
                    var yearAgoDt = nowDt.AddMonths(-11);
                    var searchYearDateUser = new DateTime(yearAgoDt.Year, yearAgoDt.Month, 1);
                    for (var i = 0; i < 12; i++)
                    {
                        var fromUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(searchYearDateUser, DateTimeKind.Unspecified), tehranTz);
                        var toUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(searchYearDateUser.AddMonths(1), DateTimeKind.Unspecified), tehranTz);
                        var count = (await _orderService.SearchOrdersAsync(
                            createdFromUtc: fromUtc,
                            createdToUtc: toUtc,
                            pageIndex: 0,
                            pageSize: 1, getOnlyTotalCount: true)).TotalCount;
                        result.Add(new
                        {
                            date = $"{months[pc.GetMonth(searchYearDateUser) - 1]} {pc.GetYear(searchYearDateUser)}",
                            value = count
                        });

                        searchYearDateUser = searchYearDateUser.AddMonths(1);
                    }

                    break;
                case "month":
                    var monthAgoDt = nowDt.Date.AddDays(-29);
                    for (var i = 0; i < 30; i++)
                    {
                        var d = monthAgoDt.AddDays(i);
                        var fromUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(d, DateTimeKind.Unspecified), tehranTz);
                        var toUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(d.AddDays(1), DateTimeKind.Unspecified), tehranTz);
                        var count = (await _orderService.SearchOrdersAsync(
                            createdFromUtc: fromUtc,
                            createdToUtc: toUtc,
                            pageIndex: 0,
                            pageSize: 1, getOnlyTotalCount: true)).TotalCount;
                        result.Add(new
                        {
                            date = $"{pc.GetDayOfMonth(d)} {months[pc.GetMonth(d) - 1]}",
                            value = count
                        });
                    }

                    break;
                case "week":
                default:
                    var weekAgoDt = nowDt.Date.AddDays(-6);
                    for (var i = 0; i < 7; i++)
                    {
                        var d = weekAgoDt.AddDays(i);
                        var fromUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(d, DateTimeKind.Unspecified), tehranTz);
                        var toUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(d.AddDays(1), DateTimeKind.Unspecified), tehranTz);
                        var count = (await _orderService.SearchOrdersAsync(
                            createdFromUtc: fromUtc,
                            createdToUtc: toUtc,
                            pageIndex: 0,
                            pageSize: 1, getOnlyTotalCount: true)).TotalCount;
                        result.Add(new
                        {
                            date = $"{pc.GetDayOfMonth(d)} {months[pc.GetMonth(d) - 1]}",
                            value = count
                        });
                    }

                    break;
            }

            return Json(result);
        }

        #endregion
    }
}
