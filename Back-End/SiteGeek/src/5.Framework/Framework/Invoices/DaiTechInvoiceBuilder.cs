#nullable enable
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Orders;
using SharedKernel.Settings.Orders;
using SharedKernel.Settings.Payment;

namespace Framework.Invoices;

/// <summary>
/// Single source of truth for assembling a <see cref="DaiTechInvoiceModel"/>
/// from Order, frozen OrderBillingSnapshot, OrderPaymentMeta, OrderItems,
/// GiftCardUsageHistory, and dynamic InvoiceSellerConfig.
/// Shared by both Customer Storefront API and Admin Panel.
/// </summary>
public static class DaiTechInvoiceBuilder
{
    public static DaiTechInvoiceModel Build(
        Order order,
        InvoiceSellerConfig seller,
        byte[]? stampBytes,
        Customer? customer,
        Address? billingAddress,
        Address? shippingAddress,
        OrderBillingSnapshot? billingSnapshot,
        OrderPaymentMeta? paymentMeta,
        PaymentMethodConfig? configuredPaymentMethod,
        IReadOnlyList<(OrderItem Item, Product? Product, string WarrantyName)> items,
        decimal giftCardDiscount)
    {
        var safeSeller = InvoiceSellerConfig.Sanitize(seller);
        var (shamsiDate, shamsiTime, shamsiDateTime) = DaiTechInvoicePdfGenerator.ToShamsiDateTime(order.CreatedOnUtc);
        var orderNumber = !string.IsNullOrWhiteSpace(order.CustomOrderNumber)
            ? order.CustomOrderNumber.Trim()
            : $"DT-{order.Id}";

        // ── BUYER (Bill-To): prefer frozen OrderBillingSnapshot for legal/tax immutability ──
        var isLegal = billingSnapshot?.LegalInvoice
            ?? order.LegalInvoice
            ?? (!string.IsNullOrWhiteSpace(billingAddress?.Company));

        var buyerType = isLegal ? "legal" : "individual";
        var firstName = FirstNonEmpty(billingSnapshot?.FirstName, billingAddress?.FirstName, customer?.Firstname);
        var lastName = FirstNonEmpty(billingSnapshot?.LastName, billingAddress?.LastName, customer?.Lastname);
        var fullPersonName = FirstNonEmpty(billingSnapshot?.FullName, $"{firstName} {lastName}".Trim(), customer?.Username, "مشتری دای‌تک");

        var companyName = FirstNonEmpty(billingSnapshot?.Company, billingAddress?.Company, customer?.Company);
        var displayName = isLegal && !string.IsNullOrWhiteSpace(companyName) ? companyName : fullPersonName;

        var buyerProvince = FirstNonEmpty(billingSnapshot?.Province, billingAddress?.County, shippingAddress?.County);
        var buyerCity = FirstNonEmpty(billingSnapshot?.City, billingAddress?.City, shippingAddress?.City);
        var buyerPostalCode = FirstNonEmpty(billingSnapshot?.ZipPostalCode, billingAddress?.ZipPostalCode, shippingAddress?.ZipPostalCode);
        var buyerPhone = FirstNonEmpty(billingSnapshot?.Phone, billingSnapshot?.LandlinePhone, billingAddress?.PhoneNumber, billingAddress?.LandlinePhone, customer?.Phone);
        var buyerAddress1 = FirstNonEmpty(billingSnapshot?.Address1, billingAddress?.Address1, shippingAddress?.Address1);
        var buyerAddress2 = FirstNonEmpty(billingSnapshot?.Address2, billingAddress?.Address2);
        var buyerAddress = JoinAddress(buyerAddress1, buyerAddress2);

        var buyer = new DaiTechInvoiceBuyer
        {
            BuyerType = buyerType,
            IsLegal = isLegal,
            BuyerTypeLabel = isLegal ? "شخص حقوقی" : "شخص حقیقی",
            DisplayName = displayName,
            RepresentativeName = isLegal ? fullPersonName : string.Empty,
            NationalCode = FirstNonEmpty(billingSnapshot?.NationalCode, billingAddress?.NationalCode, customer?.NationalCode),
            CompanyNationalId = FirstNonEmpty(billingSnapshot?.CompanyNationalId, customer?.NationalId),
            EconomicCode = FirstNonEmpty(billingSnapshot?.EconomicCode, customer?.EconomicCode, isLegal ? order.VatNumber : null),
            RegistrationNumber = FirstNonEmpty(billingSnapshot?.RegistrationNumber, customer?.RegistrationNumber),
            Province = buyerProvince,
            City = buyerCity,
            PostalCode = buyerPostalCode,
            Phone = buyerPhone,
            Address = buyerAddress,
            Email = FirstNonEmpty(billingSnapshot?.Email, billingAddress?.Email, customer?.Email)
        };

        // ── RECIPIENT (Ship-To) when distinct from Buyer ──
        DaiTechInvoiceRecipient? recipient = null;
        if (shippingAddress != null)
        {
            var recName = $"{shippingAddress.FirstName} {shippingAddress.LastName}".Trim();
            var recAddr = JoinAddress(shippingAddress.Address1, shippingAddress.Address2);
            var recPhone = FirstNonEmpty(shippingAddress.PhoneNumber, shippingAddress.LandlinePhone);
            var isDifferent =
                !string.Equals(NormalizeCompare(recName), NormalizeCompare(buyer.DisplayName), StringComparison.OrdinalIgnoreCase)
                || !string.Equals(NormalizeCompare(recAddr), NormalizeCompare(buyer.Address), StringComparison.OrdinalIgnoreCase)
                || (!string.IsNullOrWhiteSpace(recPhone) && !string.Equals(recPhone, buyer.Phone, StringComparison.OrdinalIgnoreCase));

            recipient = new DaiTechInvoiceRecipient
            {
                FullName = recName,
                Phone = recPhone,
                Province = shippingAddress.County ?? string.Empty,
                City = shippingAddress.City ?? string.Empty,
                PostalCode = shippingAddress.ZipPostalCode ?? string.Empty,
                Address = recAddr,
                IsDifferentFromBuyer = isDifferent
            };
        }

        // ── PAYMENT METADATA (Online IPG / BNPL Installments / Wallet / Offline) ──
        var resolvedMeta = paymentMeta ?? OrderPaymentMeta.FromConfig(
            configuredPaymentMethod,
            order.PaymentMethodSystemName ?? string.Empty,
            TranslateFallbackPaymentMethod(order.PaymentMethodSystemName),
            order.OrderTotal,
            order.AuthorizationTransactionId);

        var paidShamsi = order.PaidDateUtc.HasValue
            ? DaiTechInvoicePdfGenerator.ToShamsiDateTime(order.PaidDateUtc.Value).Full
            : string.Empty;

        var payment = new DaiTechInvoicePayment
        {
            MethodTitle = !string.IsNullOrWhiteSpace(resolvedMeta.Title)
                ? resolvedMeta.Title
                : TranslateFallbackPaymentMethod(order.PaymentMethodSystemName),
            Category = resolvedMeta.Category,
            CategoryLabel = !string.IsNullOrWhiteSpace(resolvedMeta.CategoryLabel)
                ? resolvedMeta.CategoryLabel
                : PaymentMethodConfig.GetCategoryLabel(resolvedMeta.Category),
            ProviderType = resolvedMeta.ProviderType,
            Status = TranslatePaymentStatus(order.PaymentStatusId),
            IsPaid = order.PaymentStatusId == 30,
            TransactionCode = FirstNonEmpty(order.AuthorizationTransactionCode, order.CaptureTransactionId),
            InstallmentCount = resolvedMeta.InstallmentCount,
            InstallmentAmount = resolvedMeta.InstallmentAmount,
            PaidDateShamsi = paidShamsi
        };

        // ── LINE ITEMS ──
        var invoiceItems = new List<DaiTechInvoiceItem>();
        decimal grossSum = 0m;
        decimal itemDiscSum = 0m;
        decimal netSum = 0m;
        decimal taxSum = 0m;
        decimal finalSum = 0m;

        var rowNum = 1;
        foreach (var entry in items)
        {
            var oi = entry.Item;
            var product = entry.Product;
            var qty = Math.Max(1, oi.Quantity);

            // In CheckoutController:
            //   oi.PriceInclTax        = effectiveUnitPrice * qty (net after product discount)
            //   oi.DiscountAmountInclTax = (oldPrice - effectiveUnitPrice) * qty
            var lineDiscount = Math.Max(0m, oi.DiscountAmountInclTax);
            var finalLine = Math.Max(0m, oi.PriceInclTax);
            var taxLine = Math.Max(0m, oi.PriceInclTax - oi.PriceExclTax);
            var netLine = Math.Max(0m, finalLine - taxLine);
            var grossLine = finalLine + lineDiscount;
            var unitPrice = qty > 0 ? Math.Round(grossLine / qty, 0, MidpointRounding.AwayFromZero) : oi.UnitPriceInclTax;

            var sku = FirstNonEmpty(product?.Sku, $"DT-{oi.ProductId}");
            var name = FirstNonEmpty(product?.Name, $"محصول #{oi.ProductId}");

            invoiceItems.Add(new DaiTechInvoiceItem
            {
                RowNumber = rowNum++,
                ProductId = oi.ProductId,
                Sku = sku,
                Name = name,
                Warranty = entry.WarrantyName ?? string.Empty,
                Quantity = qty,
                UnitPrice = unitPrice,
                GrossTotal = grossLine,
                DiscountAmount = lineDiscount,
                NetTotal = netLine,
                TaxAmount = taxLine,
                FinalTotal = finalLine
            });

            grossSum += grossLine;
            itemDiscSum += lineDiscount;
            netSum += netLine;
            taxSum += taxLine;
            finalSum += finalLine;
        }

        // If Order.OrderTax > 0 while line taxes were 0, reflect OrderTax on summary
        if (taxSum == 0m && order.OrderTax > 0m)
            taxSum = order.OrderTax;

        var orderDiscount = Math.Max(0m, order.OrderDiscount);
        var clubDiscount = Math.Max(0m, order.CustomerClubDiscount);
        var safeGiftCard = Math.Max(0m, giftCardDiscount);
        var totalDiscount = itemDiscSum + orderDiscount + clubDiscount + safeGiftCard;
        var shippingCost = Math.Max(0m, order.OrderShippingInclTax);
        var paymentFee = Math.Max(0m, order.PaymentMethodAdditionalFeeInclTax);
        var grandTotal = Math.Max(0m, order.OrderTotal);

        return new DaiTechInvoiceModel
        {
            OrderId = order.Id,
            OrderNumber = orderNumber,
            CreatedOnUtc = order.CreatedOnUtc,
            ShamsiDate = shamsiDate,
            ShamsiTime = shamsiTime,
            ShamsiDateTime = shamsiDateTime,
            OrderStatus = TranslateOrderStatus(order.OrderStatusId),
            CurrencyUnit = "تومان",
            Seller = safeSeller,
            Buyer = buyer,
            Recipient = recipient,
            Payment = payment,
            ShippingMethod = !string.IsNullOrWhiteSpace(order.ShippingMethod)
                ? order.ShippingMethod
                : (order.PickupInStore ? "تحویل حضوری از فروشگاه دای‌تک" : "ارسال استاندارد"),
            ShippingStatus = TranslateShippingStatus(order.ShippingStatusId),
            Items = invoiceItems,
            GrossItemsTotal = grossSum,
            ItemsDiscountTotal = itemDiscSum,
            ItemsNetTotal = netSum,
            TaxTotal = taxSum,
            ItemsGrandTotal = finalSum,
            OrderDiscount = orderDiscount,
            ClubDiscount = clubDiscount,
            GiftCardDiscount = safeGiftCard,
            TotalDiscount = totalDiscount,
            ShippingCost = shippingCost,
            PaymentAdditionalFee = paymentFee,
            GrandTotal = grandTotal,
            GrandTotalInWords = DaiTechInvoicePdfGenerator.NumberToPersianWords(grandTotal, "تومان"),
            Notes = order.CheckoutAttributeDescription ?? string.Empty,
            StampImageBytes = stampBytes
        };
    }

