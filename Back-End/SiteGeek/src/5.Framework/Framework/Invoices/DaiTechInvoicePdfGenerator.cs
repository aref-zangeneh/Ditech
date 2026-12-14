#nullable enable
using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SharedKernel.Settings.Orders;
using STJ = System.Text.Json.Serialization;

namespace Framework.Invoices;

/// <summary>
/// Shared data model for DaiTech Official Sales Invoices
/// used by Storefront API (/api/orders/{id}/invoice &amp; /invoice/pdf),
/// Admin Panel HTML/Print View (/Admin/Order/CustomPdfInvoice),
/// and Admin Panel PDF Download (/Admin/Order/PdfInvoice).
/// </summary>
public sealed class DaiTechInvoiceModel
{
    [JsonProperty("orderId"), STJ.JsonPropertyName("orderId")]
    public int OrderId { get; set; }

    [JsonProperty("orderNumber"), STJ.JsonPropertyName("orderNumber")]
    public string OrderNumber { get; set; } = string.Empty;

    [JsonProperty("createdOnUtc"), STJ.JsonPropertyName("createdOnUtc")]
    public DateTime CreatedOnUtc { get; set; }

    [JsonProperty("shamsiDate"), STJ.JsonPropertyName("shamsiDate")]
    public string ShamsiDate { get; set; } = string.Empty;

    [JsonProperty("shamsiTime"), STJ.JsonPropertyName("shamsiTime")]
    public string ShamsiTime { get; set; } = string.Empty;

    [JsonProperty("shamsiDateTime"), STJ.JsonPropertyName("shamsiDateTime")]
    public string ShamsiDateTime { get; set; } = string.Empty;

    [JsonProperty("orderStatus"), STJ.JsonPropertyName("orderStatus")]
    public string OrderStatus { get; set; } = string.Empty;

    [JsonProperty("currencyUnit"), STJ.JsonPropertyName("currencyUnit")]
    public string CurrencyUnit { get; set; } = "تومان";

    [JsonProperty("seller"), STJ.JsonPropertyName("seller")]
    public InvoiceSellerConfig Seller { get; set; } = InvoiceSellerConfig.CreateDefault();

    [JsonProperty("buyer"), STJ.JsonPropertyName("buyer")]
    public DaiTechInvoiceBuyer Buyer { get; set; } = new();

    [JsonProperty("recipient"), STJ.JsonPropertyName("recipient")]
    public DaiTechInvoiceRecipient? Recipient { get; set; }

    [JsonProperty("payment"), STJ.JsonPropertyName("payment")]
    public DaiTechInvoicePayment Payment { get; set; } = new();

    [JsonProperty("shippingMethod"), STJ.JsonPropertyName("shippingMethod")]
    public string ShippingMethod { get; set; } = string.Empty;

    [JsonProperty("shippingStatus"), STJ.JsonPropertyName("shippingStatus")]
    public string ShippingStatus { get; set; } = string.Empty;

    [JsonProperty("items"), STJ.JsonPropertyName("items")]
    public List<DaiTechInvoiceItem> Items { get; set; } = new();

    [JsonProperty("grossItemsTotal"), STJ.JsonPropertyName("grossItemsTotal")]
    public decimal GrossItemsTotal { get; set; }

    [JsonProperty("itemsDiscountTotal"), STJ.JsonPropertyName("itemsDiscountTotal")]
    public decimal ItemsDiscountTotal { get; set; }

    [JsonProperty("itemsNetTotal"), STJ.JsonPropertyName("itemsNetTotal")]
    public decimal ItemsNetTotal { get; set; }

    [JsonProperty("taxTotal"), STJ.JsonPropertyName("taxTotal")]
    public decimal TaxTotal { get; set; }

    [JsonProperty("itemsGrandTotal"), STJ.JsonPropertyName("itemsGrandTotal")]
    public decimal ItemsGrandTotal { get; set; }

    [JsonProperty("orderDiscount"), STJ.JsonPropertyName("orderDiscount")]
    public decimal OrderDiscount { get; set; }

    [JsonProperty("clubDiscount"), STJ.JsonPropertyName("clubDiscount")]
    public decimal ClubDiscount { get; set; }

    [JsonProperty("giftCardDiscount"), STJ.JsonPropertyName("giftCardDiscount")]
    public decimal GiftCardDiscount { get; set; }

    [JsonProperty("totalDiscount"), STJ.JsonPropertyName("totalDiscount")]
    public decimal TotalDiscount { get; set; }

    [JsonProperty("shippingCost"), STJ.JsonPropertyName("shippingCost")]
    public decimal ShippingCost { get; set; }

    [JsonProperty("paymentAdditionalFee"), STJ.JsonPropertyName("paymentAdditionalFee")]
    public decimal PaymentAdditionalFee { get; set; }

    [JsonProperty("grandTotal"), STJ.JsonPropertyName("grandTotal")]
    public decimal GrandTotal { get; set; }

    [JsonProperty("grandTotalInWords"), STJ.JsonPropertyName("grandTotalInWords")]
    public string GrandTotalInWords { get; set; } = string.Empty;

    [JsonProperty("notes"), STJ.JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;

    [JsonIgnore, STJ.JsonIgnore]
    public byte[]? StampImageBytes { get; set; }
}

public sealed class DaiTechInvoiceBuyer
{
    [JsonProperty("buyerType"), STJ.JsonPropertyName("buyerType")]
    public string BuyerType { get; set; } = "individual";

    [JsonProperty("isLegal"), STJ.JsonPropertyName("isLegal")]
    public bool IsLegal { get; set; }

