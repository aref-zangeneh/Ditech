using Application.Catalog.Interfaces;
using Application.Common.Interfaces;
using Application.Customers.Interfaces;
using Application.Directory.Interfaces;
using Application.Discounts.Interfaces;
using Application.Events.Messages;
using Application.Extensions.Events;
using Application.Helpers;
using Application.Html;
using Application.Localization.Interfaces;
using Application.Messages.Interfaces;
using Application.Messages.Tokens;
using Application.Orders.Interfaces;
using Application.Payments.Interfaces;
using Application.Seo;
using Application.Shipping;
using Application.Stores;
using Application.Vendors.Interfaces;
using Domain;
using Domain.Defaults;
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Discounts;
using Domain.Entities.Localization;
using Domain.Entities.Messages;
using Domain.Entities.Orders;
using Domain.Entities.Shipping;
using Domain.Entities.Shipping.Enums;
using Domain.Entities.Stores;
using Domain.Entities.Tax.Enums;
using Domain.Entities.Vendors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using SharedKernel.Defaults;
using SharedKernel.Enums;
using SharedKernel.Extensions.Events;
using SharedKernel.Infrastructure;
using SharedKernel.Settings;
using SharedKernel.Settings.Catalog;
using SharedKernel.Settings.Directory;
using SharedKernel.Settings.Messages;
using SharedKernel.Settings.Payment;
using SharedKernel.Settings.Tax;
using System.Net;
using System.Text;

namespace Application.Messages;

/// <summary>
/// Message token provider
/// </summary>
public partial class MessageTokenProvider : IMessageTokenProvider
{
    #region Fields

    private readonly CatalogSettings _catalogSettings;
    private readonly CurrencySettings _currencySettings;
    private readonly IActionContextAccessor _actionContextAccessor;
    private readonly IAddressAttributeFormatter _addressAttributeFormatter;
    private readonly IAddressService _addressService;
    private readonly IStateProvinceService _stateProvinceService;
    private readonly ICurrencyService _currencyService;
    private readonly ICustomerAttributeFormatter _customerAttributeFormatter;
    private readonly ICustomerService _customerService;
    private readonly IDateTimeHelper _dateTimeHelper;
    private readonly IEventPublisher _eventPublisher;
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly IGiftCardService _giftCardService;
    private readonly ILanguageService _languageService;
    private readonly ILocalizationService _localizationService;
    private readonly IOrderService _orderService;
    //private readonly IPaymentPluginManager _paymentPluginManager;
    private readonly IPaymentService _paymentService;
    private readonly IPriceFormatter _priceFormatter;
    private readonly IProductService _productService;
    private readonly IRewardPointService _rewardPointService;
    private readonly IShipmentService _shipmentService;
    private readonly ICityService _cityService;
    private readonly IStoreContext _storeContext;
    private readonly IStoreService _storeService;
    private readonly IUrlHelperFactory _urlHelperFactory;
    private readonly IUrlRecordService _urlRecordService;
    private readonly IVendorAttributeFormatter _vendorAttributeFormatter;
    private readonly IWorkContext _workContext;
    private readonly MessageTemplatesSettings _templatesSettings;
    private readonly PaymentSettings _paymentSettings;
    private readonly StoreInformationSettings _storeInformationSettings;
    private readonly TaxSettings _taxSettings;
    private readonly ICustomerClubService _customerClubService;
    private readonly IShippingService _shippingService;
    private Dictionary<string, IEnumerable<string>> _allowedTokens;

    #endregion

    #region Ctor

    public MessageTokenProvider(CatalogSettings catalogSettings,
        CurrencySettings currencySettings,
        IActionContextAccessor actionContextAccessor,
        IAddressAttributeFormatter addressAttributeFormatter,
        IAddressService addressService,
        IStateProvinceService stateProvinceService,
        ICurrencyService currencyService,
        ICustomerAttributeFormatter customerAttributeFormatter,
        ICustomerService customerService,
        IDateTimeHelper dateTimeHelper,
        IEventPublisher eventPublisher,
        IGenericAttributeService genericAttributeService,
        IGiftCardService giftCardService,
        ILanguageService languageService,
        ILocalizationService localizationService,
        IOrderService orderService,
        //IPaymentPluginManager paymentPluginManager,
        IPaymentService paymentService,
        IPriceFormatter priceFormatter,
        IProductService productService,
        IRewardPointService rewardPointService,
        IShipmentService shipmentService,
        ICityService cityService,
        IStoreContext storeContext,
        IStoreService storeService,
        IUrlHelperFactory urlHelperFactory,
        IUrlRecordService urlRecordService,
        IVendorAttributeFormatter vendorAttributeFormatter,
        IWorkContext workContext,
        MessageTemplatesSettings templatesSettings,
        PaymentSettings paymentSettings,
        StoreInformationSettings storeInformationSettings,
        TaxSettings taxSettings,
        ICustomerClubService customerClubService,
        IShippingService shippingService)
    {
        _catalogSettings = catalogSettings;
        _currencySettings = currencySettings;
        _actionContextAccessor = actionContextAccessor;
        _addressAttributeFormatter = addressAttributeFormatter;
        _addressService = addressService;
        _stateProvinceService = stateProvinceService;
        _currencyService = currencyService;
        _customerAttributeFormatter = customerAttributeFormatter;
        _customerService = customerService;
        _dateTimeHelper = dateTimeHelper;
        _eventPublisher = eventPublisher;
        _genericAttributeService = genericAttributeService;
        _giftCardService = giftCardService;
        _languageService = languageService;
        _localizationService = localizationService;
        _orderService = orderService;
        //_paymentPluginManager = paymentPluginManager;
        _paymentService = paymentService;
        _priceFormatter = priceFormatter;
        _productService = productService;
        _rewardPointService = rewardPointService;
        _shipmentService = shipmentService;
        _cityService = cityService;
        _storeContext = storeContext;
        _storeService = storeService;
        _urlHelperFactory = urlHelperFactory;
        _urlRecordService = urlRecordService;
        _vendorAttributeFormatter = vendorAttributeFormatter;
        _workContext = workContext;
        _templatesSettings = templatesSettings;
        _paymentSettings = paymentSettings;
        _storeInformationSettings = storeInformationSettings;
        _taxSettings = taxSettings;
        _customerClubService = customerClubService;
        _currencyService = currencyService;
        _shippingService = shippingService;
    }

    #endregion

    #region Allowed tokens