    private static string JoinAddress(string? a1, string? a2)
    {
        var parts = new[] { a1?.Trim(), a2?.Trim() }.Where(s => !string.IsNullOrWhiteSpace(s));
        return string.Join("، ", parts);
    }

    private static string FirstNonEmpty(params string?[] candidates)
    {
        foreach (var c in candidates)
        {
            if (!string.IsNullOrWhiteSpace(c))
                return c.Trim();
        }
        return string.Empty;
    }

    private static string NormalizeCompare(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        return value.Trim().Replace("‌", " ").Replace("  ", " ");
    }

    public static string TranslateOrderStatus(int id) => id switch
    {
        10 => "در انتظار بررسی",
        20 => "در حال پردازش",
        30 => "تکمیل‌شده",
        40 => "لغوشده",
        _ => "ثبت‌شده"
    };

    public static string TranslatePaymentStatus(int id) => id switch
    {
        10 => "در انتظار پرداخت",
        20 => "تأیید شده",
        30 => "پرداخت‌شده",
        40 => "مستردشده",
        50 => "باطل‌شده",
        _ => "نامشخص"
    };

    public static string TranslateShippingStatus(int id) => id switch
    {
        10 => "تحویل حضوری",
        20 => "آماده‌سازی جهت ارسال",
        25 => "ارسال جزئی",
        30 => "ارسال‌شده",
        40 => "تحویل‌شده",
        _ => "در انتظار ارسال"
    };

    public static string TranslateFallbackPaymentMethod(string? systemName)
    {
        var s = (systemName ?? string.Empty).Trim().ToLowerInvariant();
        if (s.Contains("snapp")) return "اسنپ‌پی (پرداخت اقساطی)";
        if (s.Contains("digipay")) return "دیجی‌پی (پرداخت اقساطی)";
        if (s.Contains("torob")) return "ترب‌پی (پرداخت اقساطی)";
        if (s.Contains("wallet")) return "پرداخت با کیف پول";
        if (s.Contains("cod") || s.Contains("cashondelivery")) return "پرداخت در محل";
        if (s.Contains("zarinpal")) return "درگاه زرین‌پال";
        if (s.Contains("behpardakht") || s.Contains("mellat")) return "به‌پرداخت ملت";
        if (s.Contains("saman") || s.Contains("sep")) return "درگاه سامان (سپ)";
        if (s.Contains("sandbox")) return "درگاه پرداخت آنلاین";
        return string.IsNullOrWhiteSpace(systemName) ? "پرداخت آنلاین" : systemName;
    }
}
