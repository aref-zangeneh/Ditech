using System.Globalization;
using Application.ExportImport;
using Application.ExportImport.Help;
using Domain.Defaults;
using Domain.Entities.Catalog;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Directory;
using Domain.Entities.Guaranties;
using Domain.Entities.Seo;
using Domain.Entities.Shipping;
using Domain.Entities.Tax;
using Domain.Entities.Vendors;
using Domain.Interfaces.Persistence;
using Microsoft.Extensions.DependencyInjection;
using OfficeOpenXml;

namespace Presentation.Areas.Admin.Services;

public partial class AdminUniversalExcelService
{
    private static readonly (string Key, string PersianHeader, string[] Aliases)[] ProductColumns =
    {
        ("ProductId", "شناسه محصول", new[] { "ProductId", "Id", "شناسه", "شناسه محصول", "کد سیستمی" }),
        ("Name", "نام محصول", new[] { "Name", "Title", "نام", "نام محصول", "عنوان", "عنوان محصول" }),
        ("SKU", "شناسه کالا (SKU)", new[] { "SKU", "Sku", "کد کالا", "شناسه کالا", "شناسه کالا (SKU)" }),
        ("ProductType", "نوع محصول", new[] { "ProductType", "ProductTypeId", "نوع محصول" }),
        ("ProductTemplate", "قالب محصول", new[] { "ProductTemplate", "ProductTemplateId", "قالب محصول" }),
        ("ParentGroupedProductId", "شناسه محصول گروهی والد", new[] { "ParentGroupedProductId", "شناسه محصول گروهی والد", "شناسه باندل والد" }),
        ("RequiredProductIds", "شناسه محصولات باندل / الزامی", new[] { "RequiredProductIds", "BundleProductIds", "شناسه محصولات باندل", "شناسه محصولات باندل / الزامی", "محصولات الزامی" }),
        ("VisibleIndividually", "نمایش مستقل", new[] { "VisibleIndividually", "نمایش مستقل", "نمایش مستقل در فروشگاه" }),
        ("Published", "منتشر شده", new[] { "Published", "منتشر شده", "انتشار", "فعال" }),
        ("ShowOnHomepage", "نمایش در صفحه اصلی", new[] { "ShowOnHomepage", "نمایش در صفحه اصلی" }),
        ("DisplayOrder", "ترتیب نمایش", new[] { "DisplayOrder", "ترتیب نمایش", "اولویت" }),
        ("ShortDescription", "توضیحات کوتاه", new[] { "ShortDescription", "توضیحات کوتاه", "خلاصه" }),
        ("FullDescription", "توضیحات کامل", new[] { "FullDescription", "Description", "توضیحات کامل", "توضیحات" }),
        ("AdminComment", "یادداشت ادمین", new[] { "AdminComment", "یادداشت ادمین", "توضیح مدیر" }),
        ("Categories", "دسته‌بندی‌ها", new[] { "Categories", "Category", "دسته‌بندی‌ها", "دسته بندی ها", "دسته‌بندی", "دسته بندی" }),
        ("Manufacturers", "برندها", new[] { "Manufacturers", "Brand", "Brands", "برندها", "برند", "تولیدکننده", "تولیدکنندگان" }),
        ("Guaranty", "گارانتی", new[] { "Guaranty", "GuarantyId", "Warranty", "گارانتی", "شناسه گارانتی" }),
        ("Color", "رنگ شاخص", new[] { "Color", "رنگ", "رنگ شاخص", "کد رنگ" }),
        ("ProductTags", "برچسب‌ها", new[] { "ProductTags", "Tags", "برچسب‌ها", "برچسب ها", "برچسب‌های محصول" }),
        ("CustomerClubPoint", "امتیاز باشگاه مشتریان", new[] { "CustomerClubPoint", "ClubPoint", "امتیاز باشگاه مشتریان", "امتیاز" }),
        ("Specifications", "مشخصات فنی", new[] { "Specifications", "SpecificationAttributes", "مشخصات فنی" }),
        ("Price", "قیمت (تومان)", new[] { "Price", "قیمت", "قیمت (تومان)", "قیمت (ریال)", "قیمت فروش" }),
        ("OldPrice", "قیمت خط‌خورده (تومان)", new[] { "OldPrice", "قیمت خط‌خورده", "قیمت خط خورده", "قیمت خط‌خورده (تومان)", "قیمت خط‌خورده (ریال)", "قیمت قبلی" }),
        ("ProductCost", "قیمت تمام‌شده (تومان)", new[] { "ProductCost", "Cost", "قیمت تمام‌شده", "قیمت تمام شده", "قیمت تمام‌شده (تومان)", "قیمت تمام‌شده (ریال)" }),
        ("ManageInventoryMethod", "روش مدیریت موجودی", new[] { "ManageInventoryMethod", "ManageInventoryMethodId", "روش مدیریت موجودی", "مدیریت موجودی" }),
        ("StockQuantity", "موجودی انبار", new[] { "StockQuantity", "Stock", "موجودی", "موجودی انبار", "تعداد موجودی" }),
        ("MinStockQuantity", "حداقل موجودی", new[] { "MinStockQuantity", "حداقل موجودی" }),
        ("LowStockActivity", "عملیات کمبود موجودی", new[] { "LowStockActivity", "LowStockActivityId", "عملیات کمبود موجودی", "عملیات در زمان کمبود موجودی" }),
        ("NotifyAdminForQuantityBelow", "اعلان کمبود زیر تعداد", new[] { "NotifyAdminForQuantityBelow", "اعلان کمبود زیر تعداد" }),
        ("BackorderMode", "حالت پیش‌سفارش ناموجود", new[] { "BackorderMode", "BackorderModeId", "حالت پیش‌سفارش ناموجود" }),
        ("DisplayStockAvailability", "نمایش وضعیت موجودی", new[] { "DisplayStockAvailability", "نمایش وضعیت موجودی" }),
        ("DisplayStockQuantity", "نمایش تعداد موجودی", new[] { "DisplayStockQuantity", "نمایش تعداد موجودی" }),
        ("AllowBackInStockSubscriptions", "اعلان موجودشدن", new[] { "AllowBackInStockSubscriptions", "اعلان موجودشدن" }),
        ("OrderMinimumQuantity", "حداقل تعداد سفارش", new[] { "OrderMinimumQuantity", "حداقل تعداد سفارش" }),
        ("OrderMaximumQuantity", "حداکثر تعداد سفارش", new[] { "OrderMaximumQuantity", "حداکثر تعداد سفارش" }),
        ("AllowedQuantities", "تعدادهای مجاز", new[] { "AllowedQuantities", "تعدادهای مجاز" }),
        ("UseMultipleWarehouses", "چندانبار", new[] { "UseMultipleWarehouses", "چندانبار" }),
        ("WarehouseId", "شناسه انبار", new[] { "WarehouseId", "شناسه انبار" }),
        ("AllowAddingOnlyExistingAttributeCombinations", "فقط ترکیبات موجود", new[] { "AllowAddingOnlyExistingAttributeCombinations", "فقط ترکیبات موجود" }),
        ("IsShipEnabled", "ارسال فعال", new[] { "IsShipEnabled", "ارسال فعال" }),
        ("IsFreeShipping", "ارسال رایگان", new[] { "IsFreeShipping", "ارسال رایگان" }),
        ("ShipSeparately", "ارسال جداگانه", new[] { "ShipSeparately", "ارسال جداگانه" }),
        ("AdditionalShippingCharge", "هزینه ارسال اضافی", new[] { "AdditionalShippingCharge", "هزینه ارسال اضافی" }),
        ("DeliveryDate", "زمان تحویل", new[] { "DeliveryDate", "DeliveryDateId", "زمان تحویل" }),
        ("ProductAvailabilityRange", "بازه دسترسی", new[] { "ProductAvailabilityRange", "ProductAvailabilityRangeId", "بازه دسترسی" }),
        ("Weight", "وزن (کیلوگرم)", new[] { "Weight", "وزن", "وزن (کیلوگرم)" }),
        ("Length", "طول (سانتی‌متر)", new[] { "Length", "طول", "طول (سانتی‌متر)" }),
        ("Width", "عرض (سانتی‌متر)", new[] { "Width", "عرض", "عرض (سانتی‌متر)" }),
        ("Height", "ارتفاع (سانتی‌متر)", new[] { "Height", "ارتفاع", "ارتفاع (سانتی‌متر)" }),
        ("IsTaxExempt", "معاف از مالیات", new[] { "IsTaxExempt", "معاف از مالیات" }),
        ("TaxCategory", "دسته مالیاتی", new[] { "TaxCategory", "TaxCategoryId", "دسته مالیاتی" }),
        ("Gtin", "کد GTIN", new[] { "Gtin", "GTIN", "کد GTIN" }),
        ("ManufacturerPartNumber", "شماره قطعه سازنده", new[] { "ManufacturerPartNumber", "MPN", "شماره قطعه سازنده" }),
        ("DisableBuyButton", "غیرفعال‌سازی دکمه خرید", new[] { "DisableBuyButton", "غیرفعال‌سازی دکمه خرید", "غیرفعالسازی دکمه خرید" }),
        ("DisableWishlistButton", "غیرفعال‌سازی دکمه علاقه‌مندی", new[] { "DisableWishlistButton", "غیرفعال‌سازی دکمه علاقه‌مندی" }),
        ("CallForPrice", "تماس برای قیمت", new[] { "CallForPrice", "تماس برای قیمت" }),
        ("AvailableForPreOrder", "پیش‌فروش", new[] { "AvailableForPreOrder", "پیش‌فروش", "پیش فروش" }),
        ("PreOrderAvailabilityStartDateTimeUtc", "تاریخ شروع پیش‌فروش", new[] { "PreOrderAvailabilityStartDateTimeUtc", "تاریخ شروع پیش‌فروش" }),
        ("NotReturnable", "غیرقابل مرجوع", new[] { "NotReturnable", "غیرقابل مرجوع" }),
        ("CustomerEntersPrice", "قیمت پیشنهادی مشتری", new[] { "CustomerEntersPrice", "قیمت پیشنهادی مشتری" }),
        ("MinimumCustomerEnteredPrice", "حداقل قیمت مشتری", new[] { "MinimumCustomerEnteredPrice", "حداقل قیمت مشتری" }),
        ("MaximumCustomerEnteredPrice", "حداکثر قیمت مشتری", new[] { "MaximumCustomerEnteredPrice", "حداکثر قیمت مشتری" }),
        ("MarkAsNew", "محصول جدید", new[] { "MarkAsNew", "محصول جدید" }),
        ("MarkAsNewStartDateTimeUtc", "شروع جدید بودن", new[] { "MarkAsNewStartDateTimeUtc", "شروع جدید بودن" }),
        ("MarkAsNewEndDateTimeUtc", "پایان جدید بودن", new[] { "MarkAsNewEndDateTimeUtc", "پایان جدید بودن" }),
        ("AvailableStartDateTimeUtc", "شروع دسترسی", new[] { "AvailableStartDateTimeUtc", "شروع دسترسی" }),
        ("AvailableEndDateTimeUtc", "پایان دسترسی", new[] { "AvailableEndDateTimeUtc", "پایان دسترسی" }),
        ("AllowCustomerReviews", "اجازه ثبت دیدگاه", new[] { "AllowCustomerReviews", "اجازه ثبت دیدگاه" }),
        ("RequireOtherProducts", "نیازمند محصولات دیگر", new[] { "RequireOtherProducts", "نیازمند محصولات دیگر" }),
        ("AutomaticallyAddRequiredProducts", "افزودن خودکار محصولات الزامی", new[] { "AutomaticallyAddRequiredProducts", "افزودن خودکار محصولات الزامی" }),
        ("SeName", "نامک سئو (Slug)", new[] { "SeName", "Slug", "نامک سئو", "نامک سئو (Slug)" }),
        ("MetaTitle", "عنوان متا", new[] { "MetaTitle", "عنوان متا" }),
        ("MetaKeywords", "کلمات کلیدی متا", new[] { "MetaKeywords", "کلمات کلیدی متا" }),
        ("MetaDescription", "توضیحات متا", new[] { "MetaDescription", "توضیحات متا" }),
        ("MetaCanonical", "آدرس کانونیکال", new[] { "MetaCanonical", "آدرس کانونیکال" }),
        ("Vendor", "فروشنده", new[] { "Vendor", "VendorId", "فروشنده" }),
        ("LimitedToStores", "محدود به فروشگاه‌ها", new[] { "LimitedToStores", "IsLimitedToStores", "محدود به فروشگاه‌ها" }),
        ("IsGiftCard", "کارت هدیه", new[] { "IsGiftCard", "کارت هدیه" }),
        ("GiftCardType", "نوع کارت هدیه", new[] { "GiftCardType", "GiftCardTypeId", "نوع کارت هدیه" }),
        ("OverriddenGiftCardAmount", "مبلغ کارت هدیه", new[] { "OverriddenGiftCardAmount", "مبلغ کارت هدیه" }),
        ("IsDownload", "محصول دانلودی", new[] { "IsDownload", "محصول دانلودی" }),
        ("UnlimitedDownloads", "دانلود نامحدود", new[] { "UnlimitedDownloads", "دانلود نامحدود" }),
        ("MaxNumberOfDownloads", "حداکثر دانلود", new[] { "MaxNumberOfDownloads", "حداکثر دانلود" }),
        ("IsRecurring", "محصول دوره‌ای", new[] { "IsRecurring", "محصول دوره‌ای" }),
        ("RecurringCycleLength", "طول دوره", new[] { "RecurringCycleLength", "طول دوره" }),
        ("RecurringCyclePeriod", "واحد دوره", new[] { "RecurringCyclePeriod", "RecurringCyclePeriodId", "واحد دوره" }),
        ("RecurringTotalCycles", "تعداد دوره‌ها", new[] { "RecurringTotalCycles", "تعداد دوره‌ها" }),
        ("IsRental", "محصول اجاره‌ای", new[] { "IsRental", "محصول اجاره‌ای" }),
        ("RentalPriceLength", "مدت اجاره", new[] { "RentalPriceLength", "مدت اجاره" }),
        ("RentalPricePeriod", "واحد اجاره", new[] { "RentalPricePeriod", "RentalPricePeriodId", "واحد اجاره" }),
        ("BasepriceEnabled", "قیمت پایه فعال", new[] { "BasepriceEnabled", "قیمت پایه فعال" }),
        ("BasepriceAmount", "مقدار قیمت پایه", new[] { "BasepriceAmount", "مقدار قیمت پایه" }),
        ("BasepriceUnit", "واحد قیمت پایه", new[] { "BasepriceUnit", "BasepriceUnitId", "واحد قیمت پایه" }),
        ("BasepriceBaseAmount", "مقدار مرجع قیمت پایه", new[] { "BasepriceBaseAmount", "مقدار مرجع قیمت پایه" }),
        ("BasepriceBaseUnit", "واحد مرجع قیمت پایه", new[] { "BasepriceBaseUnit", "BasepriceBaseUnitId", "واحد مرجع قیمت پایه" })
    };