    /// <summary>
    /// Get all available tokens by token groups
    /// </summary>
    protected Dictionary<string, IEnumerable<string>> AllowedTokens
    {
        get
        {
            if (_allowedTokens != null)
                return _allowedTokens;

            _allowedTokens = new Dictionary<string, IEnumerable<string>>();

            //store tokens
            _allowedTokens.Add(TokenGroupNames.StoreTokens, new[]
            {
                    "%Store.Name%",
                    "%Store.URL%",
                    "%Store.Email%",
                    "%Store.CompanyName%",
                    "%Store.CompanyAddress%",
                    "%Store.CompanyPhoneNumber%",
                    "%Store.CompanyVat%",
                    "%Facebook.URL%",
                    "%Twitter.URL%",
                    "%YouTube.URL%"
                });

            //customer tokens
            _allowedTokens.Add(TokenGroupNames.CustomerTokens, new[]
            {
                    "%Customer.Email%",
                    "%Customer.Username%",
                    "%Customer.FullName%",
                    "%Customer.FirstName%",
                    "%Customer.LastName%",
                    "%Customer.VatNumber%",
                    "%Customer.VatNumberStatus%",
                    "%Customer.CustomAttributes%",
                    "%Customer.PasswordRecoveryURL%",
                    "%Customer.AccountActivationURL%",
                    "%Customer.EmailRevalidationURL%",
                    "%Wishlist.URLForCustomer%",
                    "%Customer.Discount.Value%",
                    "%Customer.Discount.ExpireDays%",
                    "%Customer.CustomerClub.FullName%",
                    "%Customer.CustomerClub.FirstName%",
                    "%Customer.CustomerClub.level%"
                });

            //order tokens
            _allowedTokens.Add(TokenGroupNames.OrderTokens, new[]
            {
                    "%Order.OrderNumber%",
                    "%Order.CustomerFullName%",
                    "%Order.CustomerEmail%",
                    "%Order.BillingFirstName%",
                    "%Order.BillingLastName%",
                    "%Order.BillingPhoneNumber%",
                    "%Order.BillingEmail%",
                    "%Order.BillingFaxNumber%",
                    "%Order.BillingCompany%",
                    "%Order.BillingAddress1%",
                    "%Order.BillingAddress2%",
                    "%Order.BillingCity%",
                    "%Order.BillingCounty%",
                    "%Order.BillingCity%",
                    "%Order.BillingZipPostalCode%",
                    "%Order.BillingStateProvince%",
                    "%Order.BillingCustomAttributes%",
                    "%Order.Shippable%",
                    "%Order.ShippingMethod%",
                    "%Order.ShippingFirstName%",
                    "%Order.ShippingLastName%",
                    "%Order.ShippingPhoneNumber%",
                    "%Order.ShippingEmail%",
                    "%Order.ShippingFaxNumber%",
                    "%Order.ShippingCompany%",
                    "%Order.ShippingAddress1%",
                    "%Order.ShippingAddress2%",
                    "%Order.ShippingCity%",
                    "%Order.ShippingCounty%",
                    "%Order.ShippingCity%",
                    "%Order.ShippingZipPostalCode%",
                    "%Order.ShippingStateProvince%",
                    "%Order.ShippingCustomAttributes%",
                    "%Order.PaymentMethod%",
                    "%Order.VatNumber%",
                    "%Order.CustomValues%",
                    "%Order.Product(s)%",
                    "%Order.HTMLEmail",
                    "%Order.CreatedOn%",
                    "%Order.OrderURLForCustomer%",
                    "%Order.PickupInStore%",
                    "%Order.OrderId%"
                });

            //shipment tokens
            _allowedTokens.Add(TokenGroupNames.ShipmentTokens, new[]
            {
                    "%Shipment.ShipmentNumber%",
                    "%Shipment.TrackingNumber%",
                    "%Shipment.TrackingNumberURL%",
                    "%Shipment.Product(s)%",
                    "%Shipment.URLForCustomer%",
                    "%Shipment.PostTrackingNumber%",
                    "%Shipment.CustomerShipmentTipaxPostTrackingNumberNotification%",
                    "%Shipment.OrderId%",
                    "%Customer.FirstName%"
                });

            //refunded order tokens
            _allowedTokens.Add(TokenGroupNames.RefundedOrderTokens, new[]
            {
                    "%Order.AmountRefunded%"
                });

            //order note tokens
            _allowedTokens.Add(TokenGroupNames.OrderNoteTokens, new[]
            {
                    "%Order.NewNoteText%",
                    "%Order.OrderNoteAttachmentUrl%"
                });

            //recurring payment tokens
            _allowedTokens.Add(TokenGroupNames.RecurringPaymentTokens, new[]
            {
                    "%RecurringPayment.ID%",
                    "%RecurringPayment.CancelAfterFailedPayment%",
                    "%RecurringPayment.RecurringPaymentType%"
                });

            //newsletter subscription tokens
            _allowedTokens.Add(TokenGroupNames.SubscriptionTokens, new[]
            {
                    "%NewsLetterSubscription.Email%",
                    "%NewsLetterSubscription.ActivationUrl%",
                    "%NewsLetterSubscription.DeactivationUrl%"
                });

            //product tokens
            _allowedTokens.Add(TokenGroupNames.ProductTokens, new[]
            {
                    "%Product.ID%",
                    "%Product.Name%",
                    "%Product.ShortDescription%",
                    "%Product.ProductURLForCustomer%",
                    "%Product.SKU%",
                    "%Product.StockQuantity%"
                });

            //return request tokens
            _allowedTokens.Add(TokenGroupNames.ReturnRequestTokens, new[]
            {
                    "%ReturnRequest.CustomNumber%",
                    "%ReturnRequest.OrderId%",
                    "%ReturnRequest.Product.Quantity%",
                    "%ReturnRequest.Product.Name%",
                    "%ReturnRequest.Reason%",
                    "%ReturnRequest.RequestedAction%",
                    "%ReturnRequest.CustomerComment%",
                    "%ReturnRequest.StaffNotes%",
                    "%ReturnRequest.Status%"
                });

            //forum tokens
            _allowedTokens.Add(TokenGroupNames.ForumTokens, new[]
            {
                    "%Forums.ForumURL%",
                    "%Forums.ForumName%"
                });

            //forum topic tokens
            _allowedTokens.Add(TokenGroupNames.ForumTopicTokens, new[]
            {
                    "%Forums.TopicURL%",
                    "%Forums.TopicName%"
                });

            //forum post tokens
            _allowedTokens.Add(TokenGroupNames.ForumPostTokens, new[]
            {
                    "%Forums.PostAuthor%",
                    "%Forums.PostBody%"
                });

            //private message tokens
            _allowedTokens.Add(TokenGroupNames.PrivateMessageTokens, new[]
            {
                    "%PrivateMessage.Subject%",
                    "%PrivateMessage.Text%"
                });

            //vendor tokens
            _allowedTokens.Add(TokenGroupNames.VendorTokens, new[]
            {
                    "%Vendor.Name%",
                    "%Vendor.Email%",
                    "%Vendor.VendorAttributes%"
                });

            //gift card tokens
            _allowedTokens.Add(TokenGroupNames.GiftCardTokens, new[]
            {
                    "%GiftCard.SenderName%",
                    "%GiftCard.SenderEmail%",
                    "%GiftCard.RecipientName%",
                    "%GiftCard.RecipientEmail%",
                    "%GiftCard.Amount%",
                    "%GiftCard.CouponCode%",
                    "%GiftCard.Message%"
                });

            //product review tokens
            _allowedTokens.Add(TokenGroupNames.ProductReviewTokens, new[]
            {
                    "%ProductReview.ProductName%",
                    "%ProductReview.Title%",
                    "%ProductReview.IsApproved%",
                    "%ProductReview.ReviewText%",
                    "%ProductReview.ReplyText%"
                });

            //attribute combination tokens
            _allowedTokens.Add(TokenGroupNames.AttributeCombinationTokens, new[]
            {
                    "%AttributeCombination.Formatted%",
                    "%AttributeCombination.SKU%",
                    "%AttributeCombination.StockQuantity%"
                });

            //blog comment tokens
            _allowedTokens.Add(TokenGroupNames.BlogCommentTokens, new[]
            {
                    "%BlogComment.BlogPostTitle%"
                });

            //news comment tokens
            _allowedTokens.Add(TokenGroupNames.NewsCommentTokens, new[]
            {
                    "%NewsComment.NewsTitle%"
                });

            //product back in stock tokens
            _allowedTokens.Add(TokenGroupNames.ProductBackInStockTokens, new[]
            {
                    "%BackInStockSubscription.ProductName%",
                    "%BackInStockSubscription.ProductUrl%"
                });

            //email a friend tokens
            _allowedTokens.Add(TokenGroupNames.EmailAFriendTokens, new[]
            {
                    "%EmailAFriend.PersonalMessage%",
                    "%EmailAFriend.Email%"
                });

            //wishlist to friend tokens
            _allowedTokens.Add(TokenGroupNames.WishlistToFriendTokens, new[]
            {
                    "%Wishlist.PersonalMessage%",
                    "%Wishlist.Email%"
                });

            //VAT validation tokens
            _allowedTokens.Add(TokenGroupNames.VatValidation, new[]
            {
                    "%VatValidationResult.Name%",
                    "%VatValidationResult.Address%"
                });

            //contact us tokens
            _allowedTokens.Add(TokenGroupNames.ContactUs, new[]
            {
                    "%ContactUs.SenderEmail%",
                    "%ContactUs.SenderName%",
                    "%ContactUs.Body%"
                });

            //contact vendor tokens
            _allowedTokens.Add(TokenGroupNames.ContactVendor, new[]
            {
                    "%ContactUs.SenderEmail%",
                    "%ContactUs.SenderName%",
                    "%ContactUs.Body%"
                });

            return _allowedTokens;
        }
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Convert a collection to a HTML table
    /// </summary>
    /// <param name="order">Order</param>
    /// <param name="languageId">Language identifier</param>
    /// <param name="vendorId">Vendor identifier (used to limit products by vendor</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the hTML table of products
    /// </returns>
    protected virtual async Task<string> ProductListToHtmlTableAsync(Order order, int languageId, int vendorId)
    {
        var language = await _languageService.GetLanguageByIdAsync(languageId);

        var sb = new StringBuilder();
        sb.AppendLine("<tr> <td dir=\"rtl\" align=\"left\" style=\"font-size:0px;padding:10px 25px;word-break:break-word;\"> <table 0=\"[object Object]\" 1=\"[object Object]\" 2=\"[object Object]\" border=\"0\" style=\"cellspacing:0;color:#000;font-family:'YekanMedium',sans-serif;font-size:13px;line-height:22px;table-layout:auto;width:100%;\"> <tr style=\"border-bottom:1px solid #ecedee;text-align:left;font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">");
        sb.AppendLine($"<th style=\"padding: 0 0 0 0px;border-bottom:1px solid #bababa;border-right: .5px solid #bababa;min-width: 30px;border-radius: 15PX;\" align=\"center\">{await _localizationService.GetResourceAsync("Messages.Order.Product(s).List", languageId)}</th>");
        sb.AppendLine($"<th style=\"padding: 0 0 0 0;border-bottom:1px solid #bababa;border-right: .5px solid #bababa;\" align=\"center\">{await _localizationService.GetResourceAsync("Messages.Order.Product(s).Product", languageId)}</th>");
        sb.AppendLine($"<th style=\"padding: 5px;border-bottom:1px solid #bababa;border-right: .5px solid #bababa;min-width: 30px;\" align=\"center\">{await _localizationService.GetResourceAsync("Messages.Order.Product(s).Quantity", languageId)}</th>");
        sb.AppendLine($"<th style=\"padding: 5px;border-bottom:1px solid #bababa;border-right: .5px solid #bababa;\" align=\"center\">{await _localizationService.GetResourceAsync("Messages.Order.Product(s).Fee", languageId)}</th>");
        sb.AppendLine($"<th style=\"padding: 5px;border-bottom:1px solid #bababa;border-right: .5px solid #bababa;min-width: 38px;\" align=\"center\">{await _localizationService.GetResourceAsync("Messages.Order.Product(s).Discount", languageId)}</th>");
        sb.AppendLine($"<th style=\"padding: 5px;border-bottom:1px solid #bababa;border-right: .5px solid #bababa;\" align=\"center\">{await _localizationService.GetResourceAsync("Messages.Order.Product(s).Total", languageId)}</th></tr>");

        var table = await _orderService.GetOrderItemsAsync(order.Id, vendorId: vendorId);
        for (var i = 0; i <= table.Count - 1; i++)
        {
            var orderItem = table[i];

            var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

            if (product == null)
                continue;

            //sb.AppendLine($"<div style=\"display:table-row-group;\"><div style=\"display:table-row;\">");
            //product name
            var productName = await _localizationService.GetLocalizedAsync(product, x => x.Name, languageId);

            sb.AppendLine($"<tr style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\" align=\"center\">");
            sb.AppendLine($"<td style=\"padding: 0 0 0 0;border-bottom:1px solid #bababa;\" align=\"center\">{i + 1}</td>");
            sb.AppendLine($"<td style=\"padding: 0 0 0 0;border-bottom:1px solid #bababa;;border-right: .5px solid #bababa;\" align=\"right\"><div style=\"margin-right: 3px;padding: 5px;\"><span>{WebUtility.HtmlEncode(productName)}</span>");

            ////add download link
            //if (await _orderService.IsDownloadAllowedAsync(orderItem))
            //{
            //    var downloadUrl  = await RouteUrlAsync(order.StoreId, "GetDownload", new { orderItemId = orderItem.OrderItemGuid });
            //    var downloadLink = $"<a class=\"link\" href=\"{downloadUrl}\">{await _localizationService.GetResourceAsync("Messages.Order.Product(s).Download", languageId)}</a>";
            //    sb.AppendLine("<br />");
            //    sb.AppendLine(downloadLink);
            //}
            ////add download link
            //if (await _orderService.IsLicenseDownloadAllowedAsync(orderItem))
            //{
            //    var licenseUrl  = await RouteUrlAsync(order.StoreId, "GetLicense", new { orderItemId = orderItem.OrderItemGuid });
            //    var licenseLink = $"<a class=\"link\" href=\"{licenseUrl}\">{await _localizationService.GetResourceAsync("Messages.Order.Product(s).License", languageId)}</a>";
            //    sb.AppendLine("<br />");
            //    sb.AppendLine(licenseLink);
            //}
            //attributes
            if (!string.IsNullOrEmpty(orderItem.AttributeDescription))
            {
                sb.AppendLine("<br />");
                sb.AppendLine(orderItem.AttributeDescription);
            }
            //rental info
            //if (product.IsRental)
            //{
            //    var rentalStartDate = orderItem.RentalStartDateUtc.HasValue
            //        ? _productService.FormatRentalDate(product, orderItem.RentalStartDateUtc.Value) : string.Empty;
            //    var rentalEndDate = orderItem.RentalEndDateUtc.HasValue
            //        ? _productService.FormatRentalDate(product, orderItem.RentalEndDateUtc.Value) : string.Empty;
            //    var rentalInfo = string.Format(await _localizationService.GetResourceAsync("Order.Rental.FormattedDate"),
            //        rentalStartDate, rentalEndDate);
            //    sb.AppendLine("<br />");
            //    sb.AppendLine(rentalInfo);
            //}
            //SKU
            if (_catalogSettings.ShowSkuOnProductDetailsPage)
            {
                var sku = await _productService.FormatSkuAsync(product, orderItem.AttributesXml);
                if (!string.IsNullOrEmpty(sku))
                {
                    sb.AppendLine("<br />");
                    sb.AppendLine(string.Format(await _localizationService.GetResourceAsync("Messages.Order.Product(s).SKU", languageId), WebUtility.HtmlEncode(sku)));
                }
            }

            sb.AppendLine("</div>");

            string unitPriceStr;
            if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
            {
                //including tax
                var unitPriceInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(orderItem.UnitPriceInclTax, order.CurrencyRate);
                unitPriceStr = await _priceFormatter.FormatPriceAsync(unitPriceInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);
            }
            else
            {
                //excluding tax
                var unitPriceExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(orderItem.UnitPriceExclTax, order.CurrencyRate);
                unitPriceStr = await _priceFormatter.FormatPriceAsync(unitPriceExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);
            }

            var orderItemQuantity = orderItem.Quantity.ToString();
            sb.AppendLine($"<td style=\"padding: 0 0 0 0;border-bottom:1px solid #bababa;min-width: 30px;\" align=\"centers\">{ConvertToPersianDigits(orderItemQuantity)}</td>");
            sb.AppendLine($"<td style=\"padding: 0 0 0 0;border-bottom:1px solid #bababa;\" align=\"center\">{ConvertToPersianDigits(string.Format("{0:n0}", unitPriceStr))}</td>");
            sb.AppendLine($"<td style=\"padding: 0 0 0 0;border-bottom:1px solid #bababa;\" align=\"center\">{ConvertToPersianDigits(string.Format("{0:n0}", orderItem.DiscountAmountInclTax))}</td>");

            string priceStr;
            if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
            {
                //including tax
                var priceInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(orderItem.PriceInclTax, order.CurrencyRate);
                priceStr = await _priceFormatter.FormatPriceAsync(priceInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);
            }
            else
            {
                //excluding tax
                var priceExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(orderItem.PriceExclTax, order.CurrencyRate);
                priceStr = await _priceFormatter.FormatPriceAsync(priceExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);
            }

            sb.AppendLine($"<td style=\"padding: 0 0 0 0;border-bottom:1px solid #bababa;\">{ConvertToPersianDigits(string.Format("{0:n0}", priceStr))}</td>");
            sb.AppendLine("</tr>");
        }


        //if (vendorId == 0)
        //{
        //    //we render checkout attributes and totals only for store owners (hide for vendors)

        //    if (!string.IsNullOrEmpty(order.CheckoutAttributeDescription))
        //    {
        //        sb.AppendLine("<tr><td style=\"text-align:right;\" colspan=\"1\">&nbsp;</td><td colspan=\"3\" style=\"text-align:right\">");
        //        sb.AppendLine(order.CheckoutAttributeDescription);
        //        sb.AppendLine("</td></tr>");
        //    }

        //    //totals
        //    await WriteTotalsAsync(order, language, sb);
        //}

        sb.AppendLine("</table></td></tr>");
        var result = sb.ToString();
        return result;
    }

    /// <summary>
    /// Write order totals
    /// </summary>
    /// <param name="order">Order</param>
    /// <param name="language">Language</param>
    /// <param name="sb">StringBuilder</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected virtual async Task WriteTotalsAsync(Order order, Language language, StringBuilder sb)
    {
        //subtotal
        string cusSubTotal;
        var displaySubTotalDiscount = false;
        var cusSubTotalDiscount = string.Empty;
        var languageId = language.Id;
        if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax && !_taxSettings.ForceTaxExclusionFromOrderSubtotal)
        {
            //including tax

            //subtotal
            var orderSubtotalInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderSubtotalInclTax, order.CurrencyRate);
            cusSubTotal = await _priceFormatter.FormatPriceAsync(orderSubtotalInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);
            //discount (applied to order subtotal)
            var orderSubTotalDiscountInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderSubTotalDiscountInclTax, order.CurrencyRate);
            if (orderSubTotalDiscountInclTaxInCustomerCurrency > decimal.Zero)
            {
                cusSubTotalDiscount = await _priceFormatter.FormatPriceAsync(-orderSubTotalDiscountInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);
                displaySubTotalDiscount = true;
            }
        }
        else
        {
            //excluding tax

            //subtotal
            var orderSubtotalExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderSubtotalExclTax, order.CurrencyRate);
            cusSubTotal = await _priceFormatter.FormatPriceAsync(orderSubtotalExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);
            //discount (applied to order subtotal)
            var orderSubTotalDiscountExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderSubTotalDiscountExclTax, order.CurrencyRate);
            if (orderSubTotalDiscountExclTaxInCustomerCurrency > decimal.Zero)
            {
                cusSubTotalDiscount = await _priceFormatter.FormatPriceAsync(-orderSubTotalDiscountExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);
                displaySubTotalDiscount = true;
            }
        }

        //shipping, payment method fee
        string cusShipTotal;
        string cusPaymentMethodAdditionalFee;
        var taxRates = new SortedDictionary<decimal, decimal>();
        var cusTaxTotal = string.Empty;
        var cusDiscount = string.Empty;
        if (order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
        {
            //including tax

            //shipping
            var orderShippingInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderShippingInclTax, order.CurrencyRate);
            cusShipTotal = await _priceFormatter.FormatShippingPriceAsync(orderShippingInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);
            //payment method additional fee
            var paymentMethodAdditionalFeeInclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.PaymentMethodAdditionalFeeInclTax, order.CurrencyRate);
            cusPaymentMethodAdditionalFee = await _priceFormatter.FormatPaymentMethodAdditionalFeeAsync(paymentMethodAdditionalFeeInclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, true);
        }
        else
        {
            //excluding tax

            //shipping
            var orderShippingExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderShippingExclTax, order.CurrencyRate);
            cusShipTotal = await _priceFormatter.FormatShippingPriceAsync(orderShippingExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);
            //payment method additional fee
            var paymentMethodAdditionalFeeExclTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.PaymentMethodAdditionalFeeExclTax, order.CurrencyRate);
            cusPaymentMethodAdditionalFee = await _priceFormatter.FormatPaymentMethodAdditionalFeeAsync(paymentMethodAdditionalFeeExclTaxInCustomerCurrency, true, order.CustomerCurrencyCode, languageId, false);
        }

        //shipping
        var displayShipping = order.ShippingStatus != ShippingStatus.ShippingNotRequired;

        //payment method fee
        var displayPaymentMethodFee = order.PaymentMethodAdditionalFeeExclTax > decimal.Zero;

        //tax
        bool displayTax;
        bool displayTaxRates;
        if (_taxSettings.HideTaxInOrderSummary && order.CustomerTaxDisplayType == TaxDisplayType.IncludingTax)
        {
            displayTax = false;
            displayTaxRates = false;
        }
        else
        {
            if (order.OrderTax == 0 && _taxSettings.HideZeroTax)
            {
                displayTax = false;
                displayTaxRates = false;
            }
            else
            {
                taxRates = new SortedDictionary<decimal, decimal>();
                foreach (var tr in _orderService.ParseTaxRates(order, order.TaxRates))
                    taxRates.Add(tr.Key, _currencyService.ConvertCurrency(tr.Value, order.CurrencyRate));

                displayTaxRates = _taxSettings.DisplayTaxRates && taxRates.Any();
                displayTax = !displayTaxRates;

                var orderTaxInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderTax, order.CurrencyRate);
                var taxStr = await _priceFormatter.FormatPriceAsync(orderTaxInCustomerCurrency, true, order.CustomerCurrencyCode,
                    false, languageId);
                cusTaxTotal = taxStr;
            }
        }

        //discount
        var displayDiscount = false;
        if (order.OrderDiscount > decimal.Zero)
        {
            var orderDiscountInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderDiscount, order.CurrencyRate);
            cusDiscount = await _priceFormatter.FormatPriceAsync(-orderDiscountInCustomerCurrency, true, order.CustomerCurrencyCode, false, languageId);
            displayDiscount = true;
        }

        //total
        var orderTotalInCustomerCurrency = _currencyService.ConvertCurrency(order.OrderTotal, order.CurrencyRate);
        var cusTotal = await _priceFormatter.FormatPriceAsync(orderTotalInCustomerCurrency, true, order.CustomerCurrencyCode, false, languageId);

        //subtotal
        sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{await _localizationService.GetResourceAsync("Messages.Order.SubTotal", languageId)}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{cusSubTotal}</strong></td></tr>");

        //discount (applied to order subtotal)
        if (displaySubTotalDiscount)
        {
            sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{await _localizationService.GetResourceAsync("Messages.Order.SubTotalDiscount", languageId)}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{cusSubTotalDiscount}</strong></td></tr>");
        }

        //shipping
        if (displayShipping)
        {
            sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{await _localizationService.GetResourceAsync("Messages.Order.Shipping", languageId)}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{cusShipTotal}</strong></td></tr>");
        }

        //payment method fee
        if (displayPaymentMethodFee)
        {
            var paymentMethodFeeTitle = await _localizationService.GetResourceAsync("Messages.Order.PaymentMethodAdditionalFee", languageId);
            sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{paymentMethodFeeTitle}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{cusPaymentMethodAdditionalFee}</strong></td></tr>");
        }

        //tax
        if (displayTax)
        {
            sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{await _localizationService.GetResourceAsync("Messages.Order.Tax", languageId)}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{cusTaxTotal}</strong></td></tr>");
        }

        if (displayTaxRates)
        {
            foreach (var item in taxRates)
            {
                var taxRate = string.Format(await _localizationService.GetResourceAsync("Messages.Order.TaxRateLine"),
                    _priceFormatter.FormatTaxRate(item.Key));
                var taxValue = await _priceFormatter.FormatPriceAsync(item.Value, true, order.CustomerCurrencyCode, false, languageId);
                sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{taxRate}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{taxValue}</strong></td></tr>");
            }
        }

        //discount
        if (displayDiscount)
        {
            sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{await _localizationService.GetResourceAsync("Messages.Order.TotalDiscount", languageId)}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{cusDiscount}</strong></td></tr>");
        }

        //gift cards
        foreach (var gcuh in await _giftCardService.GetGiftCardUsageHistoryAsync(order))
        {
            var giftCardText = string.Format(await _localizationService.GetResourceAsync("Messages.Order.GiftCardInfo", languageId),
                WebUtility.HtmlEncode((await _giftCardService.GetGiftCardByIdAsync(gcuh.GiftCardId))?.GiftCardCouponCode));
            var giftCardAmount = await _priceFormatter.FormatPriceAsync(-_currencyService.ConvertCurrency(gcuh.UsedValue, order.CurrencyRate), true, order.CustomerCurrencyCode,
                false, languageId);
            sb.AppendLine($"<tr style=\"text-align:right;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{giftCardText}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{giftCardAmount}</strong></td></tr>");
        }

        //reward points
        if (order.RedeemedRewardPointsEntryId.HasValue && await _rewardPointService.GetRewardPointsHistoryEntryByIdAsync(order.RedeemedRewardPointsEntryId.Value) is RewardPointsHistory redeemedRewardPointsEntry)
        {
            var rpTitle = string.Format(await _localizationService.GetResourceAsync("Messages.Order.RewardPoints", languageId),
                -redeemedRewardPointsEntry.Points);
            var rpAmount = await _priceFormatter.FormatPriceAsync(-_currencyService.ConvertCurrency(redeemedRewardPointsEntry.UsedAmount, order.CurrencyRate), true,
                order.CustomerCurrencyCode, false, languageId);
            sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{rpTitle}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{rpAmount}</strong></td></tr>");
        }

        //total
        sb.AppendLine($"<tr style=\"text-align:right;border: 1px solid black;border-collapse:collapse;\"><td>&nbsp;</td><td colspan=\"2\" style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{await _localizationService.GetResourceAsync("Messages.Order.OrderTotal", languageId)}</strong></td> <td style=\"background-color: {_templatesSettings.Color3};padding:0.6em 0.4 em;\"><strong>{cusTotal}</strong></td></tr>");
    }

    /// <summary>
    /// Convert a collection to a HTML table
    /// </summary>
    /// <param name="shipment">Shipment</param>
    /// <param name="languageId">Language identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the hTML table of products
    /// </returns>
    protected virtual async Task<string> ProductListToHtmlTableAsync(Shipment shipment, int languageId, Order order)
    {
        var orderItems = await _orderService.GetOrderItemsAsync(order.Id);
        var sb = new StringBuilder();
        sb.AppendLine("<table style=\"width:100%;border-collapse:collapse;border-radius:10px!important;overflow:hidden;\">");
        sb.AppendLine($"<tr style=\"padding:10px;border: 1px solid black;border-collapse:collapse;\"><td style=\"border-left: 1px solid #bfbbc9;width:216px;border: 1px solid black;border-collapse:collapse;\">لیست</td><td style=\"border-left: 1px solid #bfbbc9;width:432px;border: 1px solid black;border-collapse:collapse;\">محصول</td><td style=\"border-left: 1px solid #bfbbc9;width:108px;border: 1px solid black;border-collapse:collapse;\">تعداد</td><td style=\"border-left: 1px solid #bfbbc9;width:108px;border: 1px solid black;border-collapse:collapse;\">فی</td><td style=\"border-left: 1px solid #bfbbc9;width:216px;border: 1px solid black;border-collapse:collapse;\">تخفیف</td><td style=\"width:216px;border: 1px solid black;border-collapse:collapse;\">قیمت کل</td></tr>");
        foreach (var item in orderItems)
        {
            var product = await _productService.GetProductByIdAsync(item.ProductId);
            sb.AppendLine($"<tr style=\"text-align:right;\"><td style=\"border-left: 1px solid #bfbbc9;width:216px;border: 1px solid black;border-collapse:collapse;\">{item.OrderId}</td><td style=\"border-left: 1px solid #bfbbc9;width:432px;border: 1px solid black;border-collapse:collapse;\">{product.Name}</td><td style=\"border-left: 1px solid #bfbbc9;width:108px;border: 1px solid black;border-collapse:collapse;\">{item.Quantity}</td><td style=\"border-left: 1px solid #bfbbc9;width:108px;border: 1px solid black;border-collapse:collapse;\">{item.UnitPriceInclTax}</td><td style=\"border-left: 1px solid #bfbbc9;width:216px;border: 1px solid black;border-collapse:collapse;\">{item.DiscountAmountInclTax}</td><td style=\"width:216px;border: 1px solid black;border-collapse:collapse;\">{item.PriceInclTax}</td></tr>");
        }

        sb.AppendLine($"<tr style=\"padding:10px;\"><td>نحوه‌ی ارسال:%Order.ShippingMethod%</td><td>روش پرداخت:%Order.PaymentMethod%</td></tr>");


        //address
        sb.AppendLine($"<tr style=\"padding:10px;\"><td>آدرس:خیابان ولیعصر,میدان ولیعصر,مجتمع تجارت ایرانیان,طبقه ۶ واحد ۴</td></tr>");
        sb.AppendLine($"<tr style=\"padding:10px;\"><td>تلفن:۰۲۱-۵۸۷۳۹۰۰۰</td></tr>");

        var table = await _shipmentService.GetShipmentItemsByShipmentIdAsync(shipment.Id);
        for (var i = 0; i <= table.Count - 1; i++)
        {
            var si = table[i];
            var orderItem = await _orderService.GetOrderItemByIdAsync(si.OrderItemId);

            if (orderItem == null)
                continue;

            var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

            if (product == null)
                continue;

            sb.AppendLine($"<tr style=\"background-color: {_templatesSettings.Color2};text-align: center;\">");
            //product name
            var productName = await _localizationService.GetLocalizedAsync(product, x => x.Name, languageId);

            sb.AppendLine("<td style=\"padding: 0.6em 0.4em;text-align: left;border: 1px solid black;border-collapse:collapse;\">" + WebUtility.HtmlEncode(productName));

            //attributes
            if (!string.IsNullOrEmpty(orderItem.AttributeDescription))
            {
                sb.AppendLine("<br />");
                sb.AppendLine(orderItem.AttributeDescription);
            }

            //rental info
            if (product.IsRental)
            {
                var rentalStartDate = orderItem.RentalStartDateUtc.HasValue
                    ? _productService.FormatRentalDate(product, orderItem.RentalStartDateUtc.Value) : string.Empty;
                var rentalEndDate = orderItem.RentalEndDateUtc.HasValue
                    ? _productService.FormatRentalDate(product, orderItem.RentalEndDateUtc.Value) : string.Empty;
                var rentalInfo = string.Format(await _localizationService.GetResourceAsync("Order.Rental.FormattedDate"),
                    rentalStartDate, rentalEndDate);
                sb.AppendLine("<br />");
                sb.AppendLine(rentalInfo);
            }

            //SKU
            if (_catalogSettings.ShowSkuOnProductDetailsPage)
            {
                var sku = await _productService.FormatSkuAsync(product, orderItem.AttributesXml);
                if (!string.IsNullOrEmpty(sku))
                {
                    sb.AppendLine("<br />");
                    sb.AppendLine(string.Format(await _localizationService.GetResourceAsync("Messages.Order.Product(s).SKU", languageId), WebUtility.HtmlEncode(sku)));
                }
            }

            sb.AppendLine("</td>");

            sb.AppendLine($"<td style=\"padding: 0.6em 0.4em;text-align: center;border: 1px solid black;border-collapse:collapse;\">{si.Quantity}</td>");

            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</table>");
        var result = sb.ToString();
        return result;
    }

    /// <summary>
    /// Generates an absolute URL for the specified store, routeName and route values
    /// </summary>
    /// <param name="storeId">Store identifier; Pass 0 to load URL of the current store</param>
    /// <param name="routeName">The name of the route that is used to generate URL</param>
    /// <param name="routeValues">An object that contains route values</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the generated URL
    /// </returns>
    protected virtual async Task<string> RouteUrlAsync(int storeId = 0, string routeName = null, object routeValues = null)
    {
        //try to get a store by the passed identifier
        var store = await _storeService.GetStoreByIdAsync(storeId) ?? await _storeContext.GetCurrentStoreAsync()
            ?? throw new Exception("No store could be loaded");

        //ensure that the store URL is specified
        if (string.IsNullOrEmpty(store.Url))
            throw new Exception("URL cannot be null");

        //generate a URL with an absolute path
        var urlHelper = _urlHelperFactory.GetUrlHelper(_actionContextAccessor.ActionContext);
        var url = new PathString(urlHelper.RouteUrl(routeName, routeValues));

        //remove the application path from the generated URL if exists
        var pathBase = _actionContextAccessor.ActionContext?.HttpContext?.Request?.PathBase ?? PathString.Empty;
        url.StartsWithSegments(pathBase, out url);

        //compose the result
        return Uri.EscapeUriString(WebUtility.UrlDecode($"{store.Url.TrimEnd('/')}{url}"));
    }

    #endregion

    #region Methods

    /// <summary>
    /// Add store tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="store">Store</param>
    /// <param name="emailAccount">Email account</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddStoreTokensAsync(IList<Token> tokens, Store store, EmailAccount emailAccount)
    {
        if (emailAccount == null)
            throw new ArgumentNullException(nameof(emailAccount));

        tokens.Add(new Token("Store.Name", await _localizationService.GetLocalizedAsync(store, x => x.Name)));
        tokens.Add(new Token("Store.URL", store.Url, true));
        tokens.Add(new Token("Store.Email", emailAccount.Email));
        tokens.Add(new Token("Store.CompanyName", store.CompanyName));
        tokens.Add(new Token("Store.CompanyAddress", store.CompanyAddress));
        tokens.Add(new Token("Store.CompanyPhoneNumber", store.CompanyPhoneNumber));
        tokens.Add(new Token("Store.CompanyVat", store.CompanyVat));

        tokens.Add(new Token("Facebook.URL", _storeInformationSettings.FacebookLink));
        tokens.Add(new Token("Twitter.URL", _storeInformationSettings.TwitterLink));
        tokens.Add(new Token("YouTube.URL", _storeInformationSettings.YoutubeLink));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(store, tokens);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="tokens"></param>
    /// <param name="store"></param>
    /// <param name="smsAccount"></param>
    /// <returns></returns>
    public virtual async Task AddStoreTokensAsync(IList<Token> tokens, Store store, SMSAccount smsAccount)
    {
        if (smsAccount == null)
            throw new ArgumentNullException(nameof(smsAccount));

        tokens.Add(new Token("Store.Name", await _localizationService.GetLocalizedAsync(store, x => x.Name)));
        tokens.Add(new Token("Store.URL", store.Url, true));
        tokens.Add(new Token("Store.SenderNumber", smsAccount.SenderNumber));
        tokens.Add(new Token("Store.CompanyName", store.CompanyName));
        tokens.Add(new Token("Store.CompanyAddress", store.CompanyAddress));
        tokens.Add(new Token("Store.CompanyPhoneNumber", store.CompanyPhoneNumber));
        tokens.Add(new Token("Store.CompanyVat", store.CompanyVat));

        tokens.Add(new Token("Facebook.URL", _storeInformationSettings.FacebookLink));
        tokens.Add(new Token("Twitter.URL", _storeInformationSettings.TwitterLink));
        tokens.Add(new Token("YouTube.URL", _storeInformationSettings.YoutubeLink));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(store, tokens);
    }

    /// <summary>
    /// returns persian digits instead of english kind
    /// </summary>
    /// <param name="input">string input</param>
    /// <returns>persian digits</returns>
    private string ConvertToPersianDigits(string input)
    {
        string[] persianDigits = { "۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹" };
        for (int i = 0; i < persianDigits.Length; i++)
        {
            input = input.Replace(i.ToString(), persianDigits[i]);
        }
        return input;
    }


    /// <summary>
    /// Add order tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="order"></param>
    /// <param name="languageId">Language identifier</param>
    /// <param name="vendorId">Vendor identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddOrderTokensAsync(IList<Token> tokens, Order order, int languageId = 2, int vendorId = 0)
    {
        //lambda expression for choosing correct order address
        async Task<Address> orderAddress(Order o) => await _addressService.GetAddressByIdAsync((o.PickupInStore ? o.PickupAddressId : o.ShippingAddressId) ?? 0);

        var billingAddress = await _addressService.GetAddressByIdAsync(order.BillingAddressId);
        tokens.Add(new Token("Order.Total", order.OrderTotal));
        tokens.Add(new Token("Order.OrderId", order.Id));
        tokens.Add(new Token("Order.OrderNumber", order.CustomOrderNumber));

        tokens.Add(new Token("Order.CustomerFullName", $"{billingAddress.FirstName} {billingAddress.LastName}"));
        tokens.Add(new Token("Order.CustomerEmail", billingAddress.Email));

        tokens.Add(new Token("Order.BillingFirstName", billingAddress.FirstName));
        tokens.Add(new Token("Order.BillingLastName", billingAddress.LastName));
        tokens.Add(new Token("Order.BillingPhoneNumber", billingAddress.PhoneNumber));
        tokens.Add(new Token("Order.BillingEmail", billingAddress.Email));
        tokens.Add(new Token("Order.BillingFaxNumber", billingAddress.FaxNumber));
        tokens.Add(new Token("Order.BillingCompany", billingAddress.Company));
        tokens.Add(new Token("Order.BillingAddress1", billingAddress.Address1));
        tokens.Add(new Token("Order.BillingAddress2", billingAddress.Address2));
        tokens.Add(new Token("Order.BillingCity", billingAddress.City));
        tokens.Add(new Token("Order.BillingCounty", billingAddress.County));
        tokens.Add(new Token("Order.BillingCity", await _cityService.GetCityByAddressAsync(billingAddress) is City billingCity ? await _localizationService.GetLocalizedAsync(billingCity, x => x.Name) : string.Empty));
        tokens.Add(new Token("Order.BillingZipPostalCode", billingAddress.ZipPostalCode));
        tokens.Add(new Token("Order.BillingStateProvince", await _stateProvinceService.GetStateProvinceByAddressAsync(billingAddress) is StateProvince billingStateProvince ? await _localizationService.GetLocalizedAsync(billingStateProvince, x => x.Name) : string.Empty));
        tokens.Add(new Token("Order.BillingCustomAttributes", await _addressAttributeFormatter.FormatAttributesAsync(billingAddress.CustomAttributes), true));

        tokens.Add(new Token("Order.Shippable", !string.IsNullOrEmpty(order.ShippingMethod)));
        tokens.Add(new Token("Order.ShippingMethod", order.ShippingMethod));
        tokens.Add(new Token("Order.PickupInStore", order.PickupInStore));
        tokens.Add(new Token("Order.ShippingFirstName", (await orderAddress(order))?.FirstName ?? string.Empty));
        tokens.Add(new Token("Order.ShippingLastName", (await orderAddress(order))?.LastName ?? string.Empty));
        tokens.Add(new Token("Order.ShippingPhoneNumber", (await orderAddress(order))?.PhoneNumber ?? string.Empty));
        tokens.Add(new Token("Order.ShippingEmail", (await orderAddress(order))?.Email ?? string.Empty));
        tokens.Add(new Token("Order.ShippingFaxNumber", (await orderAddress(order))?.FaxNumber ?? string.Empty));
        tokens.Add(new Token("Order.ShippingCompany", (await orderAddress(order))?.Company ?? string.Empty));
        tokens.Add(new Token("Order.ShippingAddress1", (await orderAddress(order))?.Address1 ?? string.Empty));
        tokens.Add(new Token("Order.ShippingAddress2", (await orderAddress(order))?.Address2 ?? string.Empty));
        tokens.Add(new Token("Order.ShippingCity", (await orderAddress(order))?.City ?? string.Empty));
        tokens.Add(new Token("Order.ShippingCounty", (await orderAddress(order))?.County ?? string.Empty));
        tokens.Add(new Token("Order.ShippingCity", await _cityService.GetCityByAddressAsync(await orderAddress(order)) is City shippingCity ? await _localizationService.GetLocalizedAsync(shippingCity, x => x.Name) : string.Empty));
        tokens.Add(new Token("Order.ShippingZipPostalCode", (await orderAddress(order))?.ZipPostalCode ?? string.Empty));
        tokens.Add(new Token("Order.ShippingStateProvince", await _stateProvinceService.GetStateProvinceByAddressAsync(await orderAddress(order)) is StateProvince orderStateProvince ? await _localizationService.GetLocalizedAsync(orderStateProvince, x => x.Name) : string.Empty));
        tokens.Add(new Token("Order.ShippingCustomAttributes", await _addressAttributeFormatter.FormatAttributesAsync((await orderAddress(order))?.CustomAttributes ?? string.Empty), true));

        //var paymentMethod = await _paymentPluginManager.LoadPluginBySystemNameAsync(order.PaymentMethodSystemName);
        //var paymentMethodName = paymentMethod != null ? await _localizationService.GetLocalizedFriendlyNameAsync(paymentMethod, (await _workContext.GetWorkingLanguageAsync()).Id) : order.PaymentMethodSystemName;
        //TODO : Payment Revision needed
        var paymentMethodName = "PAYMENT METHOD NAME";
        tokens.Add(new Token("Order.PaymentMethod", paymentMethodName));
        tokens.Add(new Token("Order.VatNumber", order.VatNumber));
        var sbCustomValues = new StringBuilder();
        var customValues = _paymentService.DeserializeCustomValues(order);
        if (customValues != null)
        {
            foreach (var item in customValues)
            {
                sbCustomValues.AppendFormat("{0}: {1}", WebUtility.HtmlEncode(item.Key), WebUtility.HtmlEncode(item.Value != null ? item.Value.ToString() : string.Empty));
                sbCustomValues.Append("<br />");
            }
        }

        var addressSb = new StringBuilder();
        //billing
        addressSb.AppendLine("<table style=\"width:50%;border-collapse:collapse;border-radius:10px!important;overflow:hidden;\">");
        addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\">خریدار</tr>");
        addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>نام‌و‌نام‌خانوادگی:</td><td>{billingAddress.FirstName} {billingAddress.LastName}</td></tr>");
        addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>استان:</td><td>{(await _stateProvinceService.GetStateProvinceByAddressAsync(billingAddress) is StateProvince billingStateProvincex ? await _localizationService.GetLocalizedAsync(billingStateProvincex, x => x.Name) : string.Empty)}</td></tr>");
        addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>شهر:</td><td>{billingAddress.City}</td></tr>");
        addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>نشانی:</td><td>{billingAddress.Address1}</td></tr>");
        //sb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>کدملی:</td><td>%%</td></tr>");

        if (!order.ShippingAddressId.HasValue)
        {
            addressSb.AppendLine("<\table>");
            //return;
        }
        else
        {
            //shipping
            var shippingAddress = await _addressService.GetAddressByIdAsync(order.ShippingAddressId.Value);
            addressSb.AppendLine("<table style=\"width:50%;border-collapse:collapse;border-radius:10px!important;overflow:hidden;\">");
            addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\">گیرنده</tr>");
            addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>نام‌و‌نام‌خانوادگی:</td><td>{shippingAddress.FirstName} {shippingAddress.LastName}</td></tr>");
            addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>استان:</td><td>{(await _stateProvinceService.GetStateProvinceByAddressAsync(shippingAddress) is StateProvince orderStateProvincex ? await _localizationService.GetLocalizedAsync(orderStateProvincex, x => x.Name) : string.Empty)}</td></tr>");
            addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>شهر:</td><td>{shippingAddress.City}</td></tr>");
            addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>نشانی:</td><td>{shippingAddress.Address1}</td></tr>");
            addressSb.AppendLine($"<tr style=\"padding:10px;color:#435cb;font-size:17px\"><td>کدپستی:</td><td>{shippingAddress.ZipPostalCode}</td></tr>");
            addressSb.AppendLine("</table>");
        }

        var language = await _languageService.GetLanguageByIdAsync(languageId);
        var createdOn = await _dateTimeHelper.ConvertToUserTimeAsync(order.CreatedOnUtc, DateTimeKind.Utc);
        var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);

        //if (language != null && !string.IsNullOrEmpty(language.LanguageCulture))
        //{
        //    createdOn = _dateTimeHelper.ConvertToUserTime(order.CreatedOnUtc, TimeZoneInfo.Utc, await _dateTimeHelper.GetCustomerTimeZoneAsync(customer));
        //    tokens.Add(new Token("Order.CreatedOn", createdOn.ToString("D", new CultureInfo(language.LanguageCulture))));
        //}
        //else
        //{
        //    tokens.Add(new Token("Order.CreatedOn", order.CreatedOnUtc.ToString("D")));
        //}
        var orderUrl = await RouteUrlAsync(order.StoreId, "OrderDetails", new { orderId = order.Id });


        var shippingState = new StateProvince();
        if (billingAddress.StateProvinceId.HasValue)
            shippingState = await _stateProvinceService.GetStateProvinceByIdAsync(billingAddress.StateProvinceId ?? 0);

        var city = billingAddress.CityId.HasValue ? (await _cityService.GetCityByIdAsync(billingAddress.CityId.Value)).Name : "";
        tokens.Add(new Token("Order.OrderURLForCustomer", orderUrl, true));

        var htmlEmail = new StringBuilder();
        htmlEmail.AppendLine("<!doctype html> <html xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:o=\"urn:schemas-microsoft-com:office:office\"> <head> <title> </title> <meta http-equiv=\"X-UA-Compatible\"> <meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\"> <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\"> <style type=\"text/css\"> #outlook a { padding: 0; } .ExternalClass { width: 100%; } .ExternalClass * { line-height: 100%; } body { margin: 0; padding: 0; -webkit-text-size-adjust: 100%; -ms-text-size-adjust: 100%; } table, td { border-collapse: collapse; mso-table-lspace: 0pt; mso-table-rspace: 0pt; } img { border: 0; height: auto; line-height: 100%; outline: none; text-decoration: none; -ms-interpolation-mode: bicubic; } p { display: block; margin: 13px 0; } </style> </head>");
        htmlEmail.AppendLine("<body dir=\"rtl\" style=\"background-color:#f9f9f9;\"><div style=\"background-color:#f9f9f9;\"> <div style=\"background:#f9f9f9;background-color:#f9f9f9;Margin:0px auto;max-width:900px;\"> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"background:#f9f9f9;background-color:#f9f9f9;width:100%;\"> <tbody> <tr> <td style=\"border-bottom:#333957 solid 5px;direction:ltr;font-size:0px;padding:20px 0;text-align:center;vertical-align:top;\"> </td> </tr> </tbody> </table> </div> <div style=\"background:#fff;background-color:#fff;Margin:0px auto;max-width:900px;\"> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"background:#fff;background-color:#fff;width:100%;\"> <tbody> <tr> <td style=\"border:#dddddd solid 1px;border-top:0px;direction:ltr;font-size:0px;padding:20px 0;text-align:center;vertical-align:top;\"> <div class=\"mj-column-per-100 outlook-group-fix\" style=\"font-size:13px;text-align:left;direction:ltr;display:inline-block;vertical-align:bottom;width:100%;\"> <table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"vertical-align:bottom;\" width=\"100%\"> <tr> <td align=\"center\" style=\"font-size:0px;padding:10px 25px;word-break:break-word;\"> <table align=\"center\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" role=\"presentation\" style=\"border-collapse:collapse;border-spacing:0px;\"> <tbody> <tr> <td style=\"width: 300px;\"> <a href=\"https://ditech.ir\"> <img src=\"https://file.ditech.ir/logo%20ghermez%20tosi.png\" alt=\"Company Logo\" style=\"display: block; max-width: 100%; height: auto; border: 0; outline: none; text-decoration: none;\" /> </a> </td> </tr> </tbody> </table> </td> </tr>");
        htmlEmail.AppendLine($"<tr><td align=\"left\" dir=\"rtl\" style=\"font-family:'YekanMedium',sans-serif;font-size:16px;padding:10px 25px;word-break:break-word;\"> <table width=\"100%\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\"> <tr> <td> <div class=\"table-bottom-container\" style=\"display: table;width: 100%;padding: 5px;border-radius: 6px;min-height: 60px;margin: 0;background-color: #808080;\"> <div style=\"display: table-row;\"> <div style=\"display: table-cell; color: #fff; padding: 0 16px 0 0; vertical-align: middle;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">شماره سفارش: </strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\">{order.CustomOrderNumber}</span> </div> <div style=\"display: table-cell; color: #fff; vertical-align: middle;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">تاریخ: </strong> <span style=\"font-family:'Yekan Bakh FaNum Regular',IRANYekan Regular,IRANYekan,sans-serif;\">{createdOn.ToString("dddd d MMMM yyyy")}</span> </div> <div style=\"display: table-cell; color: #fff; vertical-align: middle;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">ساعت: </strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\">{ConvertToPersianDigits(createdOn.ToString("hh:mm:ss"))}</span> </div> </div> </div> </td> </tr> </table> </td> </tr>");

        if (order.PickupInStore)
        {
            htmlEmail.AppendLine($"<tr><td dir=\"rtl\" align=\"right\" style=\"font-size:14px;padding:10px 25px;word-break:break-word;\"> <table width=\"100%\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\"> <tr> <div style=\"display: flex; flex-direction: row; justify-content: flex-start; margin: 0 auto;\"> <div style=\"display: flex; flex-direction: row; justify-content: flex-start; border-bottom: .5px solid rgb(166, 166, 166);\"> <span class=\"table-title\" style=\"color: #707070;font-family:'IRANYekan Light',IRANYekan Light,IRANYekan,sans-serif;\">اطلاعات خریدار</span> </div> </tr> <tr> <td width=\"50%\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">نام خریدار:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\">  {billingAddress.FirstName ?? ""} {billingAddress.LastName ?? ""} </span> </td> <td width=\"50%\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">شماره تماس:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {ConvertToPersianDigits(customer.Username ?? "")} </span> </td> </tr> <tr> <td width=\"50%\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">استان:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {shippingState.Name ?? ""} </span> </td> <td width=\"50%\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">شهر:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {city ?? ""} </span> </td> </tr> <tr> <td colspan=\"2\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">آدرس:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> تهران,میدان ولی‌عصر,مجتمع ایرانیان,طبقه ۶ واحد ۴ </span> </td> </tr> </table> </td> </tr>");
        }
        else
        {
            htmlEmail.AppendLine($"<tr><td dir=\"rtl\" align=\"right\" style=\"font-size:14px;padding:10px 25px;word-break:break-word;\"> <table width=\"100%\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\"> <tr> <div style=\"display: flex; flex-direction: row; justify-content: flex-start; margin: 0 auto;\"> <div style=\"display: flex; flex-direction: row; justify-content: flex-start; border-bottom: .5px solid rgb(166, 166, 166);\"> <span class=\"table-title\" style=\"color: #707070;font-family:'IRANYekan Light',IRANYekan Light,IRANYekan,sans-serif;\">اطلاعات خریدار</span> </div> </tr> <tr> <td width=\"50%\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">نام خریدار:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\">  {billingAddress.FirstName ?? ""} {billingAddress.LastName ?? ""} </span> </td> <td width=\"50%\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">شماره تماس:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {ConvertToPersianDigits(customer.Username ?? "")} </span> </td> </tr> <tr> <td width=\"50%\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">استان:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {shippingState.Name ?? ""} </span> </td> <td width=\"50%\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">شهر:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {city ?? ""} </span> </td> </tr> <tr> <td colspan=\"2\" style=\"padding: 10px;\"><strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">آدرس:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {billingAddress.Address1 ?? ""} </span> </td> </tr> </table> </td></tr>");
        }

        htmlEmail.AppendLine("<tr> <td align=\"left\" style=\"font-size:14px;padding:10px 25px;word-break:break-word;\" dir=\"rtl\"> <div style=\"display: flex; flex-direction: row; justify-content: flex-start; margin: 0 auto; border-bottom: .5px solid rgb(166, 166, 166);\"> <span class=\"table-title\" style=\"color: #707070;font-family:'IRANYekan Light',IRANYekan Light,IRANYekan,sans-serif;\">محصولات خریداری شده</span> </div> </td> </tr>");
        var emailProductsTable = await ProductListToHtmlTableAsync(order, languageId, vendorId);
        htmlEmail.AppendLine(emailProductsTable);
        htmlEmail.AppendLine($"<tr><td align=\"left\" dir=\"rtl\" style=\"font-family:'YekanMedium',sans-serif;font-size:14px;padding:10px 25px;word-break:break-word;\"> <table width=\"100%\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\"> <tr> <td> <div class=\"table-bottom-container\" style=\"display: table;width: 100%;padding: 5px;border-radius: 6px;min-height: 60px;margin: 0;background-color: #808080;\"> <div style=\"display: table-row;\"> <div style=\"display: table-cell; color: #fff; padding: 0 16px 0 0; vertical-align: middle;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">نحوه ارسال:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {order.ShippingMethod ?? ""}</span> </div> <div style=\"display: table-cell; color: #fff; vertical-align: middle;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\"> هزینه ارسال:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {ConvertToPersianDigits(order.OrderShippingInclTax.ToString("N0").Replace(",", ""))} تومان</span> </div> <div style=\"display: table-cell; color: #fff; vertical-align: middle;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">مجموع سفارش:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {ConvertToPersianDigits(order.OrderTotal.ToString("N0").Replace(",", ""))} تومان</span> </div> </div> <div style=\"display: table-row;\"> <div style=\"display: table-cell; color: #fff; padding: 0 16px 0 0; vertical-align: middle;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">درگاه بانکی:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {paymentMethodName ?? ""}</span> </div> <div style=\"display: table-cell; color: #fff; vertical-align: middle;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">کد رهگیری بانک:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\"> {ConvertToPersianDigits(order.AuthorizationTransactionCode ?? "")}</span> </div> </div> </div> </td> </tr> </table> </td> </tr>");
        htmlEmail.AppendLine("<tr><td align=\"left\" style=\"font-size: 12px; height: 196px; padding: 10px 25px; word-break: break-word; background-image: url('https://file.ditech.ir/order-information-2.png'); background-repeat: no-repeat; background-size: cover;\" dir=\"rtl\"> <div style=\"height: 100%;\"> <div style=\"width: 100%; margin: 0 auto; display: flex; justify-content: space-between;\"> <div style=\"margin-top: 26px;width: auto; background-color: rgba(196, 197, 199, .7); padding: 10px 15px; border-radius: 9px; font-size: 14px;\"> <div style=\"margin-bottom: 10px;\"> <strong style=\"margin-left: 35px;font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\">تلفن تماس:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\">۵۸۷۴۹۰۰۰۰۰</span> </div> <div style=\"display: flex; justify-content: space-between;\"> <div style=\"white-space: nowrap;\"> <strong style=\"font-family:'IRANYekan Medium',IRANYekan Medium,IRANYekan,sans-serif;\">ساعات پاسخ‌گویی:</strong> <span style=\"font-family:'IRANYekan Regular',IRANYekan Regular,IRANYekan,sans-serif;\">۹:۳۰ الی ۱۸:۳۰</span> </div> </div> </div> </div> <div style=\"display: flex; align-items: center;margin-bottom: 10px;\" dir=\"ltr\"> <a href=\"https://www.youtube.com/channel/UCsEWreE8nvX5U58KUQf7NFA\"> <img style=\"width: 40px;\" src=\"https://file.ditech.ir/youtube.png\" alt=\"youtube-icon\" /> </a> <a href=\"https://t.me/faresbazar\"> <img style=\"width: 40px;\" src=\"https://file.ditech.ir/telegram.png\" alt=\"telegram-icon\" /> </a> <a href=\"https://www.instagram.com/fares.bazar\"> <img style=\"width: 40px;\" src=\"https://file.ditech.ir/instagram.png\" alt=\"instagram-icon\" /> </a> </div> </div> </td> </tr> </table> </div> </td> </tr> </tbody> </table> </div> </div> </body> </html>");

        tokens.Add(new Token("Order.InvoiceFooter", addressSb.ToString(), true));

        tokens.Add(new Token("Order.CustomValues", sbCustomValues.ToString(), true));

        tokens.Add(new Token("Order.HTMLEmail", htmlEmail.ToString(), true));

        //add invoice footer
        var footerToHtml = new StringBuilder();
        footerToHtml.AppendLine("<table><tbody>");
        footerToHtml.AppendLine("<tr>");
        footerToHtml.AppendLine($"<td>{await _localizationService.GetResourceAsync("Messages.Order.Product(s).ShippingStatus", languageId)} : {order.ShippingMethod}</td>");
        footerToHtml.AppendLine($"<td>{await _localizationService.GetResourceAsync("Messages.Order.Product(s).ordertotal", languageId)} : {order.OrderTotal}</td>");
        footerToHtml.AppendLine("</tr><tr>");
        footerToHtml.AppendLine($"<td>{await _localizationService.GetResourceAsync("Messages.Order.Product(s).Paymentstatus", languageId)} : {order.PaymentMethodSystemName}</td>");
        footerToHtml.AppendLine("<td></td>");
        footerToHtml.AppendLine("</tr>");
        footerToHtml.AppendLine("</tbody></table>");
        footerToHtml.AppendLine("</hr>");
        footerToHtml.AppendLine("<table><tbody><tr><td>");
        footerToHtml.AppendLine($"<span>{await _localizationService.GetResourceAsync("Messages.Order.Product(s).storeaddress", languageId)}</span></br><span>{await _localizationService.GetResourceAsync("Messages.Order.Product(s).storephone", languageId)}</span>");
        footerToHtml.AppendLine("</td></tr></tbody></table>");

        tokens.Add(new Token("Order.InvoiceFooter", footerToHtml.ToString(), true));



        //event notification
        await _eventPublisher.EntityTokensAddedAsync(order, tokens);
    }

    /// <summary>
    /// Add refunded order tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="order">Order</param>
    /// <param name="refundedAmount">Refunded amount of order</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddOrderRefundedTokensAsync(IList<Token> tokens, Order order, decimal refundedAmount)
    {
        //should we convert it to customer currency?
        //most probably, no. It can cause some rounding or legal issues
        //furthermore, exchange rate could be changed
        //so let's display it the primary store currency

        var primaryStoreCurrencyCode = (await _currencyService.GetCurrencyByIdAsync(_currencySettings.PrimaryStoreCurrencyId)).CurrencyCode;
        var refundedAmountStr = await _priceFormatter.FormatPriceAsync(refundedAmount, true, primaryStoreCurrencyCode, false, (await _workContext.GetWorkingLanguageAsync()).Id);

        tokens.Add(new Token("Order.AmountRefunded", refundedAmountStr));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(order, tokens);
    }

    /// <summary>
    /// Add shipment tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="shipment">Shipment item</param>
    /// <param name="languageId">Language identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddShipmentTokensAsync(IList<Token> tokens, Shipment shipment, int languageId = 2)
    {
        tokens.Add(new Token("Shipment.ShipmentNumber", shipment.Id));
        tokens.Add(new Token("Shipment.TrackingNumber", shipment.TrackingNumber));
        tokens.Add(new Token("Shipment.PostTrackingNumber", shipment.PostTrackingNumber));
        tokens.Add(new Token("Shipment.CustomerShipmentTipaxPostTrackingNumberNotification", shipment.TipaxPostTrackingNumber));
        tokens.Add(new Token("Shipment.DeliveryCode", shipment.DeliveryCode));
        var trackingNumberUrl = string.Empty;
        if (!string.IsNullOrEmpty(shipment.TrackingNumber))
        {
            var shipmentService = EngineContext.Current.Resolve<IShipmentService>();
            var shipmentTracker = await shipmentService.GetShipmentTrackerAsync(shipment);
            if (shipmentTracker != null)
                trackingNumberUrl = await shipmentTracker.GetUrlAsync(shipment.TrackingNumber);
        }
        var order = await _orderService.GetOrderByIdAsync(shipment.OrderId);
        var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);
        tokens.Add(new Token("Shipment.TrackingNumberURL", trackingNumberUrl, true));
        tokens.Add(new Token("Customer.FirstName", customer.Firstname, true));
        tokens.Add(new Token("Shipment.OrderId", order.Id, true));
        tokens.Add(new Token("Shipment.Product(s)", await ProductListToHtmlTableAsync(order, languageId, 0), true));

        var shipmentUrl = await RouteUrlAsync((await _orderService.GetOrderByIdAsync(shipment.OrderId)).StoreId, "ShipmentDetails", new { shipmentId = shipment.Id });
        tokens.Add(new Token("Shipment.URLForCustomer", shipmentUrl, true));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(shipment, tokens);
    }

    /// <summary>
    /// Add order note tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="orderNote">Order note</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddOrderNoteTokensAsync(IList<Token> tokens, OrderNote orderNote)
    {
        var order = await _orderService.GetOrderByIdAsync(orderNote.OrderId);

        tokens.Add(new Token("Order.NewNoteText", _orderService.FormatOrderNoteText(orderNote), true));
        var orderNoteAttachmentUrl = await RouteUrlAsync(order.StoreId, "GetOrderNoteFile", new { ordernoteid = orderNote.Id });
        tokens.Add(new Token("Order.OrderNoteAttachmentUrl", orderNoteAttachmentUrl, true));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(orderNote, tokens);
    }

    /// <summary>
    /// Add recurring payment tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="recurringPayment">Recurring payment</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddRecurringPaymentTokensAsync(IList<Token> tokens, RecurringPayment recurringPayment)
    {
        tokens.Add(new Token("RecurringPayment.ID", recurringPayment.Id));
        tokens.Add(new Token("RecurringPayment.CancelAfterFailedPayment",
            recurringPayment.LastPaymentFailed && _paymentSettings.CancelRecurringPaymentsAfterFailedPayment));
        if (await _orderService.GetOrderByIdAsync(recurringPayment.InitialOrderId) is Order order)
            tokens.Add(new Token("RecurringPayment.RecurringPaymentType", (await _paymentService.GetRecurringPaymentTypeAsync(order.PaymentMethodSystemName)).ToString()));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(recurringPayment, tokens);
    }

    /// <summary>
    /// Add return request tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="returnRequest">Return request</param>
    /// <param name="orderItem">Order item</param>
    /// <param name="languageId">Language identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddReturnRequestTokensAsync(IList<Token> tokens, ReturnRequest returnRequest, OrderItem orderItem, int languageId = 2)
    {
        var product = await _productService.GetProductByIdAsync(orderItem.ProductId);

        tokens.Add(new Token("ReturnRequest.CustomNumber", returnRequest.CustomNumber));
        tokens.Add(new Token("ReturnRequest.OrderId", orderItem.OrderId));
        tokens.Add(new Token("ReturnRequest.Product.Quantity", returnRequest.Quantity));
        tokens.Add(new Token("ReturnRequest.Product.Name", await _localizationService.GetLocalizedAsync(product, x => x.Name, languageId)));
        tokens.Add(new Token("ReturnRequest.Reason", returnRequest.ReasonForReturn));
        tokens.Add(new Token("ReturnRequest.RequestedAction", returnRequest.RequestedAction));
        tokens.Add(new Token("ReturnRequest.CustomerComment", HtmlHelper.FormatText(returnRequest.CustomerComments, false, true, false, false, false, false), true));
        tokens.Add(new Token("ReturnRequest.StaffNotes", HtmlHelper.FormatText(returnRequest.StaffNotes, false, true, false, false, false, false), true));
        tokens.Add(new Token("ReturnRequest.Status", await _localizationService.GetLocalizedEnumAsync(returnRequest.ReturnRequestStatus, languageId)));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(returnRequest, tokens);
    }

    /// <summary>
    /// Add gift card tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="giftCard">Gift card</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddGiftCardTokensAsync(IList<Token> tokens, GiftCard giftCard)
    {
        tokens.Add(new Token("GiftCard.SenderName", giftCard.SenderName));
        tokens.Add(new Token("GiftCard.SenderEmail", giftCard.SenderEmail));
        tokens.Add(new Token("GiftCard.RecipientName", giftCard.RecipientName));
        tokens.Add(new Token("GiftCard.RemainingDays", giftCard.RemainingDays));
        tokens.Add(new Token("GiftCard.RecipientEmail", giftCard.RecipientEmail));
        tokens.Add(new Token("GiftCard.Amount", await _priceFormatter.FormatPriceAsync(giftCard.Amount, true, false)));
        tokens.Add(new Token("GiftCard.CouponCode", giftCard.GiftCardCouponCode));
        tokens.Add(new Token("GiftCard.RemainingDays", giftCard.RemainingDays));

        var giftCardMessage = !string.IsNullOrWhiteSpace(giftCard.Message) ?
            HtmlHelper.FormatText(giftCard.Message, false, true, false, false, false, false) : string.Empty;

        tokens.Add(new Token("GiftCard.Message", giftCardMessage, true));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(giftCard, tokens);
    }

    /// <summary>
    /// Add customer tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddCustomerTokensAsync(IList<Token> tokens, int customerId, int orderid = 0)
    {
        if (customerId <= 0)
            throw new ArgumentOutOfRangeException(nameof(customerId));

        var customer = await _customerService.GetCustomerByIdAsync(customerId);

        await AddCustomerTokensAsync(tokens, customer);
    }

    /// <summary>
    /// Add customer tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="customer">Customer</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddCustomerTokensAsync(IList<Token> tokens, Customer customer)
    {
        tokens.Add(new Token("Customer.Email", customer.Email));
        tokens.Add(new Token("Customer.Username", customer.Username));
        tokens.Add(new Token("Customer.FullName", await _customerService.GetCustomerFullNameAsync(customer)));
        tokens.Add(new Token("Customer.FirstName", await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.FirstNameAttribute)));
        tokens.Add(new Token("Customer.LastName", await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.LastNameAttribute)));
        tokens.Add(new Token("Customer.VatNumber", await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.VatNumberAttribute)));
        tokens.Add(new Token("Customer.VatNumberStatus", ((VatNumberStatus)await _genericAttributeService.GetAttributeAsync<int>(customer, SiteGeekCustomerDefaults.VatNumberStatusIdAttribute)).ToString()));

        var customAttributesXml = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.CustomCustomerAttributes);
        tokens.Add(new Token("Customer.CustomAttributes", await _customerAttributeFormatter.FormatAttributesAsync(customAttributesXml), true));

        //note: we do not use SEO friendly URLS for these links because we can get errors caused by having .(dot) in the URL (from the email address)
        var passwordRecoveryUrl = await RouteUrlAsync(routeName: "PasswordRecoveryConfirm", routeValues: new { token = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.PasswordRecoveryTokenAttribute), guid = customer.CustomerGuid });
        var accountActivationUrl = await RouteUrlAsync(routeName: "AccountActivation", routeValues: new { token = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.AccountActivationTokenAttribute), guid = customer.CustomerGuid });
        var emailRevalidationUrl = await RouteUrlAsync(routeName: "EmailRevalidation", routeValues: new { token = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.EmailRevalidationTokenAttribute), guid = customer.CustomerGuid });
        var wishlistUrl = await RouteUrlAsync(routeName: "Wishlist", routeValues: new { customerGuid = customer.CustomerGuid });
        tokens.Add(new Token("Customer.PasswordRecoveryURL", passwordRecoveryUrl, true));
        tokens.Add(new Token("Customer.AccountActivationURL", accountActivationUrl, true));
        tokens.Add(new Token("Customer.EmailRevalidationURL", emailRevalidationUrl, true));
        tokens.Add(new Token("Wishlist.URLForCustomer", wishlistUrl, true));
        tokens.Add(new Token("Customer.SmsValidationCode", await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.PasswordRecoverySMSAttribute)));
        tokens.Add(new Token("Customer.RegisterBySMSMessage", await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.RegisterBySMSMessage)));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(customer, tokens);
    }
    public virtual async Task AddCustomerClubTokensAsync(IList<Token> tokens, Customer customer)
    {
        var customerClubLevel = await _customerClubService.CalculateCustomerClubLevel(customer.Id);
        tokens.Add(new Token("Customer.CustomerClub.FullName", await _customerService.GetCustomerFullNameAsync(customer)));
        tokens.Add(new Token("Customer.CustomerClub.FirstName", customer.Firstname));
        tokens.Add(new Token("Customer.CustomerClub.level", customerClubLevel.Name ?? ""));
    }

    /// <summary>
    /// Add discount tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="couponCode">coupon code</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddDiscountTokensAsync(IList<Token> tokens, CustomerClub customerClub)
    {
        var customer = await _customerService.GetCustomerByIdAsync(customerClub.CustomerId);
        tokens.Add(new Token("Customer.Discount.CustomerName", await _customerService.GetCustomerFullNameAsync(customer)));
        tokens.Add(new Token("Customer.Discount.Value", customerClub.TotalDiscount.ToString("N0")));
    }


    /// <summary>
    /// Add vendor tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="vendor">Vendor</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddVendorTokensAsync(IList<Token> tokens, Vendor vendor)
    {
        tokens.Add(new Token("Vendor.Name", vendor.Name));
        tokens.Add(new Token("Vendor.Email", vendor.Email));

        var vendorAttributesXml = await _genericAttributeService.GetAttributeAsync<string>(vendor, SiteGeekVendorDefaults.VendorAttributes);
        tokens.Add(new Token("Vendor.VendorAttributes", await _vendorAttributeFormatter.FormatAttributesAsync(vendorAttributesXml), true));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(vendor, tokens);
    }

    /// <summary>
    /// Add newsletter subscription tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="subscription">Newsletter subscription</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddNewsLetterSubscriptionTokensAsync(IList<Token> tokens, NewsLetterSubscription subscription)
    {
        tokens.Add(new Token("NewsLetterSubscription.Email", subscription.Email));

        var activationUrl = await RouteUrlAsync(routeName: "NewsletterActivation", routeValues: new { token = subscription.NewsLetterSubscriptionGuid, active = "true" });
        tokens.Add(new Token("NewsLetterSubscription.ActivationUrl", activationUrl, true));

        var deactivationUrl = await RouteUrlAsync(routeName: "NewsletterActivation", routeValues: new { token = subscription.NewsLetterSubscriptionGuid, active = "false" });
        tokens.Add(new Token("NewsLetterSubscription.DeactivationUrl", deactivationUrl, true));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(subscription, tokens);
    }

    /// <summary>
    /// Add product review tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="productReview">Product review</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddProductReviewTokensAsync(IList<Token> tokens, ProductReview productReview)
    {
        tokens.Add(new Token("ProductReview.ProductName", (await _productService.GetProductByIdAsync(productReview.ProductId))?.Name));
        tokens.Add(new Token("ProductReview.Title", productReview.Title));
        tokens.Add(new Token("ProductReview.IsApproved", productReview.IsApproved));
        tokens.Add(new Token("ProductReview.ReviewText", productReview.ReviewText));
        tokens.Add(new Token("ProductReview.ReplyText", productReview.ReplyText));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(productReview, tokens);
    }

    /// <summary>
    /// Add product tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="product">Product</param>
    /// <param name="languageId">Language identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddProductTokensAsync(IList<Token> tokens, Product product, int languageId)
    {
        tokens.Add(new Token("Product.ID", product.Id));
        tokens.Add(new Token("Product.Name", await _localizationService.GetLocalizedAsync(product, x => x.Name, languageId)));
        tokens.Add(new Token("Product.ShortDescription", await _localizationService.GetLocalizedAsync(product, x => x.ShortDescription, languageId), true));
        tokens.Add(new Token("Product.SKU", product.Sku));
        tokens.Add(new Token("Product.StockQuantity", await _productService.GetTotalStockQuantityAsync(product)));

        var productUrl = await RouteUrlAsync(routeName: "Product", routeValues: new { SeName = await _urlRecordService.GetSeNameAsync(product) });
        tokens.Add(new Token("Product.ProductURLForCustomer", productUrl, true));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(product, tokens);
    }

    /// <summary>
    /// Add product attribute combination tokens
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="combination">Product attribute combination</param>
    /// <param name="languageId">Language identifier</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddAttributeCombinationTokensAsync(IList<Token> tokens, ProductAttributeCombination combination, int languageId)
    {
        //attributes
        //we cannot inject IProductAttributeFormatter into constructor because it'll cause circular references.
        //that's why we resolve it here this way
        var productAttributeFormatter = EngineContext.Current.Resolve<IProductAttributeFormatter>();

        var product = await _productService.GetProductByIdAsync(combination.ProductId);

        var attributes = await productAttributeFormatter.FormatAttributesAsync(product,
            combination.AttributesXml,
            await _workContext.GetCurrentCustomerAsync(),
            renderPrices: false);

        tokens.Add(new Token("AttributeCombination.Formatted", attributes, true));
        tokens.Add(new Token("AttributeCombination.SKU", await _productService.FormatSkuAsync(await _productService.GetProductByIdAsync(combination.ProductId), combination.AttributesXml)));
        tokens.Add(new Token("AttributeCombination.StockQuantity", combination.StockQuantity));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(combination, tokens);
    }

    /// <summary>
    /// Add tokens of BackInStock subscription
    /// </summary>
    /// <param name="tokens">List of already added tokens</param>
    /// <param name="subscription">BackInStock subscription</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task AddBackInStockTokensAsync(IList<Token> tokens, BackInStockSubscription subscription)
    {
        var product = await _productService.GetProductByIdAsync(subscription.ProductId);

        tokens.Add(new Token("BackInStockSubscription.ProductName", product.Name));
        var store = await _storeService.GetStoreByIdAsync(subscription.StoreId) ?? (await _storeService.GetAllStoresAsync()).FirstOrDefault();
        var baseUrl = (!string.IsNullOrWhiteSpace(store?.Url) && !store.Url.Contains("sitegeek", StringComparison.OrdinalIgnoreCase))
            ? store.Url.TrimEnd('/') : "https://daitech.ir";
        var productShortUrl = $"{baseUrl}/store/{product.Id}";
        tokens.Add(new Token("BackInStockSubscription.ProductUrl", productShortUrl, true));
        tokens.Add(new Token("BackInStockSubscription.WarehouseName", subscription.WarehouseId > 0 ? (await _shippingService.GetWarehouseByIdAsync(subscription.WarehouseId)).Name : ""));

        //event notification
        await _eventPublisher.EntityTokensAddedAsync(subscription, tokens);
    }

    /// <summary>
    /// Get collection of allowed (supported) message tokens for campaigns
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the collection of allowed (supported) message tokens for campaigns
    /// </returns>
    public virtual async Task<IEnumerable<string>> GetListOfCampaignAllowedTokensAsync()
    {
        var additionalTokens = new CampaignAdditionalTokensAddedEvent();
        await _eventPublisher.PublishAsync(additionalTokens);

        var allowedTokens = (await GetListOfAllowedTokensAsync(new[] { TokenGroupNames.StoreTokens, TokenGroupNames.SubscriptionTokens })).ToList();
        allowedTokens.AddRange(additionalTokens.AdditionalTokens);

        return allowedTokens.Distinct();
    }

    /// <summary>
    /// Get collection of allowed (supported) message tokens
    /// </summary>
    /// <param name="tokenGroups">Collection of token groups; pass null to get all available tokens</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the collection of allowed message tokens
    /// </returns>
    public virtual async Task<IEnumerable<string>> GetListOfAllowedTokensAsync(IEnumerable<string> tokenGroups = null)
    {
        var additionalTokens = new AdditionalTokensAddedEvent();
        await _eventPublisher.PublishAsync(additionalTokens);

        var allowedTokens = AllowedTokens.Where(x => tokenGroups == null || tokenGroups.Contains(x.Key))
            .SelectMany(x => x.Value).ToList();

        allowedTokens.AddRange(additionalTokens.AdditionalTokens);

        return allowedTokens.Distinct();
    }

    /// <summary>
    /// Get token groups of message template
    /// </summary>
    /// <param name="messageTemplate">Message template</param>
    /// <returns>Collection of token group names</returns>
    public virtual IEnumerable<string> GetTokenGroups(MessageTemplate messageTemplate)
    {
        //groups depend on which tokens are added at the appropriate methods in IWorkflowMessageService
        return messageTemplate?.Name switch
        {
            SMSTemplateSystemNames.CustomerRegisteredNotification or
            SMSTemplateSystemNames.CustomerWelcomeMessage or
            SMSTemplateSystemNames.CustomerEmailValidationMessage or
            SMSTemplateSystemNames.CustomerEmailRevalidationMessage or
            SMSTemplateSystemNames.CustomerPasswordRecoveryMessage or
            SMSTemplateSystemNames.CustomerResetPointsMessage or
            SMSTemplateSystemNames.CustomerClubWelcomingMessage or
            SMSTemplateSystemNames.CustomerClubBirthdayMesssage or
            SMSTemplateSystemNames.CustomerClubUseDiscountMesssage or
            SMSTemplateSystemNames.CustomerClubLevelChangeMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.OrderPlacedVendorNotification or
            SMSTemplateSystemNames.OrderPlacedStoreOwnerNotification or
            SMSTemplateSystemNames.OrderPlacedAffiliateNotification or
            SMSTemplateSystemNames.OrderPaidStoreOwnerNotification or
            SMSTemplateSystemNames.OrderPaidCustomerNotification or
            SMSTemplateSystemNames.OrderPaidVendorNotification or
            SMSTemplateSystemNames.OrderPaidAffiliateNotification or
            SMSTemplateSystemNames.OrderPlacedCustomerNotification or
            SMSTemplateSystemNames.OrderCompletedCustomerNotification or
            SMSTemplateSystemNames.OrderCancelledCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.ShipmentSentCustomerNotification or
            SMSTemplateSystemNames.ShipmentDeliveredCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ShipmentTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.OrderRefundedStoreOwnerNotification or
            SMSTemplateSystemNames.OrderRefundedCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderTokens, TokenGroupNames.RefundedOrderTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.NewOrderNoteAddedCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderNoteTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.RecurringPaymentCancelledStoreOwnerNotification or
            SMSTemplateSystemNames.RecurringPaymentCancelledCustomerNotification or
            SMSTemplateSystemNames.RecurringPaymentFailedCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.RecurringPaymentTokens },
            SMSTemplateSystemNames.NewsletterSubscriptionActivationMessage or
            SMSTemplateSystemNames.NewsletterSubscriptionDeactivationMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.SubscriptionTokens },
            SMSTemplateSystemNames.EmailAFriendMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.ProductTokens, TokenGroupNames.EmailAFriendTokens },
            SMSTemplateSystemNames.WishlistToFriendMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.WishlistToFriendTokens },
            SMSTemplateSystemNames.NewReturnRequestStoreOwnerNotification or
            SMSTemplateSystemNames.NewReturnRequestCustomerNotification or
            SMSTemplateSystemNames.ReturnRequestStatusChangedCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.ReturnRequestTokens },
            SMSTemplateSystemNames.NewForumTopicMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ForumTopicTokens, TokenGroupNames.ForumTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.NewForumPostMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ForumPostTokens, TokenGroupNames.ForumTopicTokens, TokenGroupNames.ForumTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.PrivateMessageNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.PrivateMessageTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.NewVendorAccountApplyStoreOwnerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.VendorTokens },
            SMSTemplateSystemNames.VendorInformationChangeNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.VendorTokens },
            SMSTemplateSystemNames.GiftCardNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.GiftCardTokens },
            SMSTemplateSystemNames.ProductReviewStoreOwnerNotification or
            SMSTemplateSystemNames.ProductReviewReplyCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ProductReviewTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.QuantityBelowStoreOwnerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ProductTokens },
            SMSTemplateSystemNames.QuantityBelowAttributeCombinationStoreOwnerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ProductTokens, TokenGroupNames.AttributeCombinationTokens },
            SMSTemplateSystemNames.NewVatSubmittedStoreOwnerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.VatValidation },
            SMSTemplateSystemNames.BlogCommentNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.BlogCommentTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.NewsCommentNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.NewsCommentTokens, TokenGroupNames.CustomerTokens },
            SMSTemplateSystemNames.BackInStockNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.ProductBackInStockTokens },
            SMSTemplateSystemNames.ContactUsMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ContactUs },
            SMSTemplateSystemNames.ContactVendorMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ContactVendor },
            _ => Array.Empty<string>(),
        };
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="messageTemplate"></param>
    /// <returns></returns>
    public virtual IEnumerable<string> GetTokenGroups(SMSTemplate smsTemplate)
    {
        //groups depend on which tokens are added at the appropriate methods in IWorkflowMessageService
        return smsTemplate?.Name switch
        {
            MessageTemplateSystemNames.CustomerRegisteredNotification or
            MessageTemplateSystemNames.CustomerWelcomeMessage or
            MessageTemplateSystemNames.CustomerEmailValidationMessage or
            MessageTemplateSystemNames.CustomerEmailRevalidationMessage or
            MessageTemplateSystemNames.CustomerPasswordRecoveryMessage or
            MessageTemplateSystemNames.CustomerResetPointsMessage or
            MessageTemplateSystemNames.CustomerClubWelcomingMessage or
            MessageTemplateSystemNames.CustomerClubBirthdayMesssage or
            MessageTemplateSystemNames.CustomerClubUseDiscountMesssage or
            MessageTemplateSystemNames.CustomerClubLevelChangeMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens },

            MessageTemplateSystemNames.OrderPlacedVendorNotification or
            MessageTemplateSystemNames.OrderPlacedStoreOwnerNotification or
            MessageTemplateSystemNames.OrderPlacedAffiliateNotification or
            MessageTemplateSystemNames.OrderPaidStoreOwnerNotification or
            MessageTemplateSystemNames.OrderPaidCustomerNotification or
            MessageTemplateSystemNames.OrderPaidVendorNotification or
            MessageTemplateSystemNames.OrderPaidAffiliateNotification or
            MessageTemplateSystemNames.OrderPlacedCustomerNotification or
            MessageTemplateSystemNames.OrderCompletedCustomerNotification or
            MessageTemplateSystemNames.OrderCancelledCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens },

            MessageTemplateSystemNames.ShipmentSentCustomerNotification or
            MessageTemplateSystemNames.ShipmentDeliveredCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ShipmentTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens },
            MessageTemplateSystemNames.ShipmentSentCustomerShipmentTipaxPostTrackingNumberNotification or
            MessageTemplateSystemNames.ShipmentSentCustomerShipmentPostTrackingNumberNotification => new[] { TokenGroupNames.ShipmentTokens, TokenGroupNames.CustomerTokens },

            MessageTemplateSystemNames.OrderRefundedStoreOwnerNotification or
            MessageTemplateSystemNames.OrderRefundedCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderTokens, TokenGroupNames.RefundedOrderTokens, TokenGroupNames.CustomerTokens },

            MessageTemplateSystemNames.NewOrderNoteAddedCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderNoteTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens },

            MessageTemplateSystemNames.RecurringPaymentCancelledStoreOwnerNotification or
            MessageTemplateSystemNames.RecurringPaymentCancelledCustomerNotification or
            MessageTemplateSystemNames.RecurringPaymentFailedCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.RecurringPaymentTokens },

            MessageTemplateSystemNames.NewsletterSubscriptionActivationMessage or
            MessageTemplateSystemNames.NewsletterSubscriptionDeactivationMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.SubscriptionTokens },

            MessageTemplateSystemNames.EmailAFriendMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.ProductTokens, TokenGroupNames.EmailAFriendTokens },
            MessageTemplateSystemNames.WishlistToFriendMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.WishlistToFriendTokens },

            MessageTemplateSystemNames.NewReturnRequestStoreOwnerNotification or
            MessageTemplateSystemNames.NewReturnRequestCustomerNotification or
            MessageTemplateSystemNames.ReturnRequestStatusChangedCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.OrderTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.ReturnRequestTokens },

            MessageTemplateSystemNames.NewForumTopicMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ForumTopicTokens, TokenGroupNames.ForumTokens, TokenGroupNames.CustomerTokens },
            MessageTemplateSystemNames.NewForumPostMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ForumPostTokens, TokenGroupNames.ForumTopicTokens, TokenGroupNames.ForumTokens, TokenGroupNames.CustomerTokens },
            MessageTemplateSystemNames.PrivateMessageNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.PrivateMessageTokens, TokenGroupNames.CustomerTokens },
            MessageTemplateSystemNames.NewVendorAccountApplyStoreOwnerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.VendorTokens },
            MessageTemplateSystemNames.VendorInformationChangeNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.VendorTokens },
            MessageTemplateSystemNames.GiftCardNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.GiftCardTokens },
            SMSTemplateSystemNames.DiscountGeneratedCustomerNotification => new[] { TokenGroupNames.CustomerTokens },
            MessageTemplateSystemNames.ProductReviewStoreOwnerNotification or
            MessageTemplateSystemNames.ProductReviewReplyCustomerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ProductReviewTokens, TokenGroupNames.CustomerTokens },

            MessageTemplateSystemNames.QuantityBelowStoreOwnerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ProductTokens },
            MessageTemplateSystemNames.QuantityBelowAttributeCombinationStoreOwnerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ProductTokens, TokenGroupNames.AttributeCombinationTokens },
            MessageTemplateSystemNames.NewVatSubmittedStoreOwnerNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.VatValidation },
            MessageTemplateSystemNames.BlogCommentNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.BlogCommentTokens, TokenGroupNames.CustomerTokens },
            MessageTemplateSystemNames.NewsCommentNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.NewsCommentTokens, TokenGroupNames.CustomerTokens },
            MessageTemplateSystemNames.BackInStockNotification => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.CustomerTokens, TokenGroupNames.ProductBackInStockTokens },
            MessageTemplateSystemNames.ContactUsMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ContactUs },
            MessageTemplateSystemNames.ContactVendorMessage => new[] { TokenGroupNames.StoreTokens, TokenGroupNames.ContactVendor },
            _ => Array.Empty<string>(),
        };
    }
    #endregion
}