    [JsonProperty("buyerTypeLabel"), STJ.JsonPropertyName("buyerTypeLabel")]
    public string BuyerTypeLabel { get; set; } = "شخص حقیقی";

    [JsonProperty("displayName"), STJ.JsonPropertyName("displayName")]
    public string DisplayName { get; set; } = string.Empty;

    [JsonProperty("representativeName"), STJ.JsonPropertyName("representativeName")]
    public string RepresentativeName { get; set; } = string.Empty;

    [JsonProperty("nationalCode"), STJ.JsonPropertyName("nationalCode")]
    public string NationalCode { get; set; } = string.Empty;

    [JsonProperty("companyNationalId"), STJ.JsonPropertyName("companyNationalId")]
    public string CompanyNationalId { get; set; } = string.Empty;

    [JsonProperty("economicCode"), STJ.JsonPropertyName("economicCode")]
    public string EconomicCode { get; set; } = string.Empty;

    [JsonProperty("registrationNumber"), STJ.JsonPropertyName("registrationNumber")]
    public string RegistrationNumber { get; set; } = string.Empty;

    [JsonProperty("province"), STJ.JsonPropertyName("province")]
    public string Province { get; set; } = string.Empty;

    [JsonProperty("city"), STJ.JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;

    [JsonProperty("postalCode"), STJ.JsonPropertyName("postalCode")]
    public string PostalCode { get; set; } = string.Empty;

    [JsonProperty("phone"), STJ.JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("address"), STJ.JsonPropertyName("address")]
    public string Address { get; set; } = string.Empty;

    [JsonProperty("email"), STJ.JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}

public sealed class DaiTechInvoiceRecipient
{
    [JsonProperty("fullName"), STJ.JsonPropertyName("fullName")]
    public string FullName { get; set; } = string.Empty;

    [JsonProperty("phone"), STJ.JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("province"), STJ.JsonPropertyName("province")]
    public string Province { get; set; } = string.Empty;

    [JsonProperty("city"), STJ.JsonPropertyName("city")]
    public string City { get; set; } = string.Empty;

    [JsonProperty("postalCode"), STJ.JsonPropertyName("postalCode")]
    public string PostalCode { get; set; } = string.Empty;

    [JsonProperty("address"), STJ.JsonPropertyName("address")]
    public string Address { get; set; } = string.Empty;

    [JsonProperty("isDifferentFromBuyer"), STJ.JsonPropertyName("isDifferentFromBuyer")]
    public bool IsDifferentFromBuyer { get; set; }
}

public sealed class DaiTechInvoicePayment
{
    [JsonProperty("methodTitle"), STJ.JsonPropertyName("methodTitle")]
    public string MethodTitle { get; set; } = string.Empty;

    [JsonProperty("category"), STJ.JsonPropertyName("category")]
    public string Category { get; set; } = "online_gateway";

    [JsonProperty("categoryLabel"), STJ.JsonPropertyName("categoryLabel")]
    public string CategoryLabel { get; set; } = "پرداخت آنلاین (درگاه بانکی)";

    [JsonProperty("providerType"), STJ.JsonPropertyName("providerType")]
    public string ProviderType { get; set; } = string.Empty;

    [JsonProperty("status"), STJ.JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonProperty("isPaid"), STJ.JsonPropertyName("isPaid")]
    public bool IsPaid { get; set; }

    [JsonProperty("transactionCode"), STJ.JsonPropertyName("transactionCode")]
    public string TransactionCode { get; set; } = string.Empty;

    [JsonProperty("installmentCount"), STJ.JsonPropertyName("installmentCount")]
    public int InstallmentCount { get; set; } = 1;

    [JsonProperty("installmentAmount"), STJ.JsonPropertyName("installmentAmount")]
    public decimal InstallmentAmount { get; set; }

    [JsonProperty("paidDateShamsi"), STJ.JsonPropertyName("paidDateShamsi")]
    public string PaidDateShamsi { get; set; } = string.Empty;
}

public sealed class DaiTechInvoiceItem
{
    [JsonProperty("rowNumber"), STJ.JsonPropertyName("rowNumber")]
    public int RowNumber { get; set; }

    [JsonProperty("productId"), STJ.JsonPropertyName("productId")]
    public int ProductId { get; set; }

    [JsonProperty("sku"), STJ.JsonPropertyName("sku")]
    public string Sku { get; set; } = string.Empty;

    [JsonProperty("name"), STJ.JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("warranty"), STJ.JsonPropertyName("warranty")]
    public string Warranty { get; set; } = string.Empty;

    [JsonProperty("quantity"), STJ.JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonProperty("unitPrice"), STJ.JsonPropertyName("unitPrice")]
    public decimal UnitPrice { get; set; }

    [JsonProperty("grossTotal"), STJ.JsonPropertyName("grossTotal")]
    public decimal GrossTotal { get; set; }

    [JsonProperty("discountAmount"), STJ.JsonPropertyName("discountAmount")]
    public decimal DiscountAmount { get; set; }

    [JsonProperty("netTotal"), STJ.JsonPropertyName("netTotal")]
    public decimal NetTotal { get; set; }

    [JsonProperty("taxAmount"), STJ.JsonPropertyName("taxAmount")]
    public decimal TaxAmount { get; set; }

    [JsonProperty("finalTotal"), STJ.JsonPropertyName("finalTotal")]
    public decimal FinalTotal { get; set; }
}

/// <summary>
/// Generates pixel-faithful Persian RTL vector PDF official sales invoices for DaiTech
/// using QuestPDF 2025.5.0 with embedded Yekan Bakh FaNum TTF fonts.
/// </summary>
public static class DaiTechInvoicePdfGenerator
{
    private const string FontRegular = "DaiTechYekanRegular";
    private const string FontMedium = "DaiTechYekanMedium";
    private const string FontBold = "DaiTechYekanBold";

    private static readonly object FontInitLock = new();
    private static bool _fontsInitialized;
    private static bool _customFontsLoaded;

    private static readonly PersianCalendar ShamsiCalendar = new();

    public static string ToPersianDigits(string? input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        var sb = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            if (ch >= '0' && ch <= '9')
                sb.Append((char)('\u06F0' + (ch - '0')));
            else if (ch >= '\u0660' && ch <= '\u0669')
                sb.Append((char)('\u06F0' + (ch - '\u0660')));
            else
                sb.Append(ch);
        }
        return sb.ToString();
    }

    public static string FormatToman(decimal value)
    {
        var rounded = Math.Round(value, 0, MidpointRounding.AwayFromZero);
        var formatted = rounded.ToString("#,0", CultureInfo.InvariantCulture);
        return ToPersianDigits(formatted);
    }

    public static (string Date, string Time, string Full) ToShamsiDateTime(DateTime utcDateTime)
    {
        var utc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
        var tehran = utc.AddHours(3).AddMinutes(30);
        var year = ShamsiCalendar.GetYear(tehran);
        var month = ShamsiCalendar.GetMonth(tehran);
        var day = ShamsiCalendar.GetDayOfMonth(tehran);
        var date = ToPersianDigits($"{year:0000}-{month:00}-{day:00}");
        var time = ToPersianDigits($"{tehran.Hour:00}:{tehran.Minute:00}");
        return (date, time, $"{date} {time}");
    }

    public static string NumberToPersianWords(decimal amount, string unit = "تومان")
    {
        var n = (long)Math.Round(Math.Abs(amount), 0, MidpointRounding.AwayFromZero);
        if (n == 0)
            return $"صفر {unit}";

        string[] ones = { "", "یک", "دو", "سه", "چهار", "پنج", "شش", "هفت", "هشت", "نه" };
        string[] teens = { "ده", "یازده", "دوازده", "سیزده", "چهارده", "پانزده", "شانزده", "هفده", "هجده", "نوزده" };
        string[] tens = { "", "", "بیست", "سی", "چهل", "پنجاه", "شصت", "هفتاد", "هشتاد", "نود" };
        string[] hundreds = { "", "یکصد", "دویست", "سیصد", "چهارصد", "پانصد", "ششصد", "هفتصد", "هشتصد", "نهصد" };
        string[] scales = { "", "هزار", "میلیون", "میلیارد", "تریلیون" };

        var parts = new List<string>();
        var scaleIdx = 0;

        while (n > 0 && scaleIdx < scales.Length)
        {
            var chunk = (int)(n % 1000);
            if (chunk > 0)
            {
                var sub = new List<string>();
                var h = chunk / 100;
                var rem = chunk % 100;
                if (h > 0) sub.Add(hundreds[h]);
                if (rem >= 10 && rem <= 19)
                {
                    sub.Add(teens[rem - 10]);
                }
                else
                {
                    var t = rem / 10;
                    var o = rem % 10;
                    if (t > 0) sub.Add(tens[t]);
                    if (o > 0) sub.Add(ones[o]);
                }

                var chunkText = string.Join(" و ", sub);
                if (!string.IsNullOrEmpty(scales[scaleIdx]))
                    chunkText = $"{chunkText} {scales[scaleIdx]}";

                parts.Insert(0, chunkText);
            }
            n /= 1000;
            scaleIdx++;
        }

        return $"{string.Join(" و ", parts)} {unit}";
    }

    private static void EnsureInitialized()
    {
        if (_fontsInitialized) return;
        lock (FontInitLock)
        {
            if (_fontsInitialized) return;

            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;

            var baseDir = AppContext.BaseDirectory;
            var cwd = Directory.GetCurrentDirectory();
            var candidateDirs = new[]
            {
                Path.Combine(baseDir, "App_Data", "InvoiceAssets", "fonts"),
                Path.Combine(cwd, "App_Data", "InvoiceAssets", "fonts"),
                Path.Combine(cwd, "wwwroot", "css", "admin", "fonts", "FaNum"),
                Path.Combine(baseDir, "wwwroot", "css", "admin", "fonts", "FaNum"),
                Path.Combine(cwd, "App_Data", "Pdf"),
                Path.Combine(baseDir, "App_Data", "Pdf"),
            };

            string? fontDir = candidateDirs.FirstOrDefault(d =>
                Directory.Exists(d) && File.Exists(Path.Combine(d, "Yekan Bakh FaNum 04 Regular.ttf")));

            if (fontDir != null)
            {
                RegisterFontSafe(FontRegular, Path.Combine(fontDir, "Yekan Bakh FaNum 04 Regular.ttf"));
                RegisterFontSafe(FontMedium, Path.Combine(fontDir, "Yekan Bakh FaNum 05 Medium.ttf"));
                RegisterFontSafe(FontBold, Path.Combine(fontDir, "Yekan Bakh FaNum 06 Bold.ttf"));
                _customFontsLoaded = true;
            }
            else
            {
                // Fallback to FreeSerif if Yekan Bakh TTFs are unavailable in a dev environment
                var freeSerif = candidateDirs
                    .Select(d => Path.Combine(d, "FreeSerif.ttf"))
                    .FirstOrDefault(File.Exists);
                if (freeSerif != null)
                {
                    RegisterFontSafe(FontRegular, freeSerif);
                    RegisterFontSafe(FontMedium, freeSerif);
                    RegisterFontSafe(FontBold, freeSerif);
                    _customFontsLoaded = true;
                }
            }

            _fontsInitialized = true;
        }
    }

    private static void RegisterFontSafe(string customName, string filePath)
    {
        if (!File.Exists(filePath)) return;
        using var stream = File.OpenRead(filePath);
        FontManager.RegisterFontWithCustomName(customName, stream);
    }

    public static byte[] GeneratePdf(DaiTechInvoiceModel model)
    {
        EnsureInitialized();

        var seller = InvoiceSellerConfig.Sanitize(model.Seller);
        var fReg = _customFontsLoaded ? FontRegular : Fonts.Arial;
        var fMed = _customFontsLoaded ? FontMedium : Fonts.Arial;
        var fBold = _customFontsLoaded ? FontBold : Fonts.Arial;

        const string borderColor = "#C4C7CE";
        const string headerBarBg = "#BFC2C7";
        const string textPrimary = "#252930";
        const string textMuted = "#535863";
        const string rowBorder = "#E0E2E7";

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(22);
                page.MarginVertical(20);
                page.PageColor(Colors.White);
                page.ContentFromRightToLeft();
                page.DefaultTextStyle(x => x.FontFamily(fReg).FontSize(8.5f).FontColor(textPrimary));

                // Faint diagonal DaiTech watermark spanning behind Buyer & Items boxes
                if (!string.IsNullOrWhiteSpace(seller.WatermarkText))
                {
                    page.Background().Layers(layers =>
                    {
                        layers.PrimaryLayer().Column(bg =>
                        {
                            bg.Item().PaddingTop(230).AlignCenter().Rotate(-33)
                                .Text(seller.WatermarkText)
                                .FontFamily(fBold)
                                .FontSize(128)
                                .FontColor("#F0F2F5");
                        });
                    });
                }

                page.Content().Column(col =>
                {
                    col.Spacing(12);

                    // ── TOP HEADER BAR ─────────────────────────────────────────────
                    col.Item().PaddingBottom(2).Row(row =>
                    {
                        row.RelativeItem(1).AlignRight().AlignMiddle().Text(t =>
                        {
                            t.Span("شماره سفارش سایت: ").FontFamily(fMed).FontSize(8.5f).FontColor(textMuted);
                            t.Span(LtrCode(model.OrderNumber)).FontFamily(fBold).FontSize(8.8f).FontColor(textPrimary);
                        });

                        row.RelativeItem(1).AlignCenter().AlignMiddle()
                            .Text(seller.InvoiceTitle)
                            .FontFamily(fBold).FontSize(13.5f).FontColor("#1D2129");

                        row.RelativeItem(1).AlignLeft().AlignMiddle().Text(t =>
                        {
                            t.Span("تاریخ: ").FontFamily(fMed).FontSize(8.5f).FontColor(textMuted);
                            t.Span(model.ShamsiDateTime).FontFamily(fMed).FontSize(8.5f).FontColor(textPrimary);
                        });
                    });

                    // ── BOX 1: SELLER INFO (مشخصات فروشنده) ────────────────────────
                    col.Item()
                        .Border(0.9f).BorderColor(borderColor)
                        .Background(Colors.White)
                        .Column(card =>
                        {
                            card.Item()
                                .Background(headerBarBg)
                                .PaddingVertical(5.5f)
                                .AlignCenter()
                                .Text("مشخصات فروشنده")
                                .FontFamily(fBold).FontSize(9.5f).FontColor("#23272F");

                            card.Item().PaddingHorizontal(14).PaddingVertical(10).Column(body =>
                            {
                                body.Spacing(7);

                                body.Item().Row(r =>
                                {
                                    r.RelativeItem(1.6f).AlignRight().Text(t =>
                                    {
                                        t.Span("نام شخص حقیقی/حقوقی: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(seller.SellerName).FontFamily(fBold).FontColor(textPrimary);
                                    });
                                    r.RelativeItem(1.0f).AlignCenter().Text(t =>
                                    {
                                        t.Span("شناسه ملی: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(ToPersianDigits(string.IsNullOrWhiteSpace(seller.NationalId) ? "—" : seller.NationalId)).FontFamily(fMed);
                                    });
                                    r.RelativeItem(1.1f).AlignLeft().Text(t =>
                                    {
                                        t.Span("شماره اقتصادی: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(ToPersianDigits(string.IsNullOrWhiteSpace(seller.EconomicCode) ? "—" : seller.EconomicCode)).FontFamily(fMed);
                                    });
                                });

                                body.Item().Row(r =>
                                {
                                    r.RelativeItem(1.2f).AlignRight().Text(t =>
                                    {
                                        t.Span("استان: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(seller.Province).FontFamily(fMed);
                                    });
                                    r.RelativeItem(1.0f).AlignCenter().Text(t =>
                                    {
                                        t.Span("شهر: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(seller.City).FontFamily(fMed);
                                    });
                                    r.RelativeItem(1.0f).AlignCenter().Text(t =>
                                    {
                                        t.Span("کد پستی: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(ToPersianDigits(string.IsNullOrWhiteSpace(seller.PostalCode) ? "—" : seller.PostalCode)).FontFamily(fMed);
                                    });
                                    if (!string.IsNullOrWhiteSpace(seller.RegistrationNumber))
                                    {
                                        r.RelativeItem(0.9f).AlignLeft().Text(t =>
                                        {
                                            t.Span("شماره ثبت: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(seller.RegistrationNumber)).FontFamily(fMed);
                                        });
                                    }
                                });

                                body.Item().Row(r =>
                                {
                                    r.RelativeItem(2.6f).AlignRight().Text(t =>
                                    {
                                        t.Span("نشانی: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(ToPersianDigits(seller.Address)).FontFamily(fReg);
                                    });
                                    r.RelativeItem(1.0f).AlignLeft().Text(t =>
                                    {
                                        t.Span("تلفن: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(LtrCode(ToPersianDigits(seller.Phone))).FontFamily(fMed);
                                    });
                                });
                            });
                        });

                    // ── BOX 2: BUYER INFO (مشخصات خریدار) ──────────────────────────
                    col.Item()
                        .Border(0.9f).BorderColor(borderColor)
                        .Column(card =>
                        {
                            card.Item()
                                .Background(headerBarBg)
                                .PaddingVertical(5.5f)
                                .AlignCenter()
                                .Text(model.Buyer.IsLegal ? "مشخصات خریدار (شخص حقوقی)" : "مشخصات خریدار (شخص حقیقی)")
                                .FontFamily(fBold).FontSize(9.5f).FontColor("#23272F");

                            card.Item().PaddingHorizontal(14).PaddingVertical(10).Column(body =>
                            {
                                body.Spacing(7);

                                if (model.Buyer.IsLegal)
                                {
                                    body.Item().Row(r =>
                                    {
                                        r.RelativeItem(1.6f).AlignRight().Text(t =>
                                        {
                                            t.Span("نام شخص حقوقی: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(model.Buyer.DisplayName).FontFamily(fBold);
                                        });
                                        r.RelativeItem(1.0f).AlignCenter().Text(t =>
                                        {
                                            t.Span("شناسه ملی: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.CompanyNationalId))).FontFamily(fMed);
                                        });
                                        r.RelativeItem(1.1f).AlignLeft().Text(t =>
                                        {
                                            t.Span("شماره اقتصادی: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.EconomicCode))).FontFamily(fMed);
                                        });
                                    });

                                    body.Item().Row(r =>
                                    {
                                        r.RelativeItem(1.0f).AlignRight().Text(t =>
                                        {
                                            t.Span("شماره ثبت: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.RegistrationNumber))).FontFamily(fMed);
                                        });
                                        r.RelativeItem(0.9f).AlignCenter().Text(t =>
                                        {
                                            t.Span("استان: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(OrDash(model.Buyer.Province)).FontFamily(fMed);
                                        });
                                        r.RelativeItem(0.9f).AlignCenter().Text(t =>
                                        {
                                            t.Span("شهر: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(OrDash(model.Buyer.City)).FontFamily(fMed);
                                        });
                                        r.RelativeItem(1.0f).AlignLeft().Text(t =>
                                        {
                                            t.Span("کد پستی: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.PostalCode))).FontFamily(fMed);
                                        });
                                    });

                                    body.Item().Row(r =>
                                    {
                                        r.RelativeItem(2.3f).AlignRight().Text(t =>
                                        {
                                            t.Span("نشانی: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.Address))).FontFamily(fReg);
                                        });
                                        r.RelativeItem(1.1f).AlignLeft().Text(t =>
                                        {
                                            t.Span("تلفن: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.Phone))).FontFamily(fMed);
                                        });
                                    });

                                    if (!string.IsNullOrWhiteSpace(model.Buyer.RepresentativeName))
                                    {
                                        body.Item().AlignRight().Text(t =>
                                        {
                                            t.Span("نماینده خریدار: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(model.Buyer.RepresentativeName).FontFamily(fMed);
                                        });
                                    }
                                }
                                else
                                {
                                    body.Item().Row(r =>
                                    {
                                        r.RelativeItem(1.6f).AlignRight().Text(t =>
                                        {
                                            t.Span("نام شخص حقیقی/حقوقی: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(OrDash(model.Buyer.DisplayName)).FontFamily(fBold);
                                        });
                                        r.RelativeItem(1.0f).AlignCenter().Text(t =>
                                        {
                                            t.Span("کد ملی: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.NationalCode))).FontFamily(fMed);
                                        });
                                        r.RelativeItem(1.0f).AlignLeft().Text(t =>
                                        {
                                            t.Span("تلفن: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.Phone))).FontFamily(fMed);
                                        });
                                    });

                                    body.Item().Row(r =>
                                    {
                                        r.RelativeItem(1.2f).AlignRight().Text(t =>
                                        {
                                            t.Span("استان: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(OrDash(model.Buyer.Province)).FontFamily(fMed);
                                        });
                                        r.RelativeItem(1.1f).AlignCenter().Text(t =>
                                        {
                                            t.Span("شهر: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(OrDash(model.Buyer.City)).FontFamily(fMed);
                                        });
                                        r.RelativeItem(1.2f).AlignLeft().Text(t =>
                                        {
                                            t.Span("کد پستی: ").FontFamily(fMed).FontColor(textMuted);
                                            t.Span(ToPersianDigits(OrDash(model.Buyer.PostalCode))).FontFamily(fMed);
                                        });
                                    });

                                    body.Item().AlignRight().Text(t =>
                                    {
                                        t.Span("نشانی: ").FontFamily(fMed).FontColor(textMuted);
                                        t.Span(ToPersianDigits(OrDash(model.Buyer.Address))).FontFamily(fReg);
                                    });
                                }

                                // Separate Ship-To / Recipient strip if recipient differs from Bill-To buyer
                                if (model.Recipient != null && model.Recipient.IsDifferentFromBuyer && !string.IsNullOrWhiteSpace(model.Recipient.FullName))
                                {
                                    body.Item().PaddingTop(4).BorderTop(0.6f).BorderColor(rowBorder).PaddingTop(5).Row(r =>
                                    {
                                        r.RelativeItem(1).AlignRight().Text(t =>
                                        {
                                            t.Span("تحویل‌گیرنده (نشانی ارسال): ").FontFamily(fBold).FontSize(8f).FontColor(textMuted);
                                            t.Span(model.Recipient.FullName).FontFamily(fMed).FontSize(8f);
                                            if (!string.IsNullOrWhiteSpace(model.Recipient.Phone))
                                                t.Span($" | تلفن: {ToPersianDigits(model.Recipient.Phone)}").FontSize(8f);
                                            if (!string.IsNullOrWhiteSpace(model.Recipient.Address))
                                            {
                                                var loc = string.Join("، ", new[] { model.Recipient.Province, model.Recipient.City, model.Recipient.Address }.Where(s => !string.IsNullOrWhiteSpace(s)));
                                                t.Span($" | نشانی: {ToPersianDigits(loc)}").FontSize(8f);
                                            }
                                            if (!string.IsNullOrWhiteSpace(model.Recipient.PostalCode))
                                                t.Span($" | کد پستی: {ToPersianDigits(model.Recipient.PostalCode)}").FontSize(8f);
                                        });
                                    });
                                }
                            });
                        });

                    // ── BOX 3: ITEMS TABLE + TOTALS & PAYMENT SUMMARY (مشخصات کالا) ──
                    col.Item()
                        .Border(0.9f).BorderColor(borderColor)
                        .Column(card =>
                        {
                            card.Item()
                                .Background(headerBarBg)
                                .PaddingVertical(5.5f)
                                .AlignCenter()
                                .Text("مشخصات کالا")
                                .FontFamily(fBold).FontSize(9.5f).FontColor("#23272F");

                            // 10-column RTL Product Table matching attached reference PDF
                            card.Item().PaddingHorizontal(10).PaddingTop(8).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(22);    // 1. ردیف
                                    columns.ConstantColumn(66);    // 2. کد کالا
                                    columns.RelativeColumn(2.5f);  // 3. نام محصول
                                    columns.ConstantColumn(26);    // 4. تعداد
                                    columns.RelativeColumn(0.95f); // 5. فی
                                    columns.RelativeColumn(1.0f);  // 6. مبلغ کل (تومان)
                                    columns.RelativeColumn(0.88f); // 7. مبلغ تخفیف
                                    columns.RelativeColumn(1.0f);  // 8. مبلغ کل پس از تخفیف
                                    columns.RelativeColumn(0.82f); // 9. مالیات و عوارض
                                    columns.RelativeColumn(1.05f); // 10. مبلغ کل + مالیات و عوارض
                                });

                                static IContainer HeaderCell(IContainer c) =>
                                    c.BorderBottom(0.9f).BorderColor("#C9CCD2")
                                     .PaddingVertical(6).PaddingHorizontal(2)
                                     .AlignCenter().AlignMiddle();

                                table.Header(header =>
                                {
                                    header.Cell().Element(HeaderCell).Text("ردیف").FontFamily(fMed).FontSize(7.5f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text("کد کالا").FontFamily(fMed).FontSize(7.5f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text("نام محصول").FontFamily(fMed).FontSize(7.5f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text("تعداد").FontFamily(fMed).FontSize(7.5f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text("فی").FontFamily(fMed).FontSize(7.5f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text($"مبلغ کل\n({model.CurrencyUnit})").FontFamily(fMed).FontSize(7.3f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text("مبلغ\nتخفیف").FontFamily(fMed).FontSize(7.3f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text("مبلغ کل پس\nاز تخفیف").FontFamily(fMed).FontSize(7.3f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text("مالیات و\nعوارض").FontFamily(fMed).FontSize(7.3f).FontColor(textMuted);
                                    header.Cell().Element(HeaderCell).Text("مبلغ کل +\nمالیات و\nعوارض").FontFamily(fMed).FontSize(7.3f).FontColor(textMuted);
                                });

                                static IContainer DataCell(IContainer c) =>
                                    c.BorderBottom(0.6f).BorderColor(rowBorder)
                                     .PaddingVertical(7).PaddingHorizontal(2)
                                     .AlignCenter().AlignMiddle();

                                foreach (var item in model.Items)
                                {
                                    var fullTitle = string.IsNullOrWhiteSpace(item.Warranty)
                                        ? item.Name
                                        : $"{item.Name} — {item.Warranty}";

                                    table.Cell().Element(DataCell).Text(ToPersianDigits(item.RowNumber.ToString())).FontSize(7.8f);
                                    table.Cell().Element(DataCell).Text(LtrCode(OrDash(item.Sku))).FontSize(7.2f);
                                    table.Cell().Element(DataCell).AlignRight().PaddingHorizontal(4).Text(fullTitle).FontFamily(fMed).FontSize(7.7f);
                                    table.Cell().Element(DataCell).Text(ToPersianDigits(item.Quantity.ToString())).FontSize(7.8f);
                                    table.Cell().Element(DataCell).Text(FormatToman(item.UnitPrice)).FontSize(7.6f);
                                    table.Cell().Element(DataCell).Text(FormatToman(item.GrossTotal)).FontSize(7.6f);
                                    table.Cell().Element(DataCell).Text(item.DiscountAmount > 0 ? FormatToman(item.DiscountAmount) : "۰").FontSize(7.6f);
                                    table.Cell().Element(DataCell).Text(FormatToman(item.NetTotal)).FontSize(7.6f);
                                    table.Cell().Element(DataCell).Text(item.TaxAmount > 0 ? FormatToman(item.TaxAmount) : "۰").FontSize(7.6f);
                                    table.Cell().Element(DataCell).Text(FormatToman(item.FinalTotal)).FontFamily(fBold).FontSize(7.7f);
                                }

                                // Summary "جمع کل" row matching reference PDF
                                static IContainer TotalCell(IContainer c) =>
                                    c.PaddingVertical(7).PaddingHorizontal(2)
                                     .AlignCenter().AlignMiddle();

                                table.Cell().ColumnSpan(4).Element(TotalCell).Text(string.Empty);
                                table.Cell().Element(TotalCell).Text("جمع کل").FontFamily(fBold).FontSize(8.2f);
                                table.Cell().Element(TotalCell).Text(model.GrossItemsTotal > 0 ? FormatToman(model.GrossItemsTotal) : "-").FontSize(7.7f);
                                table.Cell().Element(TotalCell).Text(model.ItemsDiscountTotal > 0 ? FormatToman(model.ItemsDiscountTotal) : "-").FontSize(7.7f);
                                table.Cell().Element(TotalCell).Text(model.ItemsNetTotal > 0 ? FormatToman(model.ItemsNetTotal) : "-").FontSize(7.7f);
                                table.Cell().Element(TotalCell).Text(model.TaxTotal > 0 ? FormatToman(model.TaxTotal) : "-").FontSize(7.7f);
                                table.Cell().Element(TotalCell).Text(FormatToman(model.ItemsGrandTotal)).FontFamily(fBold).FontSize(8.2f);
                            });

                            // Bottom 2-column section: Right = Payment/Shipping/Words, Left = Rounded Summary Pills
                            card.Item().PaddingHorizontal(14).PaddingTop(12).PaddingBottom(14).Row(summaryRow =>
                            {
                                // Right side: Payment Method, Installments, Status, Shipping & Amount in Words
                                summaryRow.RelativeItem(1.25f).PaddingLeft(12).AlignMiddle().Column(payCol =>
                                {
                                    payCol.Spacing(5);

                                    payCol.Item().AlignRight().Text(t =>
                                    {
                                        t.Span("نحوه پرداخت: ").FontFamily(fMed).FontSize(8.2f).FontColor(textMuted);
                                        t.Span(model.Payment.CategoryLabel).FontFamily(fBold).FontSize(8.2f);
                                        if (!string.IsNullOrWhiteSpace(model.Payment.MethodTitle))
                                            t.Span($" — {model.Payment.MethodTitle}").FontFamily(fMed).FontSize(8.2f);
                                    });

                                    if (string.Equals(model.Payment.Category, "installment", StringComparison.OrdinalIgnoreCase) && model.Payment.InstallmentCount > 1)
                                    {
                                        payCol.Item().AlignRight().Text(t =>
                                        {
                                            t.Span("طرح اقساطی: ").FontFamily(fMed).FontSize(8.1f).FontColor(textMuted);
                                            t.Span($"{ToPersianDigits(model.Payment.InstallmentCount.ToString())} قسط ماهانه به مبلغ {FormatToman(model.Payment.InstallmentAmount)} {model.CurrencyUnit}").FontFamily(fMed).FontSize(8.1f);
                                        });
                                    }

                                    payCol.Item().AlignRight().Text(t =>
                                    {
                                        t.Span("وضعیت پرداخت: ").FontFamily(fMed).FontSize(8.1f).FontColor(textMuted);
                                        t.Span(OrDash(model.Payment.Status)).FontFamily(fBold).FontSize(8.1f);
                                        if (!string.IsNullOrWhiteSpace(model.Payment.TransactionCode))
                                            t.Span($"  |  کد پیگیری: {LtrCode(model.Payment.TransactionCode)}").FontFamily(fMed).FontSize(7.9f).FontColor(textMuted);
                                    });

                                    if (!string.IsNullOrWhiteSpace(model.ShippingMethod))
                                    {
                                        payCol.Item().AlignRight().Text(t =>
                                        {
                                            t.Span("روش ارسال: ").FontFamily(fMed).FontSize(8.1f).FontColor(textMuted);
                                            t.Span(model.ShippingMethod).FontFamily(fMed).FontSize(8.1f);
                                        });
                                    }

                                    var discountBreakdownParts = new List<string>();
                                    if (model.ItemsDiscountTotal > 0)
                                        discountBreakdownParts.Add($"{FormatToman(model.ItemsDiscountTotal)} {model.CurrencyUnit} تخفیف کالا");
                                    if (model.OrderDiscount > 0)
                                        discountBreakdownParts.Add($"{FormatToman(model.OrderDiscount)} {model.CurrencyUnit} کد تخفیف");
                                    if (model.ClubDiscount > 0)
                                        discountBreakdownParts.Add($"{FormatToman(model.ClubDiscount)} {model.CurrencyUnit} تخفیف باشگاه مشتریان");

                                    if (discountBreakdownParts.Count > 0)
                                    {
                                        payCol.Item().AlignRight().Text(t =>
                                        {
                                            t.Span("جزئیات تخفیف: ").FontFamily(fMed).FontSize(7.9f).FontColor(textMuted);
                                            t.Span(string.Join(" + ", discountBreakdownParts)).FontFamily(fMed).FontSize(7.9f).FontColor("#374151");
                                        });
                                    }

                                    payCol.Item().PaddingTop(4).AlignRight().Text(t =>
                                    {
                                        t.Span("مبلغ قابل پرداخت به حروف: ").FontFamily(fMed).FontSize(8.1f).FontColor(textMuted);
                                        t.Span(model.GrandTotalInWords).FontFamily(fBold).FontSize(8.2f).FontColor(textPrimary);
                                    });
                                });

                                // Left side: Rounded pill summary boxes (100% mathematically reconciled: Gross - CombinedDiscount - GiftCard + Tax + Shipping + Fee = GrandTotal)
                                summaryRow.RelativeItem(1.0f).Column(pills =>
                                {
                                    pills.Spacing(7);

                                    var combinedDiscount = model.ItemsDiscountTotal + model.OrderDiscount + model.ClubDiscount;

                                    RenderSummaryPill(pills, $"جمع کل کالاها ({model.CurrencyUnit}) :", FormatToman(model.GrossItemsTotal), fMed, fBold, false, borderColor, textMuted, textPrimary);

                                    if (combinedDiscount > 0)
                                    {
                                        RenderSummaryPill(pills, $"مجموع کل تخفیف ({model.CurrencyUnit}) :", FormatToman(combinedDiscount), fMed, fBold, false, borderColor, textMuted, textPrimary);
                                    }

                                    if (model.GiftCardDiscount > 0)
                                    {
                                        RenderSummaryPill(pills, $"کارت هدیه ({model.CurrencyUnit}) :", FormatToman(model.GiftCardDiscount), fMed, fBold, false, borderColor, textMuted, textPrimary);
                                    }

                                    if (model.TaxTotal > 0)
                                    {
                                        RenderSummaryPill(pills, $"مالیات و عوارض ({model.CurrencyUnit}) :", FormatToman(model.TaxTotal), fMed, fBold, false, borderColor, textMuted, textPrimary);
                                    }

                                    RenderSummaryPill(pills, $"هزینه ارسال ({model.CurrencyUnit}) :", FormatToman(model.ShippingCost), fMed, fBold, false, borderColor, textMuted, textPrimary);
                                    RenderSummaryPill(pills, $"سربار قیمت ({model.CurrencyUnit}) :", FormatToman(model.PaymentAdditionalFee), fMed, fBold, false, borderColor, textMuted, textPrimary);
                                    RenderSummaryPill(pills, $"مبلغ به عدد ({model.CurrencyUnit}) :", FormatToman(model.GrandTotal), fBold, fBold, true, borderColor, textPrimary, "#111827");
                                });
                            });
                        });

                    // ── SIGNATURES FOOTER ──────────────────────────────────────────
                    col.Item().PaddingTop(14).Row(sig =>
                    {
                        sig.RelativeItem(1).AlignCenter().Column(buyerSig =>
                        {
                            buyerSig.Item().AlignCenter()
                                .Text("مهر و امضا خریدار")
                                .FontFamily(fMed).FontSize(9.5f).FontColor("#3C424D");
                        });

                        sig.RelativeItem(1).AlignCenter().Column(sellerSig =>
                        {
                            sellerSig.Spacing(6);
                            sellerSig.Item().AlignCenter()
                                .Text("مهر و امضا فروشنده")
                                .FontFamily(fMed).FontSize(9.5f).FontColor("#3C424D");

                            sellerSig.Item().AlignCenter()
                                .Text(seller.SignatureTitle)
                                .FontFamily(fBold).FontSize(9f).FontColor("#4B5563");

                            if (model.StampImageBytes != null && model.StampImageBytes.Length > 0)
                            {
                                sellerSig.Item().AlignCenter().MaxWidth(95).MaxHeight(68)
                                    .Image(model.StampImageBytes).FitArea();
                            }
                        });
                    });

                    if (!string.IsNullOrWhiteSpace(seller.FooterNote))
                    {
                        col.Item().PaddingTop(6).AlignCenter()
                            .Text(seller.FooterNote)
                            .FontFamily(fReg).FontSize(7.6f).FontColor("#6B7280");
                    }
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void RenderSummaryPill(
        ColumnDescriptor pills,
        string label,
        string value,
        string labelFont,
        string valueFont,
        bool isGrandTotal,
        string borderColor,
        string labelColor,
        string valueColor)
    {
        pills.Item().Row(row =>
        {
            row.RelativeItem(1).AlignLeft().AlignMiddle().PaddingLeft(8)
                .Text(label)
                .FontFamily(labelFont)
                .FontSize(isGrandTotal ? 9f : 8.4f)
                .FontColor(labelColor);

            row.ConstantItem(112)
                .Border(isGrandTotal ? 1.1f : 0.85f)
                .BorderColor(isGrandTotal ? "#9CA3AF" : borderColor)
                .Background(isGrandTotal ? "#F9FAFB" : Colors.White)
                .PaddingVertical(isGrandTotal ? 5.5f : 4.5f)
                .PaddingHorizontal(6)
                .AlignCenter()
                .AlignMiddle()
                .Text(value)
                .FontFamily(valueFont)
                .FontSize(isGrandTotal ? 9.5f : 8.5f)
                .FontColor(valueColor);
        });
    }

    private static string OrDash(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "—" : value.Trim();

    private static string LtrCode(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "—" : $"\u2066{value.Trim()}\u2069";
}