    private static string ProductTypeToFa(int id) => id == (int)ProductType.GroupedProduct ? "محصول گروهی (باندل)" : "محصول ساده";
    private static string ManageInventoryToFa(int id) => id switch
    {
        (int)ManageInventoryMethod.ManageStock => "ردیابی موجودی انبار",
        (int)ManageInventoryMethod.ManageStockByAttributes => "ردیابی موجودی بر اساس ویژگی‌ها",
        _ => "ردیابی نکردن موجودی"
    };
    private static string LowStockActivityToFa(int id) => id switch
    {
        (int)LowStockActivity.DisableBuyButton => "غیرفعال‌سازی دکمه خرید",
        (int)LowStockActivity.Unpublish => "لغو انتشار",
        _ => "هیچ‌کدام"
    };
    private static string BackorderModeToFa(int id) => id switch
    {
        (int)BackorderMode.AllowQtyBelow0 => "اجازه موجودی کمتر از صفر",
        (int)BackorderMode.AllowQtyBelow0AndNotifyCustomer => "اجازه موجودی کمتر از صفر و اطلاع به مشتری",
        _ => "عدم اجازه پیش‌سفارش"
    };

    public async Task<byte[]> ExportProductsFullAsync(IEnumerable<Product> products)
    {
        var list = products.Where(p => p != null && !p.Deleted).ToList();
        var productIds = list.Select(p => p.Id).ToList();

        var catRepo = _sp.GetRequiredService<IRepository<Category>>();
        var prodCatRepo = _sp.GetRequiredService<IRepository<ProductCategory>>();
        var manRepo = _sp.GetRequiredService<IRepository<Manufacturer>>();
        var prodManRepo = _sp.GetRequiredService<IRepository<ProductManufacturer>>();
        var guarantyRepo = _sp.GetRequiredService<IRepository<Guaranty>>();
        var tagRepo = _sp.GetRequiredService<IRepository<ProductTag>>();
        var prodTagRepo = _sp.GetRequiredService<IRepository<ProductProductTagMapping>>();
        var specAttrRepo = _sp.GetRequiredService<IRepository<SpecificationAttribute>>();
        var specOptRepo = _sp.GetRequiredService<IRepository<SpecificationAttributeOption>>();
        var prodSpecRepo = _sp.GetRequiredService<IRepository<ProductSpecificationAttribute>>();
        var tplRepo = _sp.GetRequiredService<IRepository<ProductTemplate>>();
        var vendorRepo = _sp.GetRequiredService<IRepository<Vendor>>();
        var taxRepo = _sp.GetRequiredService<IRepository<TaxCategory>>();
        var delivRepo = _sp.GetRequiredService<IRepository<DeliveryDate>>();
        var availRepo = _sp.GetRequiredService<IRepository<ProductAvailabilityRange>>();
        var weightRepo = _sp.GetRequiredService<IRepository<MeasureWeight>>();
        var urlRepo = _sp.GetRequiredService<IRepository<UrlRecord>>();

        var catsById = (await catRepo.GetAllAsync(q => q, includeDeleted: false)).ToDictionary(x => x.Id, x => x.Name);
        var mansById = (await manRepo.GetAllAsync(q => q, includeDeleted: false)).ToDictionary(x => x.Id, x => x.Name);
        var guarantiesById = (await guarantyRepo.GetAllAsync(q => q.Where(g => !g.IsDeleted))).ToDictionary(x => x.Id, x => x.Name);
        var tagsById = (await tagRepo.GetAllAsync(q => q)).ToDictionary(x => x.Id, x => x.Name);
        var tplsById = (await tplRepo.GetAllAsync(q => q)).ToDictionary(x => x.Id, x => x.Name);
        var vendorsById = (await vendorRepo.GetAllAsync(q => q, includeDeleted: false)).ToDictionary(x => x.Id, x => x.Name);
        var taxesById = (await taxRepo.GetAllAsync(q => q)).ToDictionary(x => x.Id, x => x.Name);
        var delivsById = (await delivRepo.GetAllAsync(q => q)).ToDictionary(x => x.Id, x => x.Name);
        var availsById = (await availRepo.GetAllAsync(q => q)).ToDictionary(x => x.Id, x => x.Name);
        var weightsById = (await weightRepo.GetAllAsync(q => q)).ToDictionary(x => x.Id, x => x.Name);
        var specAttrsById = (await specAttrRepo.GetAllAsync(q => q)).ToDictionary(x => x.Id, x => x.Name);
        var specOptsById = (await specOptRepo.GetAllAsync(q => q)).ToDictionary(x => x.Id);

        var prodCats = productIds.Count > 0
            ? (await prodCatRepo.GetAllAsync(q => q.Where(x => productIds.Contains(x.ProductId))))
                .GroupBy(x => x.ProductId)
                .ToDictionary(g => g.Key, g => string.Join("; ", g.OrderBy(x => x.DisplayOrder).Select(x => catsById.TryGetValue(x.CategoryId, out var n) ? n : x.CategoryId.ToString())))
            : new Dictionary<int, string>();

        var prodMans = productIds.Count > 0
            ? (await prodManRepo.GetAllAsync(q => q.Where(x => productIds.Contains(x.ProductId))))
                .GroupBy(x => x.ProductId)
                .ToDictionary(g => g.Key, g => string.Join("; ", g.OrderBy(x => x.DisplayOrder).Select(x => mansById.TryGetValue(x.ManufacturerId, out var n) ? n : x.ManufacturerId.ToString())))
            : new Dictionary<int, string>();

        var prodTags = productIds.Count > 0
            ? (await prodTagRepo.GetAllAsync(q => q.Where(x => productIds.Contains(x.ProductId))))
                .GroupBy(x => x.ProductId)
                .ToDictionary(g => g.Key, g => string.Join("; ", g.Select(x => tagsById.TryGetValue(x.ProductTagId, out var n) ? n : null).Where(n => !string.IsNullOrWhiteSpace(n))))
            : new Dictionary<int, string>();

        var prodSpecs = productIds.Count > 0
            ? (await prodSpecRepo.GetAllAsync(q => q.Where(x => productIds.Contains(x.ProductId))))
                .GroupBy(x => x.ProductId)
                .ToDictionary(g => g.Key, g =>
                {
                    var items = new List<string>();
                    foreach (var s in g.OrderBy(x => x.DisplayOrder))
                    {
                        var val = s.CustomValue ?? string.Empty;
                        var attrName = string.Empty;
                        if (specOptsById.TryGetValue(s.SpecificationAttributeOptionId, out var opt))
                        {
                            if (string.IsNullOrWhiteSpace(val)) val = opt.Name;
                            specAttrsById.TryGetValue(opt.SpecificationAttributeId, out attrName);
                        }
                        if (!string.IsNullOrWhiteSpace(attrName) && !string.IsNullOrWhiteSpace(val))
                            items.Add($"{attrName}: {val}");
                    }
                    return string.Join("; ", items);
                })
            : new Dictionary<int, string>();

        var slugsByProduct = productIds.Count > 0
            ? (await urlRepo.GetAllAsync(q => q.Where(u => u.EntityName == "Product" && u.IsActive && u.LanguageId == 0 && productIds.Contains(u.EntityId))))
                .GroupBy(u => u.EntityId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(u => u.Id).First().Slug)
            : new Dictionary<int, string>();

        await using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("محصولات");

            for (var c = 0; c < ProductColumns.Length; c++)
                ws.Cells[1, c + 1].Value = ProductColumns[c].PersianHeader;

            var row = 2;
            foreach (var p in list)
            {
                var col = 1;
                ws.Cells[row, col++].Value = p.Id;
                ws.Cells[row, col++].Value = p.Name;
                ws.Cells[row, col++].Value = p.Sku;
                ws.Cells[row, col++].Value = ProductTypeToFa(p.ProductTypeId);
                ws.Cells[row, col++].Value = tplsById.TryGetValue(p.ProductTemplateId, out var tn) ? tn : string.Empty;
                ws.Cells[row, col++].Value = p.ParentGroupedProductId;
                ws.Cells[row, col++].Value = p.RequiredProductIds;
                ws.Cells[row, col++].Value = p.VisibleIndividually;
                ws.Cells[row, col++].Value = p.Published;
                ws.Cells[row, col++].Value = p.ShowOnHomepage;
                ws.Cells[row, col++].Value = p.DisplayOrder;
                ws.Cells[row, col++].Value = p.ShortDescription;
                ws.Cells[row, col++].Value = p.FullDescription;
                ws.Cells[row, col++].Value = p.AdminComment;
                ws.Cells[row, col++].Value = prodCats.TryGetValue(p.Id, out var pcStr) ? pcStr : string.Empty;
                ws.Cells[row, col++].Value = prodMans.TryGetValue(p.Id, out var pmStr) ? pmStr : string.Empty;
                ws.Cells[row, col++].Value = p.GuarantyId.HasValue && guarantiesById.TryGetValue(p.GuarantyId.Value, out var gn) ? gn : string.Empty;
                ws.Cells[row, col++].Value = p.Color;
                ws.Cells[row, col++].Value = prodTags.TryGetValue(p.Id, out var ptStr) ? ptStr : string.Empty;
                ws.Cells[row, col++].Value = p.CustomerClubPoint;
                ws.Cells[row, col++].Value = prodSpecs.TryGetValue(p.Id, out var psStr) ? psStr : string.Empty;
                ws.Cells[row, col++].Value = p.Price;
                ws.Cells[row, col++].Value = p.OldPrice;
                ws.Cells[row, col++].Value = p.ProductCost;
                ws.Cells[row, col++].Value = ManageInventoryToFa(p.ManageInventoryMethodId);
                ws.Cells[row, col++].Value = p.StockQuantity;
                ws.Cells[row, col++].Value = p.MinStockQuantity;
                ws.Cells[row, col++].Value = LowStockActivityToFa(p.LowStockActivityId);
                ws.Cells[row, col++].Value = p.NotifyAdminForQuantityBelow;
                ws.Cells[row, col++].Value = BackorderModeToFa(p.BackorderModeId);
                ws.Cells[row, col++].Value = p.DisplayStockAvailability;
                ws.Cells[row, col++].Value = p.DisplayStockQuantity;
                ws.Cells[row, col++].Value = p.AllowBackInStockSubscriptions;
                ws.Cells[row, col++].Value = p.OrderMinimumQuantity;
                ws.Cells[row, col++].Value = p.OrderMaximumQuantity;
                ws.Cells[row, col++].Value = p.AllowedQuantities;
                ws.Cells[row, col++].Value = p.UseMultipleWarehouses;
                ws.Cells[row, col++].Value = p.WarehouseId;
                ws.Cells[row, col++].Value = p.AllowAddingOnlyExistingAttributeCombinations;
                ws.Cells[row, col++].Value = p.IsShipEnabled;
                ws.Cells[row, col++].Value = p.IsFreeShipping;
                ws.Cells[row, col++].Value = p.ShipSeparately;
                ws.Cells[row, col++].Value = p.AdditionalShippingCharge;
                ws.Cells[row, col++].Value = delivsById.TryGetValue(p.DeliveryDateId, out var dn) ? dn : string.Empty;
                ws.Cells[row, col++].Value = availsById.TryGetValue(p.ProductAvailabilityRangeId, out var an) ? an : string.Empty;
                ws.Cells[row, col++].Value = p.Weight;
                ws.Cells[row, col++].Value = p.Length;
                ws.Cells[row, col++].Value = p.Width;
                ws.Cells[row, col++].Value = p.Height;
                ws.Cells[row, col++].Value = p.IsTaxExempt;
                ws.Cells[row, col++].Value = taxesById.TryGetValue(p.TaxCategoryId, out var txn) ? txn : string.Empty;
                ws.Cells[row, col++].Value = p.Gtin;
                ws.Cells[row, col++].Value = p.ManufacturerPartNumber;
                ws.Cells[row, col++].Value = p.DisableBuyButton;
                ws.Cells[row, col++].Value = p.DisableWishlistButton;
                ws.Cells[row, col++].Value = p.CallForPrice;
                ws.Cells[row, col++].Value = p.AvailableForPreOrder;
                ws.Cells[row, col++].Value = p.PreOrderAvailabilityStartDateTimeUtc.HasValue ? ExcelStyleHelper.FormatJalaliDateTime(p.PreOrderAvailabilityStartDateTimeUtc.Value) : string.Empty;
                ws.Cells[row, col++].Value = p.NotReturnable;
                ws.Cells[row, col++].Value = p.CustomerEntersPrice;
                ws.Cells[row, col++].Value = p.MinimumCustomerEnteredPrice;
                ws.Cells[row, col++].Value = p.MaximumCustomerEnteredPrice;
                ws.Cells[row, col++].Value = p.MarkAsNew;
                ws.Cells[row, col++].Value = p.MarkAsNewStartDateTimeUtc.HasValue ? ExcelStyleHelper.FormatJalaliDateTime(p.MarkAsNewStartDateTimeUtc.Value) : string.Empty;
                ws.Cells[row, col++].Value = p.MarkAsNewEndDateTimeUtc.HasValue ? ExcelStyleHelper.FormatJalaliDateTime(p.MarkAsNewEndDateTimeUtc.Value) : string.Empty;
                ws.Cells[row, col++].Value = p.AvailableStartDateTimeUtc.HasValue ? ExcelStyleHelper.FormatJalaliDateTime(p.AvailableStartDateTimeUtc.Value) : string.Empty;
                ws.Cells[row, col++].Value = p.AvailableEndDateTimeUtc.HasValue ? ExcelStyleHelper.FormatJalaliDateTime(p.AvailableEndDateTimeUtc.Value) : string.Empty;
                ws.Cells[row, col++].Value = p.AllowCustomerReviews;
                ws.Cells[row, col++].Value = p.RequireOtherProducts;
                ws.Cells[row, col++].Value = p.AutomaticallyAddRequiredProducts;
                ws.Cells[row, col++].Value = slugsByProduct.TryGetValue(p.Id, out var sl) ? sl : string.Empty;
                ws.Cells[row, col++].Value = p.MetaTitle;
                ws.Cells[row, col++].Value = p.MetaKeywords;
                ws.Cells[row, col++].Value = p.MetaDescription;
                ws.Cells[row, col++].Value = p.MetaCanonical;
                ws.Cells[row, col++].Value = vendorsById.TryGetValue(p.VendorId, out var vn) ? vn : string.Empty;
                ws.Cells[row, col++].Value = p.LimitedToStores;
                ws.Cells[row, col++].Value = p.IsGiftCard;
                ws.Cells[row, col++].Value = p.GiftCardTypeId;
                ws.Cells[row, col++].Value = p.OverriddenGiftCardAmount;
                ws.Cells[row, col++].Value = p.IsDownload;
                ws.Cells[row, col++].Value = p.UnlimitedDownloads;
                ws.Cells[row, col++].Value = p.MaxNumberOfDownloads;
                ws.Cells[row, col++].Value = p.IsRecurring;
                ws.Cells[row, col++].Value = p.RecurringCycleLength;
                ws.Cells[row, col++].Value = p.RecurringCyclePeriodId;
                ws.Cells[row, col++].Value = p.RecurringTotalCycles;
                ws.Cells[row, col++].Value = p.IsRental;
                ws.Cells[row, col++].Value = p.RentalPriceLength;
                ws.Cells[row, col++].Value = p.RentalPricePeriodId;
                ws.Cells[row, col++].Value = p.BasepriceEnabled;
                ws.Cells[row, col++].Value = p.BasepriceAmount;
                ws.Cells[row, col++].Value = weightsById.TryGetValue(p.BasepriceUnitId, out var bu) ? bu : string.Empty;
                ws.Cells[row, col++].Value = p.BasepriceBaseAmount;
                ws.Cells[row, col++].Value = weightsById.TryGetValue(p.BasepriceBaseUnitId, out var bbu) ? bbu : string.Empty;
                row++;
            }

            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }

