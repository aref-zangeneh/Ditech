using System.Text.RegularExpressions;
using API.Security;
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Guaranties;
using Domain.Entities.Media;
using Domain.Entities.Orders;
using Domain.Interfaces.Persistence;
using Framework.Invoices;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Settings.Orders;
using SharedKernel.Settings.Payment;

namespace API.Controllers;

/// <summary>
/// Provides official DaiTech Sales Invoice JSON and vector PDF download endpoints
/// for both authenticated/guest order owners and Administrators.
/// </summary>
[ApiController]
public class OrderInvoiceController : ControllerBase
{
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<OrderItem> _orderItemRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Guaranty> _guarantyRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IRepository<CustomerRole> _customerRoleRepository;
    private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
    private readonly IRepository<Address> _addressRepository;
    private readonly IRepository<GenericAttribute> _genericAttributeRepository;
    private readonly IRepository<GiftCardUsageHistory> _giftCardUsageRepository;
    private readonly IRepository<Setting> _settingRepository;
    private readonly IRepository<PictureBinary> _pictureBinaryRepository;
    private readonly IConfiguration _configuration;

    public OrderInvoiceController(
        IRepository<Order> orderRepository,
        IRepository<OrderItem> orderItemRepository,
        IRepository<Product> productRepository,
        IRepository<Guaranty> guarantyRepository,
        IRepository<Customer> customerRepository,
        IRepository<CustomerRole> customerRoleRepository,
        IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
        IRepository<Address> addressRepository,
        IRepository<GenericAttribute> genericAttributeRepository,
        IRepository<GiftCardUsageHistory> giftCardUsageRepository,
        IRepository<Setting> settingRepository,
        IRepository<PictureBinary> pictureBinaryRepository,
        IConfiguration configuration)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _productRepository = productRepository;
        _guarantyRepository = guarantyRepository;
        _customerRepository = customerRepository;
        _customerRoleRepository = customerRoleRepository;
        _customerRoleMappingRepository = customerRoleMappingRepository;
        _addressRepository = addressRepository;
        _genericAttributeRepository = genericAttributeRepository;
        _giftCardUsageRepository = giftCardUsageRepository;
        _settingRepository = settingRepository;
        _pictureBinaryRepository = pictureBinaryRepository;
        _configuration = configuration;
    }

    [HttpGet("/api/orders/{id:int}/invoice")]
    public async Task<IActionResult> GetOrderInvoiceJson(int id)
    {
        var (model, error) = await ResolveAuthorizedInvoiceAsync(id);
        if (error != null) return error;

        return Ok(new { invoice = model });
    }

    [HttpGet("/api/orders/{id:int}/invoice/pdf")]
    public async Task<IActionResult> DownloadOrderInvoicePdf(int id, [FromQuery] bool inline = false)
    {
        var (model, error) = await ResolveAuthorizedInvoiceAsync(id);
        if (error != null) return error;

        var pdfBytes = DaiTechInvoicePdfGenerator.GeneratePdf(model!);
        var safeNumber = Regex.Replace(model!.OrderNumber, @"[^A-Za-z0-9\-_]", "");
        if (string.IsNullOrWhiteSpace(safeNumber))
            safeNumber = model.OrderId.ToString();
        var fileName = $"DaiTech-Invoice-{safeNumber}.pdf";

        if (inline)
        {
            Response.Headers.ContentDisposition = $"inline; filename=\"{fileName}\"";
            return File(pdfBytes, "application/pdf");
        }

        return File(pdfBytes, "application/pdf", fileName);
    }

    private async Task<(DaiTechInvoiceModel? Model, IActionResult? Error)> ResolveAuthorizedInvoiceAsync(int orderId)
    {
        if (orderId <= 0)
            return (null, BadRequest(new { message = "شناسه سفارش نامعتبر است." }));

        var order = await _orderRepository.GetByIdAsync(orderId, includeDeleted: false);
        if (order == null || order.Deleted)
            return (null, NotFound(new { message = "سفارش مورد نظر یافت نشد." }));

        var (authorized, authError) = await AuthorizeOrderAccessAsync(order);
        if (!authorized)
            return (null, authError);

        // Load dynamic Seller Info from Setting
        var sellerSetting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == InvoiceSellerConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();
        var seller = InvoiceSellerConfig.DeserializeOrDefault(sellerSetting?.Value);

        byte[]? stampBytes = null;
        if (seller.StampPictureId.HasValue && seller.StampPictureId.Value > 0)
        {
            var bin = (await _pictureBinaryRepository.GetAllAsync(
                q => q.Where(b => b.PictureId == seller.StampPictureId.Value)))
                .FirstOrDefault();
            stampBytes = bin?.BinaryData;
        }

        // Load order customer, addresses, frozen snapshots, items, gift cards
        var customer = await _customerRepository.GetByIdAsync(order.CustomerId, includeDeleted: true);
        var billingAddress = order.BillingAddressId > 0
            ? await _addressRepository.GetByIdAsync(order.BillingAddressId, includeDeleted: false)
            : null;

        var shipAddrId = order.ShippingAddressId ?? order.PickupAddressId;
        var shippingAddress = shipAddrId.HasValue && shipAddrId.Value > 0
            ? await _addressRepository.GetByIdAsync(shipAddrId.Value, includeDeleted: false)
            : billingAddress;

        var orderAttrs = (await _genericAttributeRepository.GetAllAsync(
            q => q.Where(a => a.KeyGroup == OrderBillingSnapshot.OrderKeyGroup && a.EntityId == order.Id)))
            .ToList();

        var billingJson = orderAttrs.LastOrDefault(a => a.Key == OrderBillingSnapshot.GenericAttributeKey)?.Value;
        var billingSnapshot = OrderBillingSnapshot.Deserialize(billingJson);

        var payMetaJson = orderAttrs.LastOrDefault(a => a.Key == OrderPaymentMeta.GenericAttributeKey)?.Value;
        var paymentMeta = OrderPaymentMeta.Deserialize(payMetaJson);

        var paySetting = (await _settingRepository.GetAllAsync(
            q => q.Where(s => s.Name.ToLower() == PaymentMethodConfig.SettingKey && s.StoreId == 0),
            includeDeleted: false)).FirstOrDefault();
        var configuredPayMethods = PaymentMethodConfig.DeserializeOrDefault(paySetting?.Value);
        var matchedPayCfg = configuredPayMethods.FirstOrDefault(m =>
            m.SystemName.Equals(order.PaymentMethodSystemName, StringComparison.OrdinalIgnoreCase));

        var orderItems = (await _orderItemRepository.GetAllAsync(
            q => q.Where(oi => oi.OrderId == order.Id))).ToList();
        var productIds = orderItems.Select(oi => oi.ProductId).Distinct().ToList();
        var productsById = productIds.Count > 0
            ? (await _productRepository.GetAllAsync(
                q => q.Where(p => productIds.Contains(p.Id)),
                includeDeleted: true)).ToDictionary(p => p.Id)
            : new Dictionary<int, Product>();

        var allGuaranties = (await _guarantyRepository.GetAllAsync(q => q.Where(g => !g.IsDeleted))).ToList();
        var gById = allGuaranties.ToDictionary(g => g.Id);
        var guarantiesById = new Dictionary<int, string>();
        foreach (var g in allGuaranties)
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

        var itemTuples = new List<(OrderItem Item, Product? Product, string WarrantyName)>();
        foreach (var oi in orderItems)
        {
            productsById.TryGetValue(oi.ProductId, out var prod);
            var warranty = prod?.GuarantyId.HasValue == true && guarantiesById.TryGetValue(prod.GuarantyId.Value, out var gName)
                ? gName
                : string.Empty;
            itemTuples.Add((oi, prod, warranty));
        }

        var giftUsages = await _giftCardUsageRepository.GetAllAsync(
            q => q.Where(u => u.UsedWithOrderId == order.Id));
        var giftCardDiscount = giftUsages.Sum(u => u.UsedValue);

        var model = DaiTechInvoiceBuilder.Build(
            order,
            seller,
            stampBytes,
            customer,
            billingAddress,
            shippingAddress,
            billingSnapshot,
            paymentMeta,
            matchedPayCfg,
            itemTuples,
            giftCardDiscount);

        return (model, null);
    }

    private async Task<(bool Authorized, IActionResult? Error)> AuthorizeOrderAccessAsync(Order order)
    {
        // 1. Check Bearer JWT (Customer owner OR Admin)
        var bearerCustomerId = AuthTokenHelper.ValidateBearerHeader(Request, _configuration);
        if (bearerCustomerId.HasValue)
        {
            var customer = await _customerRepository.GetByIdAsync(bearerCustomerId.Value, includeDeleted: false);
            if (customer == null || customer.Deleted || !customer.Active)
                return (false, Unauthorized(new { message = "حساب کاربری معتبر نیست." }));

            if (order.CustomerId == customer.Id)
                return (true, null);

            // Check if Admin role
            var adminRoles = (await _customerRoleRepository.GetAllAsync(
                q => q.Where(r => r.SystemName == "Administrators" && r.Active)))
                .Select(r => r.Id)
                .ToHashSet();

            var mappings = await _customerRoleMappingRepository.GetAllAsync(
                q => q.Where(m => m.CustomerId == customer.Id));

            if (mappings.Any(m => adminRoles.Contains(m.CustomerRoleId)))
                return (true, null);

            return (false, StatusCode(StatusCodes.Status403Forbidden, new { message = "شما مجاز به مشاهده فاکتور این سفارش نیستید." }));
        }

        // 2. Fallback: Guest checkout owner via HMAC-signed HttpOnly cookie (never raw spoofable header)
        var signedGuestCookie = Request.Cookies["dt_guest_sid"];
        var verifiedGuestGuid = AuthTokenHelper.VerifyGuestToken(signedGuestCookie, _configuration);
        if (verifiedGuestGuid.HasValue)
        {
            var guestCustomer = (await _customerRepository.GetAllAsync(
                q => q.Where(c => c.CustomerGuid == verifiedGuestGuid.Value && !c.Deleted),
                includeDeleted: false)).FirstOrDefault();
            if (guestCustomer != null && guestCustomer.Id == order.CustomerId)
                return (true, null);

            return (false, StatusCode(StatusCodes.Status403Forbidden, new { message = "شما مجاز به مشاهده فاکتور این سفارش نیستید." }));
        }

        return (false, Unauthorized(new { message = "برای دریافت فاکتور، ورود به حساب کاربری الزامی است." }));
    }
}