        return stream.ToArray();
    }

    public async Task<ExcelImportReport> ImportProductsFullAsync(Stream excelStream)
    {
        var report = new ExcelImportReport
        {
            EntityKey = "product",
            EntityTitle = "محصولات"
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws == null || ws.Dimension == null || ws.Dimension.End.Row < 2)
        {
            report.Success = false;
            report.Message = "فایل اکسل خالی است یا هیچ ردیف داده‌ای در شیت اول یافت نشد.";
            return report;
        }

        // Build alias -> canonical key lookup
        var aliasToKey = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var keyToPersian = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, fa, aliases) in ProductColumns)
        {
            keyToPersian[key] = fa;
            aliasToKey[ExcelStyleHelper.NormalizeHeaderKey(key)] = key;
            aliasToKey[ExcelStyleHelper.NormalizeHeaderKey(fa)] = key;
            aliasToKey[ExcelStyleHelper.NormalizeHeaderKey(ExcelStyleHelper.StripParenthetical(fa))] = key;
            foreach (var a in aliases)
            {
                aliasToKey[ExcelStyleHelper.NormalizeHeaderKey(a)] = key;
                aliasToKey[ExcelStyleHelper.NormalizeHeaderKey(ExcelStyleHelper.StripParenthetical(a))] = key;
            }
        }

        // Map present columns in row 1 (missing columns are automatically skipped!)
        var colMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var endCol = ws.Dimension.End.Column;
        for (var c = 1; c <= endCol; c++)
        {
            var rawHeader = Convert.ToString(ws.Cells[1, c].Value)?.Trim();
            if (string.IsNullOrWhiteSpace(rawHeader))
                continue;

            var norm1 = ExcelStyleHelper.NormalizeHeaderKey(rawHeader);
            var norm2 = ExcelStyleHelper.NormalizeHeaderKey(ExcelStyleHelper.StripParenthetical(rawHeader));

            if (aliasToKey.TryGetValue(norm1, out var canonical) || aliasToKey.TryGetValue(norm2, out canonical))
            {
                if (!colMap.ContainsKey(canonical))
                {
                    colMap[canonical] = c;
                    report.MatchedColumns.Add(keyToPersian[canonical]);
                }
            }
            else
            {
                report.IgnoredColumns.Add(rawHeader);
            }
        }

        if (colMap.Count == 0)
        {
            report.Success = false;
            report.Message = "هیچ ستون معتبری در ردیف اول فایل اکسل محصولات شناسایی نشد.";
            return report;
        }

        var prodRepo = _sp.GetRequiredService<IRepository<Product>>();
        var catRepo = _sp.GetRequiredService<IRepository<Category>>();
        var prodCatRepo = _sp.GetRequiredService<IRepository<ProductCategory>>();
        var manRepo = _sp.GetRequiredService<IRepository<Manufacturer>>();
        var prodManRepo = _sp.GetRequiredService<IRepository<ProductManufacturer>>();
        var guarantyRepo = _sp.GetRequiredService<IRepository<Guaranty>>();
        var tplRepo = _sp.GetRequiredService<IRepository<ProductTemplate>>();
        var vendorRepo = _sp.GetRequiredService<IRepository<Vendor>>();
        var taxRepo = _sp.GetRequiredService<IRepository<TaxCategory>>();
        var delivRepo = _sp.GetRequiredService<IRepository<DeliveryDate>>();
        var availRepo = _sp.GetRequiredService<IRepository<ProductAvailabilityRange>>();
        var weightRepo = _sp.GetRequiredService<IRepository<MeasureWeight>>();
        var specAttrRepo = _sp.GetRequiredService<IRepository<SpecificationAttribute>>();
        var specOptRepo = _sp.GetRequiredService<IRepository<SpecificationAttributeOption>>();
        var prodSpecRepo = _sp.GetRequiredService<IRepository<ProductSpecificationAttribute>>();
        var tagService = _sp.GetRequiredService<Application.Catalog.Interfaces.IProductTagService>();
        var urlRecordService = _sp.GetRequiredService<Application.Seo.IUrlRecordService>();
        var currentVendor = await _workContext.GetCurrentVendorAsync();

        var allProducts = (await prodRepo.GetAllAsync(q => q, includeDeleted: false)).ToList();
        var productsById = allProducts.ToDictionary(p => p.Id);
        var productsBySku = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in allProducts)
        {
            if (!string.IsNullOrWhiteSpace(p.Sku) && !productsBySku.ContainsKey(p.Sku.Trim()))
                productsBySku[p.Sku.Trim()] = p;
        }

        var allCats = (await catRepo.GetAllAsync(q => q, includeDeleted: false)).ToList();
        var allMans = (await manRepo.GetAllAsync(q => q, includeDeleted: false)).ToList();
        var allGuaranties = (await guarantyRepo.GetAllAsync(q => q.Where(g => !g.IsDeleted))).ToList();
        var allTemplates = (await tplRepo.GetAllAsync(q => q)).ToList();
        var allVendors = (await vendorRepo.GetAllAsync(q => q, includeDeleted: false)).ToList();
        var allTaxes = (await taxRepo.GetAllAsync(q => q)).ToList();
        var allDelivs = (await delivRepo.GetAllAsync(q => q)).ToList();
        var allAvails = (await availRepo.GetAllAsync(q => q)).ToList();
        var allWeights = (await weightRepo.GetAllAsync(q => q)).ToList();
        var allSpecAttrs = (await specAttrRepo.GetAllAsync(q => q)).ToList();
        var allSpecOpts = (await specOptRepo.GetAllAsync(q => q)).ToList();

        var endRow = ws.Dimension.End.Row;

        for (var r = 2; r <= endRow; r++)
        {
            // Skip child outline rows from legacy attribute exports or completely blank rows
            if (ws.Row(r).OutlineLevel != 0)
                continue;

            var rowHasAnyValue = false;
            foreach (var c in colMap.Values)
            {
                if (!ExcelStyleHelper.IsCellBlank(ws.Cells[r, c].Value))
                {
                    rowHasAnyValue = true;
                    break;
                }
            }
            if (!rowHasAnyValue)
                continue;

            report.TotalRows++;

            object? GetCell(string key) => colMap.TryGetValue(key, out var colIdx) ? ws.Cells[r, colIdx].Value : null;
            string GetStr(string key) => ExcelStyleHelper.NormalizePersianText(Convert.ToString(GetCell(key), CultureInfo.InvariantCulture));

            var rowIdentifier = string.Empty;
            try
            {
                Product? product = null;
                var hasIdCol = colMap.ContainsKey("ProductId") && !ExcelStyleHelper.IsCellBlank(GetCell("ProductId"));
                var hasSkuCol = colMap.ContainsKey("SKU") && !ExcelStyleHelper.IsCellBlank(GetCell("SKU"));

                if (hasIdCol)
                {
                    if (!ExcelStyleHelper.TryParseInt(GetCell("ProductId"), out var pid) || pid < 0)
                    {
                        report.Errors.Add(new ExcelImportRowError
                        {
                            RowNumber = r,
                            Identifier = GetStr("ProductId"),
                            Reason = $"مقدار «شناسه محصول» نامعتبر است: «{GetStr("ProductId")}»"
                        });
                        continue;
                    }
                    rowIdentifier = $"شناسه {pid}";
                    if (pid > 0)
                    {
                        if (!productsById.TryGetValue(pid, out product))
                        {
                            report.Errors.Add(new ExcelImportRowError
                            {
                                RowNumber = r,
                                Identifier = rowIdentifier,
                                Reason = $"محصولی با شناسه {pid} در دیتابیس یافت نشد."
                            });
                            continue;
                        }
                    }
                }

                if (product == null && hasSkuCol)
                {
                    var skuVal = ExcelStyleHelper.ToEnglishDigits(GetStr("SKU")).Trim();
                    rowIdentifier = string.IsNullOrEmpty(rowIdentifier) ? $"SKU: {skuVal}" : rowIdentifier;
                    productsBySku.TryGetValue(skuVal, out product);
                }

                var isNew = product == null;
                if (isNew)
                {
                    var nameCandidate = colMap.ContainsKey("Name") ? GetStr("Name") : string.Empty;
                    if (string.IsNullOrWhiteSpace(nameCandidate))
                    {
                        report.Errors.Add(new ExcelImportRowError
                        {
                            RowNumber = r,
                            Identifier = string.IsNullOrEmpty(rowIdentifier) ? $"ردیف {r}" : rowIdentifier,
                            Reason = "برای ایجاد محصول جدید، ستون «نام محصول» الزامی است و نباید خالی باشد."
                        });
                        continue;
                    }
                    product = new Product
                    {
                        Name = nameCandidate,
                        ProductTypeId = (int)ProductType.SimpleProduct,
                        VisibleIndividually = true,
                        Published = true,
                        AllowCustomerReviews = true,
                        IsShipEnabled = true,
                        OrderMinimumQuantity = 1,
                        OrderMaximumQuantity = 10000,
                        StockQuantity = 0,
                        CreatedOnUtc = DateTime.UtcNow,
                        UpdatedOnUtc = DateTime.UtcNow
                    };
                    if (currentVendor != null)
                        product.VendorId = currentVendor.Id;
                }
                else if (currentVendor != null && product!.VendorId != currentVendor.Id)
                {
                    report.Errors.Add(new ExcelImportRowError
                    {
                        RowNumber = r,
                        Identifier = !string.IsNullOrEmpty(product.Name) ? product.Name : rowIdentifier,
                        Reason = "شما مجوز ویرایش محصولات سایر فروشندگان را ندارید."
                    });
                    continue;
                }

                if (string.IsNullOrEmpty(rowIdentifier))
                    rowIdentifier = !string.IsNullOrWhiteSpace(product!.Name) ? product.Name : $"ردیف {r}";
                else if (!string.IsNullOrWhiteSpace(product!.Name))
                    rowIdentifier = $"{rowIdentifier} ({product.Name})";

                var rowErrors = new List<string>();

                // Apply ONLY columns present in the Excel file (missing columns are skipped!)
                foreach (var (key, colIdx) in colMap)
                {
                    var raw = ws.Cells[r, colIdx].Value;
                    var strVal = ExcelStyleHelper.NormalizePersianText(Convert.ToString(raw, CultureInfo.InvariantCulture));
                    var isBlank = ExcelStyleHelper.IsCellBlank(raw);

                    switch (key)
                    {
                        case "ProductId":
                        case "Categories":
                        case "Manufacturers":
                        case "ProductTags":
                        case "Specifications":
                        case "SeName":
                            // Handled separately before/after save
                            break;

                        case "Name":
                            if (isBlank) rowErrors.Add("نام محصول نمی‌تواند خالی باشد.");
                            else product.Name = strVal;
                            break;
                        case "SKU":
                            product.Sku = isBlank ? string.Empty : ExcelStyleHelper.ToEnglishDigits(strVal);
                            break;
                        case "ProductType":
                            if (!isBlank)
                            {
                                var normPt = ExcelStyleHelper.NormalizeHeaderKey(strVal);
                                if (ExcelStyleHelper.TryParseInt(raw, out var ptInt) && (ptInt == (int)ProductType.SimpleProduct || ptInt == (int)ProductType.GroupedProduct))
                                    product.ProductTypeId = ptInt;
                                else if (normPt.Contains("باندل") || normPt.Contains("گروهی") || normPt.Contains("grouped") || normPt.Contains("bundle"))
                                    product.ProductTypeId = (int)ProductType.GroupedProduct;
                                else if (normPt.Contains("ساده") || normPt.Contains("simple"))
                                    product.ProductTypeId = (int)ProductType.SimpleProduct;
                                else
                                    rowErrors.Add($"نوع محصول نامعتبر است: «{strVal}» (مقادیر مجاز: محصول ساده / محصول گروهی (باندل))");
                            }
                            break;
                        case "ProductTemplate":
                            if (!isBlank)
                            {
                                if (ExcelStyleHelper.TryParseInt(raw, out var tplId) && allTemplates.Any(t => t.Id == tplId))
                                    product.ProductTemplateId = tplId;
                                else
                                {
                                    var tpl = allTemplates.FirstOrDefault(t => string.Equals(ExcelStyleHelper.NormalizePersianText(t.Name), strVal, StringComparison.OrdinalIgnoreCase));
                                    if (tpl != null) product.ProductTemplateId = tpl.Id;
                                    else rowErrors.Add($"قالب محصول «{strVal}» یافت نشد.");
                                }
                            }
                            break;
                        case "ParentGroupedProductId":
                            if (!isBlank)
                            {
                                if (ExcelStyleHelper.TryParseInt(raw, out var pgId) && pgId >= 0) product.ParentGroupedProductId = pgId;
                                else rowErrors.Add($"شناسه محصول گروهی والد نامعتبر است: «{strVal}»");
                            }
                            break;
                        case "RequiredProductIds":
                            product.RequiredProductIds = isBlank ? string.Empty : ExcelStyleHelper.ToEnglishDigits(strVal).Replace('،', ',');
                            break;
                        case "VisibleIndividually":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.VisibleIndividually = b; else rowErrors.Add($"مقدار نمایش مستقل نامعتبر است: «{strVal}»"); }
                            break;
                        case "Published":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.Published = b; else rowErrors.Add($"مقدار منتشر شده نامعتبر است: «{strVal}»"); }
                            break;
                        case "ShowOnHomepage":
                            if (!isBlank && currentVendor == null) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.ShowOnHomepage = b; else rowErrors.Add($"مقدار نمایش در صفحه اصلی نامعتبر است: «{strVal}»"); }
                            break;
                        case "DisplayOrder":
                            if (!isBlank && currentVendor == null) { if (ExcelStyleHelper.TryParseInt(raw, out var v)) product.DisplayOrder = v; else rowErrors.Add($"ترتیب نمایش باید عدد صحیح باشد: «{strVal}»"); }
                            break;
                        case "ShortDescription":
                            product.ShortDescription = isBlank ? string.Empty : strVal;
                            break;
                        case "FullDescription":
                            product.FullDescription = isBlank ? string.Empty : strVal;
                            break;
                        case "AdminComment":
                            product.AdminComment = isBlank ? string.Empty : strVal;
                            break;
                        case "Guaranty":
                            if (isBlank)
                                product.GuarantyId = null;
                            else if (ExcelStyleHelper.TryParseInt(raw, out var gId))
                            {
                                if (gId == 0) product.GuarantyId = null;
                                else if (allGuaranties.Any(g => g.Id == gId)) product.GuarantyId = gId;
                                else rowErrors.Add($"گارانتی با شناسه {gId} یافت نشد.");
                            }
                            else
                            {
                                var gMatch = allGuaranties.FirstOrDefault(g => string.Equals(ExcelStyleHelper.NormalizePersianText(g.Name), strVal, StringComparison.OrdinalIgnoreCase));
                                if (gMatch != null) product.GuarantyId = gMatch.Id;
                                else rowErrors.Add($"گارانتی «{strVal}» در سیستم تعریف نشده است.");
                            }
                            break;
                        case "Color":
                            product.Color = isBlank ? string.Empty : ExcelStyleHelper.ToEnglishDigits(strVal);
                            break;
                        case "CustomerClubPoint":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 0) product.CustomerClubPoint = v; else rowErrors.Add($"امتیاز باشگاه مشتریان باید عدد صحیح نامنفی باشد: «{strVal}»"); }
                            break;
                        case "Price":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.Price = v; else rowErrors.Add($"قیمت نامعتبر یا منفی است: «{strVal}»"); }
                            break;
                        case "OldPrice":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.OldPrice = v; else rowErrors.Add($"قیمت خط‌خورده نامعتبر یا منفی است: «{strVal}»"); }
                            break;
                        case "ProductCost":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.ProductCost = v; else rowErrors.Add($"قیمت تمام‌شده نامعتبر است: «{strVal}»"); }
                            break;
                        case "ManageInventoryMethod":
                            if (!isBlank)
                            {
                                var nm = ExcelStyleHelper.NormalizeHeaderKey(strVal);
                                if (ExcelStyleHelper.TryParseInt(raw, out var mi) && Enum.IsDefined(typeof(ManageInventoryMethod), mi))
                                    product.ManageInventoryMethodId = mi;
                                else if (nm.Contains("ویژگی") || nm.Contains("attribute"))
                                    product.ManageInventoryMethodId = (int)ManageInventoryMethod.ManageStockByAttributes;
                                else if (nm.Contains("ردیابی") && !nm.Contains("نکردن") && !nm.Contains("dont"))
                                    product.ManageInventoryMethodId = (int)ManageInventoryMethod.ManageStock;
                                else if (nm.Contains("نکردن") || nm.Contains("dont") || nm == "0")
                                    product.ManageInventoryMethodId = (int)ManageInventoryMethod.DontManageStock;
                                else
                                    rowErrors.Add($"روش مدیریت موجودی نامعتبر است: «{strVal}»");
                            }
                            break;
                        case "StockQuantity":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v)) product.StockQuantity = v; else rowErrors.Add($"موجودی انبار باید عدد صحیح باشد: «{strVal}»"); }
                            break;
                        case "MinStockQuantity":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v)) product.MinStockQuantity = v; else rowErrors.Add($"حداقل موجودی باید عدد صحیح باشد: «{strVal}»"); }
                            break;
                        case "LowStockActivity":
                            if (!isBlank)
                            {
                                var nl = ExcelStyleHelper.NormalizeHeaderKey(strVal);
                                if (ExcelStyleHelper.TryParseInt(raw, out var li) && Enum.IsDefined(typeof(LowStockActivity), li))
                                    product.LowStockActivityId = li;
                                else if (nl.Contains("خرید") || nl.Contains("disable"))
                                    product.LowStockActivityId = (int)LowStockActivity.DisableBuyButton;
                                else if (nl.Contains("انتشار") || nl.Contains("unpublish"))
                                    product.LowStockActivityId = (int)LowStockActivity.Unpublish;
                                else if (nl.Contains("هیچ") || nl.Contains("nothing"))
                                    product.LowStockActivityId = (int)LowStockActivity.Nothing;
                                else
                                    rowErrors.Add($"عملیات کمبود موجودی نامعتبر است: «{strVal}»");
                            }
                            break;
                        case "NotifyAdminForQuantityBelow":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 0) product.NotifyAdminForQuantityBelow = v; else rowErrors.Add($"مقدار اعلان کمبود موجودی نامعتبر است: «{strVal}»"); }
                            break;
                        case "BackorderMode":
                            if (!isBlank)
                            {
                                var nb = ExcelStyleHelper.NormalizeHeaderKey(strVal);
                                if (ExcelStyleHelper.TryParseInt(raw, out var bi) && Enum.IsDefined(typeof(BackorderMode), bi))
                                    product.BackorderModeId = bi;
                                else if (nb.Contains("اطلاع") || nb.Contains("notify"))
                                    product.BackorderModeId = (int)BackorderMode.AllowQtyBelow0AndNotifyCustomer;
                                else if (nb.Contains("اجازه") && !nb.Contains("عدم"))
                                    product.BackorderModeId = (int)BackorderMode.AllowQtyBelow0;
                                else
                                    product.BackorderModeId = (int)BackorderMode.NoBackorders;
                            }
                            break;
                        case "DisplayStockAvailability":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.DisplayStockAvailability = b; else rowErrors.Add($"مقدار نمایش وضعیت موجودی نامعتبر است: «{strVal}»"); }
                            break;
                        case "DisplayStockQuantity":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.DisplayStockQuantity = b; else rowErrors.Add($"مقدار نمایش تعداد موجودی نامعتبر است: «{strVal}»"); }
                            break;
                        case "AllowBackInStockSubscriptions":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.AllowBackInStockSubscriptions = b; else rowErrors.Add($"مقدار اعلان موجودشدن نامعتبر است: «{strVal}»"); }
                            break;
                        case "OrderMinimumQuantity":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 1) product.OrderMinimumQuantity = v; else rowErrors.Add($"حداقل تعداد سفارش باید حداقل ۱ باشد: «{strVal}»"); }
                            break;
                        case "OrderMaximumQuantity":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 1) product.OrderMaximumQuantity = v; else rowErrors.Add($"حداکثر تعداد سفارش باید حداقل ۱ باشد: «{strVal}»"); }
                            break;
                        case "AllowedQuantities":
                            product.AllowedQuantities = isBlank ? string.Empty : ExcelStyleHelper.ToEnglishDigits(strVal).Replace('،', ',');
                            break;
                        case "UseMultipleWarehouses":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.UseMultipleWarehouses = b; else rowErrors.Add($"مقدار چندانبار نامعتبر است: «{strVal}»"); }
                            break;
                        case "WarehouseId":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 0) product.WarehouseId = v; else rowErrors.Add($"شناسه انبار نامعتبر است: «{strVal}»"); }
                            break;
                        case "AllowAddingOnlyExistingAttributeCombinations":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.AllowAddingOnlyExistingAttributeCombinations = b; else rowErrors.Add($"مقدار فقط ترکیبات موجود نامعتبر است: «{strVal}»"); }
                            break;
                        case "IsShipEnabled":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.IsShipEnabled = b; else rowErrors.Add($"مقدار ارسال فعال نامعتبر است: «{strVal}»"); }
                            break;
                        case "IsFreeShipping":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.IsFreeShipping = b; else rowErrors.Add($"مقدار ارسال رایگان نامعتبر است: «{strVal}»"); }
                            break;
                        case "ShipSeparately":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.ShipSeparately = b; else rowErrors.Add($"مقدار ارسال جداگانه نامعتبر است: «{strVal}»"); }
                            break;
                        case "AdditionalShippingCharge":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.AdditionalShippingCharge = v; else rowErrors.Add($"هزینه ارسال اضافی نامعتبر است: «{strVal}»"); }
                            break;
                        case "DeliveryDate":
                            if (isBlank) product.DeliveryDateId = 0;
                            else if (ExcelStyleHelper.TryParseInt(raw, out var dId)) product.DeliveryDateId = dId;
                            else
                            {
                                var dm = allDelivs.FirstOrDefault(d => string.Equals(ExcelStyleHelper.NormalizePersianText(d.Name), strVal, StringComparison.OrdinalIgnoreCase));
                                if (dm != null) product.DeliveryDateId = dm.Id;
                                else rowErrors.Add($"زمان تحویل «{strVal}» یافت نشد.");
                            }
                            break;
                        case "ProductAvailabilityRange":
                            if (isBlank) product.ProductAvailabilityRangeId = 0;
                            else if (ExcelStyleHelper.TryParseInt(raw, out var aId)) product.ProductAvailabilityRangeId = aId;
                            else
                            {
                                var am = allAvails.FirstOrDefault(a => string.Equals(ExcelStyleHelper.NormalizePersianText(a.Name), strVal, StringComparison.OrdinalIgnoreCase));
                                if (am != null) product.ProductAvailabilityRangeId = am.Id;
                                else rowErrors.Add($"بازه دسترسی «{strVal}» یافت نشد.");
                            }
                            break;
                        case "Weight":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.Weight = v; else rowErrors.Add($"وزن باید عدد نامنفی باشد: «{strVal}»"); }
                            break;
                        case "Length":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.Length = v; else rowErrors.Add($"طول باید عدد نامنفی باشد: «{strVal}»"); }
                            break;
                        case "Width":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.Width = v; else rowErrors.Add($"عرض باید عدد نامنفی باشد: «{strVal}»"); }
                            break;
                        case "Height":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.Height = v; else rowErrors.Add($"ارتفاع باید عدد نامنفی باشد: «{strVal}»"); }
                            break;
                        case "IsTaxExempt":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.IsTaxExempt = b; else rowErrors.Add($"مقدار معاف از مالیات نامعتبر است: «{strVal}»"); }
                            break;
                        case "TaxCategory":
                            if (isBlank) product.TaxCategoryId = 0;
                            else if (ExcelStyleHelper.TryParseInt(raw, out var txId)) product.TaxCategoryId = txId;
                            else
                            {
                                var txm = allTaxes.FirstOrDefault(t => string.Equals(ExcelStyleHelper.NormalizePersianText(t.Name), strVal, StringComparison.OrdinalIgnoreCase));
                                if (txm != null) product.TaxCategoryId = txm.Id;
                                else rowErrors.Add($"دسته مالیاتی «{strVal}» یافت نشد.");
                            }
                            break;
                        case "Gtin":
                            product.Gtin = isBlank ? string.Empty : ExcelStyleHelper.ToEnglishDigits(strVal);
                            break;
                        case "ManufacturerPartNumber":
                            product.ManufacturerPartNumber = isBlank ? string.Empty : ExcelStyleHelper.ToEnglishDigits(strVal);
                            break;
                        case "DisableBuyButton":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.DisableBuyButton = b; else rowErrors.Add($"مقدار غیرفعال‌سازی دکمه خرید نامعتبر است: «{strVal}»"); }
                            break;
                        case "DisableWishlistButton":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.DisableWishlistButton = b; else rowErrors.Add($"مقدار غیرفعال‌سازی دکمه علاقه‌مندی نامعتبر است: «{strVal}»"); }
                            break;
                        case "CallForPrice":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.CallForPrice = b; else rowErrors.Add($"مقدار تماس برای قیمت نامعتبر است: «{strVal}»"); }
                            break;
                        case "AvailableForPreOrder":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.AvailableForPreOrder = b; else rowErrors.Add($"مقدار پیش‌فروش نامعتبر است: «{strVal}»"); }
                            break;
                        case "PreOrderAvailabilityStartDateTimeUtc":
                            if (ExcelStyleHelper.TryParseDateTime(raw, out var preDt)) product.PreOrderAvailabilityStartDateTimeUtc = preDt;
                            else rowErrors.Add($"فرمت تاریخ شروع پیش‌فروش نامعتبر است: «{strVal}»");
                            break;
                        case "NotReturnable":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.NotReturnable = b; else rowErrors.Add($"مقدار غیرقابل مرجوع نامعتبر است: «{strVal}»"); }
                            break;
                        case "CustomerEntersPrice":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.CustomerEntersPrice = b; else rowErrors.Add($"مقدار قیمت پیشنهادی مشتری نامعتبر است: «{strVal}»"); }
                            break;
                        case "MinimumCustomerEnteredPrice":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.MinimumCustomerEnteredPrice = v; else rowErrors.Add($"حداقل قیمت مشتری نامعتبر است: «{strVal}»"); }
                            break;
                        case "MaximumCustomerEnteredPrice":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.MaximumCustomerEnteredPrice = v; else rowErrors.Add($"حداکثر قیمت مشتری نامعتبر است: «{strVal}»"); }
                            break;
                        case "MarkAsNew":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.MarkAsNew = b; else rowErrors.Add($"مقدار محصول جدید نامعتبر است: «{strVal}»"); }
                            break;
                        case "MarkAsNewStartDateTimeUtc":
                            if (ExcelStyleHelper.TryParseDateTime(raw, out var mns)) product.MarkAsNewStartDateTimeUtc = mns;
                            else rowErrors.Add($"فرمت تاریخ شروع جدید بودن نامعتبر است: «{strVal}»");
                            break;
                        case "MarkAsNewEndDateTimeUtc":
                            if (ExcelStyleHelper.TryParseDateTime(raw, out var mne)) product.MarkAsNewEndDateTimeUtc = mne;
                            else rowErrors.Add($"فرمت تاریخ پایان جدید بودن نامعتبر است: «{strVal}»");
                            break;
                        case "AvailableStartDateTimeUtc":
                            if (ExcelStyleHelper.TryParseDateTime(raw, out var asd)) product.AvailableStartDateTimeUtc = asd;
                            else rowErrors.Add($"فرمت تاریخ شروع دسترسی نامعتبر است: «{strVal}»");
                            break;
                        case "AvailableEndDateTimeUtc":
                            if (ExcelStyleHelper.TryParseDateTime(raw, out var aed)) product.AvailableEndDateTimeUtc = aed;
                            else rowErrors.Add($"فرمت تاریخ پایان دسترسی نامعتبر است: «{strVal}»");
                            break;
                        case "AllowCustomerReviews":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.AllowCustomerReviews = b; else rowErrors.Add($"مقدار اجازه ثبت دیدگاه نامعتبر است: «{strVal}»"); }
                            break;
                        case "RequireOtherProducts":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.RequireOtherProducts = b; else rowErrors.Add($"مقدار نیازمند محصولات دیگر نامعتبر است: «{strVal}»"); }
                            break;
                        case "AutomaticallyAddRequiredProducts":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.AutomaticallyAddRequiredProducts = b; else rowErrors.Add($"مقدار افزودن خودکار محصولات الزامی نامعتبر است: «{strVal}»"); }
                            break;
                        case "MetaTitle":
                            product.MetaTitle = isBlank ? string.Empty : strVal;
                            break;
                        case "MetaKeywords":
                            product.MetaKeywords = isBlank ? string.Empty : strVal;
                            break;
                        case "MetaDescription":
                            product.MetaDescription = isBlank ? string.Empty : strVal;
                            break;
                        case "MetaCanonical":
                            product.MetaCanonical = isBlank ? string.Empty : strVal;
                            break;
                        case "Vendor":
                            if (currentVendor == null)
                            {
                                if (isBlank) product.VendorId = 0;
                                else if (ExcelStyleHelper.TryParseInt(raw, out var vId)) product.VendorId = vId;
                                else
                                {
                                    var vm = allVendors.FirstOrDefault(v => string.Equals(ExcelStyleHelper.NormalizePersianText(v.Name), strVal, StringComparison.OrdinalIgnoreCase));
                                    if (vm != null) product.VendorId = vm.Id;
                                    else rowErrors.Add($"فروشنده «{strVal}» یافت نشد.");
                                }
                            }
                            break;
                        case "LimitedToStores":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.LimitedToStores = b; else rowErrors.Add($"مقدار محدود به فروشگاه‌ها نامعتبر است: «{strVal}»"); }
                            break;
                        case "IsGiftCard":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.IsGiftCard = b; else rowErrors.Add($"مقدار کارت هدیه نامعتبر است: «{strVal}»"); }
                            break;
                        case "GiftCardType":
                            if (!isBlank && ExcelStyleHelper.TryParseInt(raw, out var gct)) product.GiftCardTypeId = gct;
                            break;
                        case "OverriddenGiftCardAmount":
                            if (isBlank) product.OverriddenGiftCardAmount = null;
                            else if (ExcelStyleHelper.TryParseDecimal(raw, out var gca) && gca >= 0) product.OverriddenGiftCardAmount = gca;
                            else rowErrors.Add($"مبلغ کارت هدیه نامعتبر است: «{strVal}»");
                            break;
                        case "IsDownload":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.IsDownload = b; else rowErrors.Add($"مقدار محصول دانلودی نامعتبر است: «{strVal}»"); }
                            break;
                        case "UnlimitedDownloads":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.UnlimitedDownloads = b; else rowErrors.Add($"مقدار دانلود نامحدود نامعتبر است: «{strVal}»"); }
                            break;
                        case "MaxNumberOfDownloads":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 0) product.MaxNumberOfDownloads = v; else rowErrors.Add($"حداکثر دانلود نامعتبر است: «{strVal}»"); }
                            break;
                        case "IsRecurring":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.IsRecurring = b; else rowErrors.Add($"مقدار محصول دوره‌ای نامعتبر است: «{strVal}»"); }
                            break;
                        case "RecurringCycleLength":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 0) product.RecurringCycleLength = v; else rowErrors.Add($"طول دوره نامعتبر است: «{strVal}»"); }
                            break;
                        case "RecurringCyclePeriod":
                            if (!isBlank && ExcelStyleHelper.TryParseInt(raw, out var rcp)) product.RecurringCyclePeriodId = rcp;
                            break;
                        case "RecurringTotalCycles":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 0) product.RecurringTotalCycles = v; else rowErrors.Add($"تعداد دوره‌ها نامعتبر است: «{strVal}»"); }
                            break;
                        case "IsRental":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.IsRental = b; else rowErrors.Add($"مقدار محصول اجاره‌ای نامعتبر است: «{strVal}»"); }
                            break;
                        case "RentalPriceLength":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseInt(raw, out var v) && v >= 0) product.RentalPriceLength = v; else rowErrors.Add($"مدت اجاره نامعتبر است: «{strVal}»"); }
                            break;
                        case "RentalPricePeriod":
                            if (!isBlank && ExcelStyleHelper.TryParseInt(raw, out var rpp)) product.RentalPricePeriodId = rpp;
                            break;
                        case "BasepriceEnabled":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseBool(raw, out var b)) product.BasepriceEnabled = b; else rowErrors.Add($"مقدار قیمت پایه فعال نامعتبر است: «{strVal}»"); }
                            break;
                        case "BasepriceAmount":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.BasepriceAmount = v; else rowErrors.Add($"مقدار قیمت پایه نامعتبر است: «{strVal}»"); }
                            break;
                        case "BasepriceUnit":
                            if (isBlank) product.BasepriceUnitId = 0;
                            else if (ExcelStyleHelper.TryParseInt(raw, out var buId)) product.BasepriceUnitId = buId;
                            else
                            {
                                var wm = allWeights.FirstOrDefault(w => string.Equals(ExcelStyleHelper.NormalizePersianText(w.Name), strVal, StringComparison.OrdinalIgnoreCase));
                                if (wm != null) product.BasepriceUnitId = wm.Id;
                            }
                            break;
                        case "BasepriceBaseAmount":
                            if (!isBlank) { if (ExcelStyleHelper.TryParseDecimal(raw, out var v) && v >= 0) product.BasepriceBaseAmount = v; else rowErrors.Add($"مقدار مرجع قیمت پایه نامعتبر است: «{strVal}»"); }
                            break;
                        case "BasepriceBaseUnit":
                            if (isBlank) product.BasepriceBaseUnitId = 0;
                            else if (ExcelStyleHelper.TryParseInt(raw, out var bbuId)) product.BasepriceBaseUnitId = bbuId;
                            else
                            {
                                var wm = allWeights.FirstOrDefault(w => string.Equals(ExcelStyleHelper.NormalizePersianText(w.Name), strVal, StringComparison.OrdinalIgnoreCase));
                                if (wm != null) product.BasepriceBaseUnitId = wm.Id;
                            }
                            break;
                    }
                }

                // Validate relation columns BEFORE saving so bad rows fail atomically!
                List<int>? resolvedCatIds = null;
                if (colMap.ContainsKey("Categories"))
                {
                    resolvedCatIds = new List<int>();
                    var catRaw = GetStr("Categories");
                    if (!string.IsNullOrWhiteSpace(catRaw))
                    {
                        foreach (var part in catRaw.Split(new[] { ';', '؛', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                        {
                            if (ExcelStyleHelper.TryParseInt(part, out var cid) && allCats.Any(c => c.Id == cid))
                                resolvedCatIds.Add(cid);
                            else
                            {
                                var cm = allCats.FirstOrDefault(c => string.Equals(ExcelStyleHelper.NormalizePersianText(c.Name), ExcelStyleHelper.NormalizePersianText(part), StringComparison.OrdinalIgnoreCase));
                                if (cm != null) resolvedCatIds.Add(cm.Id);
                                else rowErrors.Add($"دسته‌بندی «{part}» در سیستم یافت نشد.");
                            }
                        }
                    }
                }

                List<int>? resolvedManIds = null;
                if (colMap.ContainsKey("Manufacturers"))
                {
                    resolvedManIds = new List<int>();
                    var manRaw = GetStr("Manufacturers");
                    if (!string.IsNullOrWhiteSpace(manRaw))
                    {
                        foreach (var part in manRaw.Split(new[] { ';', '؛', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                        {
                            if (ExcelStyleHelper.TryParseInt(part, out var mid) && allMans.Any(m => m.Id == mid))
                                resolvedManIds.Add(mid);
                            else
                            {
                                var mm = allMans.FirstOrDefault(m => string.Equals(ExcelStyleHelper.NormalizePersianText(m.Name), ExcelStyleHelper.NormalizePersianText(part), StringComparison.OrdinalIgnoreCase));
                                if (mm != null) resolvedManIds.Add(mm.Id);
                                else rowErrors.Add($"برند «{part}» در سیستم یافت نشد.");
                            }
                        }
                    }
                }

                if (rowErrors.Count > 0)
                {
                    report.Errors.Add(new ExcelImportRowError
                    {
                        RowNumber = r,
                        Identifier = rowIdentifier,
                        Reason = string.Join(" | ", rowErrors)
                    });
                    continue;
                }

                product.UpdatedOnUtc = DateTime.UtcNow;
                if (isNew)
                {
                    await prodRepo.InsertAsync(product, publishEvent: false);
                    productsById[product.Id] = product;
                    if (!string.IsNullOrWhiteSpace(product.Sku))
                        productsBySku[product.Sku.Trim()] = product;
                    report.CreatedCount++;
                }
                else
                {
                    await prodRepo.UpdateAsync(product, publishEvent: false);
                    report.UpdatedCount++;
                }

                // Update Categories mapping only when Categories column was provided
                if (resolvedCatIds != null)
                {
                    var existingPc = (await prodCatRepo.GetAllAsync(q => q.Where(x => x.ProductId == product.Id))).ToList();
                    foreach (var rm in existingPc.Where(x => !resolvedCatIds.Contains(x.CategoryId)))
                        await prodCatRepo.DeleteAsync(rm, publishEvent: false);
                    var existingSet = existingPc.Select(x => x.CategoryId).ToHashSet();
                    var ord = 1;
                    foreach (var cid in resolvedCatIds.Distinct())
                    {
                        if (!existingSet.Contains(cid))
                            await prodCatRepo.InsertAsync(new ProductCategory { ProductId = product.Id, CategoryId = cid, DisplayOrder = ord }, publishEvent: false);
                        ord++;
                    }
                }

                // Update Manufacturers mapping only when Manufacturers column was provided
                if (resolvedManIds != null)
                {
                    var existingPm = (await prodManRepo.GetAllAsync(q => q.Where(x => x.ProductId == product.Id))).ToList();
                    foreach (var rm in existingPm.Where(x => !resolvedManIds.Contains(x.ManufacturerId)))
                        await prodManRepo.DeleteAsync(rm, publishEvent: false);
                    var existingSet = existingPm.Select(x => x.ManufacturerId).ToHashSet();
                    var ord = 1;
                    foreach (var mid in resolvedManIds.Distinct())
                    {
                        if (!existingSet.Contains(mid))
                            await prodManRepo.InsertAsync(new ProductManufacturer { ProductId = product.Id, ManufacturerId = mid, DisplayOrder = ord }, publishEvent: false);
                        ord++;
                    }
                }

                // Update ProductTags only when ProductTags column was provided
                if (colMap.ContainsKey("ProductTags"))
                {
                    var rawTags = GetStr("ProductTags");
                    var parsedTags = string.IsNullOrWhiteSpace(rawTags)
                        ? Array.Empty<string>()
                        : rawTags.Split(new[] { ';', '؛', ',', '،' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    await tagService.UpdateProductTagsAsync(product, parsedTags);
                }

                // Update SeName only when SeName column was provided (or for brand-new product)
                if (colMap.ContainsKey("SeName") || isNew)
                {
                    var desiredSlug = colMap.ContainsKey("SeName") ? GetStr("SeName") : string.Empty;
                    var validated = await urlRecordService.ValidateSeNameAsync(product, desiredSlug, product.Name, true);
                    await urlRecordService.SaveSlugAsync(product, validated, 0);
                }

                // Update SpecificationAttributes ("نام: مقدار; نام2: مقدار2") only when Specifications column was provided
                if (colMap.ContainsKey("Specifications"))
                {
                    var rawSpecs = GetStr("Specifications");
                    var existingSpecs = (await prodSpecRepo.GetAllAsync(q => q.Where(x => x.ProductId == product.Id))).ToList();
                    foreach (var oldSpec in existingSpecs)
                        await prodSpecRepo.DeleteAsync(oldSpec, publishEvent: false);

                    if (!string.IsNullOrWhiteSpace(rawSpecs))
                    {
                        var dispOrd = 1;
                        foreach (var pair in rawSpecs.Split(new[] { ';', '؛' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                        {
                            var colonIdx = pair.IndexOf(':');
                            if (colonIdx <= 0) continue;
                            var sName = ExcelStyleHelper.NormalizePersianText(pair[..colonIdx]);
                            var sVal = ExcelStyleHelper.NormalizePersianText(pair[(colonIdx + 1)..]);
                            if (string.IsNullOrWhiteSpace(sName) || string.IsNullOrWhiteSpace(sVal)) continue;

                            var attr = allSpecAttrs.FirstOrDefault(a => string.Equals(ExcelStyleHelper.NormalizePersianText(a.Name), sName, StringComparison.OrdinalIgnoreCase));
                            if (attr == null)
                            {
                                attr = new SpecificationAttribute { Name = sName, DisplayOrder = allSpecAttrs.Count + 1 };
                                await specAttrRepo.InsertAsync(attr, publishEvent: false);
                                allSpecAttrs.Add(attr);
                            }

                            var opt = allSpecOpts.FirstOrDefault(o => o.SpecificationAttributeId == attr.Id && string.Equals(ExcelStyleHelper.NormalizePersianText(o.Name), sVal, StringComparison.OrdinalIgnoreCase));
                            if (opt == null)
                            {
                                opt = new SpecificationAttributeOption { SpecificationAttributeId = attr.Id, Name = sVal, DisplayOrder = 1 };
                                await specOptRepo.InsertAsync(opt, publishEvent: false);
                                allSpecOpts.Add(opt);
                            }

                            await prodSpecRepo.InsertAsync(new ProductSpecificationAttribute
                            {
                                ProductId = product.Id,
                                AttributeTypeId = (int)SpecificationAttributeType.Option,
                                SpecificationAttributeOptionId = opt.Id,
                                CustomValue = sVal,
                                AllowFiltering = false,
                                ShowOnProductPage = true,
                                DisplayOrder = dispOrd++,
                                Highlight = dispOrd <= 5,
                                CreatedOnUtc = DateTime.UtcNow
                            }, publishEvent: false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                report.Errors.Add(new ExcelImportRowError
                {
                    RowNumber = r,
                    Identifier = string.IsNullOrEmpty(rowIdentifier) ? $"ردیف {r}" : rowIdentifier,
                    Reason = $"خطای سیستمی در پردازش ردیف: {ex.InnerException?.Message ?? ex.Message}"
                });
            }
        }

        // Clear all relevant caches so storefront & admin reflect updates immediately
        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Product>.Prefix);
        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<ProductCategory>.Prefix);
        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<ProductManufacturer>.Prefix);
        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<ProductTag>.Prefix);
        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<ProductSpecificationAttribute>.Prefix);
        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<UrlRecord>.Prefix);

        report.Success = report.SuccessCount > 0 || report.ErrorCount == 0;
        report.Message = report.ErrorCount == 0
            ? $"عملیات با موفقیت انجام شد: {report.UpdatedCount} ردیف به‌روزرسانی و {report.CreatedCount} ردیف جدید ایجاد شد."
            : $"پردازش تکمیل شد: {report.SuccessCount} ردیف موفق ({report.UpdatedCount} به‌روزرسانی، {report.CreatedCount} ایجاد) و {report.ErrorCount} ردیف دارای خطا.";

        return report;
    }
}
