using System.Globalization;
using System.Reflection;
using Application.ExportImport;
using Application.ExportImport.Help;
using Application.Security;
using Domain;
using Domain.Defaults;
using Domain.Entities.Affiliates;
using Domain.Entities.Catalog;
using Domain.Entities.Common;
using Domain.Entities.Configuration;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Entities.Discounts;
using Domain.Entities.Festival;
using Domain.Entities.Guaranties;
using Domain.Entities.Localization;
using Domain.Entities.Logging;
using Domain.Entities.Messages;
using Domain.Entities.Orders;
using Domain.Entities.Orders.Enums;
using Domain.Entities.Payments.Enums;
using Domain.Entities.PickupInSStore;
using Domain.Entities.Security;
using Domain.Entities.Seo;
using Domain.Entities.Shipping;
using Domain.Entities.Shipping.Enums;
using Domain.Entities.Stores;
using Domain.Entities.Tasks;
using Domain.Entities.Tax;
using Domain.Entities.Topics;
using Domain.Entities.Vendors;
using Domain.Entities.Wallet;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Persistence;
using Domain.Primitives;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;
using SharedKernel.Settings.Contact;
using SharedKernel.Settings.CorporateSales;
using SharedKernel.Settings.ProductRequests;

namespace Presentation.Areas.Admin.Services;

public partial class AdminUniversalExcelService : IAdminUniversalExcelService
{
    private readonly IServiceProvider _sp;
    private readonly IWorkContext _workContext;
    private readonly IPermissionService _permissionService;
    private readonly IStaticCacheManager _cacheManager;

    private sealed class EntityDescriptor
    {
        public string Key { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string FileName { get; init; } = string.Empty;
        public PermissionRecord Permission { get; init; } = StandardPermissionProvider.AccessAdminPanel;
        public bool SupportsImport { get; init; } = true;
        public Func<AdminUniversalExcelService, IList<int>?, Task<byte[]>> ExportAsync { get; init; } = default!;
        public Func<AdminUniversalExcelService, Stream, Task<ExcelImportReport>>? ImportAsync { get; init; }
    }

    private static readonly Dictionary<string, EntityDescriptor> Descriptors = BuildRegistry();

    public AdminUniversalExcelService(
        IServiceProvider sp,
        IWorkContext workContext,
        IPermissionService permissionService,
        IStaticCacheManager cacheManager)
    {
        _sp = sp;
        _workContext = workContext;
        _permissionService = permissionService;
        _cacheManager = cacheManager;
    }

    #region Public API

    public AdminExcelEntityInfo? GetEntityInfo(string entityKey)
    {
        if (string.IsNullOrWhiteSpace(entityKey))
            return null;

        if (!Descriptors.TryGetValue(NormalizeKey(entityKey), out var desc))
            return null;

        return new AdminExcelEntityInfo
        {
            Key = desc.Key,
            Title = desc.Title,
            FileName = desc.FileName,
            SupportsImport = desc.SupportsImport
        };
    }

    public IReadOnlyList<AdminExcelEntityInfo> GetAllEntities()
    {
        return Descriptors.Values
            .Select(d => new AdminExcelEntityInfo
            {
                Key = d.Key,
                Title = d.Title,
                FileName = d.FileName,
                SupportsImport = d.SupportsImport
            })
            .OrderBy(x => x.Key)
            .ToList();
    }

    public async Task<bool> AuthorizeEntityAsync(string entityKey)
    {
        if (string.IsNullOrWhiteSpace(entityKey))
            return false;

        if (!Descriptors.TryGetValue(NormalizeKey(entityKey), out var desc))
            return false;

        return await _permissionService.AuthorizeAsync(desc.Permission);
    }

    public async Task<(byte[] Bytes, string FileName)> ExportEntityAsync(string entityKey, IList<int>? selectedIds = null)
    {
        var key = NormalizeKey(entityKey);
        if (!Descriptors.TryGetValue(key, out var desc))
            throw new InvalidOperationException($"موجودیت اکسل با کلید «{entityKey}» تعریف نشده است.");

        var bytes = await desc.ExportAsync(this, selectedIds);
        var stamp = ExcelStyleHelper.FormatJalaliDateTime(DateTime.UtcNow).Split(' ')[0].Replace("/", "-");
        var fileName = $"{desc.FileName}_{stamp}.xlsx";
        return (bytes, fileName);
    }

    public async Task<ExcelImportReport> ImportEntityAsync(string entityKey, Stream excelStream)
    {
        var key = NormalizeKey(entityKey);
        if (!Descriptors.TryGetValue(key, out var desc))
        {
            return new ExcelImportReport
            {
                EntityKey = entityKey,
                EntityTitle = entityKey,
                Success = false,
                Message = $"موجودیت اکسل با کلید «{entityKey}» یافت نشد."
            };
        }

        if (!desc.SupportsImport || desc.ImportAsync == null)
        {
            return new ExcelImportReport
            {
                EntityKey = desc.Key,
                EntityTitle = desc.Title,
                Success = false,
                Message = $"بخش «{desc.Title}» صرفاً گزارش/لاگ است و قابلیت به‌روزرسانی از طریق اکسل ندارد."
            };
        }

        return await desc.ImportAsync(this, excelStream);
    }

    public byte[] ExportClientTable(ClientTableExportRequest request)
    {
        request ??= new ClientTableExportRequest();
        var sheetName = SanitizeSheetName(string.IsNullOrWhiteSpace(request.Title) ? "گزارش" : request.Title);

        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add(sheetName);
            var headers = request.Headers ?? new List<string>();
            var rows = request.Rows ?? new List<List<string>>();

            for (var c = 0; c < headers.Count; c++)
                ws.Cells[1, c + 1].Value = headers[c] ?? string.Empty;

            var rowIdx = 2;
            foreach (var row in rows)
            {
                if (row == null) continue;
                var colCount = Math.Max(headers.Count, row.Count);
                for (var c = 0; c < colCount; c++)
                {
                    var raw = c < row.Count ? (row[c] ?? string.Empty).Trim() : string.Empty;
                    var header = c < headers.Count ? headers[c] ?? string.Empty : string.Empty;

                    // Preserve numeric formatting for pure numeric columns that are not ID/phone/code columns
                    if (!string.IsNullOrWhiteSpace(raw) &&
                        !IsLikelyCodeOrPhoneHeader(header) &&
                        !raw.StartsWith("0") &&
                        ExcelStyleHelper.TryParseDecimal(raw, out var decVal) &&
                        !raw.Contains('/') && !raw.Contains(':') && !raw.Contains('-'))
                    {
                        ws.Cells[rowIdx, c + 1].Value = decVal;
                    }
                    else
                    {
                        ws.Cells[rowIdx, c + 1].Value = SanitizeExcelFormulaCell(raw);
                    }
                }
                rowIdx++;
            }

            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: headers.Count > 0);
            xl.Save();
        }

        return stream.ToArray();
    }

    #endregion

    #region Registry

    private static string NormalizeKey(string key) => (key ?? string.Empty).Trim().ToLowerInvariant();

    private static Dictionary<string, EntityDescriptor> BuildRegistry()
    {
        var map = new Dictionary<string, EntityDescriptor>(StringComparer.OrdinalIgnoreCase);

        void Register(EntityDescriptor desc) => map[desc.Key] = desc;

        void RegisterGeneric<TEntity>(
            string key,
            string title,
            string fileName,
            PermissionRecord permission,
            bool supportsImport = true,
            string[]? requiredForCreate = null,
            string[]? naturalLookupProps = null)
            where TEntity : BaseEntity, new()
        {
            Register(new EntityDescriptor
            {
                Key = key,
                Title = title,
                FileName = fileName,
                Permission = permission,
                SupportsImport = supportsImport,
                ExportAsync = (svc, ids) => svc.ExportGenericEntityAsync<TEntity>(title, ids),
                ImportAsync = supportsImport
                    ? (svc, stream) => svc.ImportGenericEntityAsync<TEntity>(key, title, stream, requiredForCreate, naturalLookupProps)
                    : null
            });
        }

        // 1) Specialized domain handlers
        Register(new EntityDescriptor
        {
            Key = "product",
            Title = "محصولات",
            FileName = "products",
            Permission = StandardPermissionProvider.ManageProducts,
            SupportsImport = true,
            ExportAsync = async (svc, ids) =>
            {
                var repo = svc._sp.GetRequiredService<IRepository<Product>>();
                var list = await repo.GetAllAsync(q =>
                {
                    q = q.Where(p => !p.Deleted);
                    if (ids != null && ids.Count > 0)
                        q = q.Where(p => ids.Contains(p.Id));
                    return q.OrderBy(p => p.Id);
                });
                return await svc.ExportProductsFullAsync(list);
            },
            ImportAsync = (svc, stream) => svc.ImportProductsFullAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "category",
            Title = "دسته‌بندی‌ها",
            FileName = "categories",
            Permission = StandardPermissionProvider.ManageCategories,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportCategoriesAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportCategoriesAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "manufacturer",
            Title = "برندها و تولیدکنندگان",
            FileName = "manufacturers",
            Permission = StandardPermissionProvider.ManageManufacturers,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportManufacturersAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportManufacturersAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "order",
            Title = "سفارشات",
            FileName = "orders",
            Permission = StandardPermissionProvider.ManageOrders,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportOrdersAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportOrdersAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "customer",
            Title = "مشتریان",
            FileName = "customers",
            Permission = StandardPermissionProvider.ManageCustomers,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportCustomersAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportCustomersAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "blog",
            Title = "مطالب بلاگ",
            FileName = "blog_posts",
            Permission = StandardPermissionProvider.ManageTopics,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportBlogPostsAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportBlogPostsAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "contactmessages",
            Title = "پیام‌های تماس با ما",
            FileName = "contact_messages",
            Permission = StandardPermissionProvider.ManageTopics,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportContactMessagesAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportContactMessagesAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "corporatesales",
            Title = "درخواست‌های خرید سازمانی",
            FileName = "corporate_sales_requests",
            Permission = StandardPermissionProvider.ManageTopics,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportCorporateSalesAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportCorporateSalesAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "productrequests",
            Title = "درخواست‌های تأمین محصول",
            FileName = "product_requests",
            Permission = StandardPermissionProvider.ManageTopics,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportProductRequestsAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportProductRequestsAsync(stream)
        });

        Register(new EntityDescriptor
        {
            Key = "productfeedback",
            Title = "گزارش‌های نارضایتی محصول",
            FileName = "product_feedback",
            Permission = StandardPermissionProvider.ManageProductReviews,
            SupportsImport = true,
            ExportAsync = (svc, ids) => svc.ExportProductFeedbackAsync(ids),
            ImportAsync = (svc, stream) => svc.ImportProductFeedbackAsync(stream)
        });

        // 2) Generic handlers covering ALL other Admin tables
        RegisterGeneric<Discount>("discount", "تخفیف‌ها", "discounts", StandardPermissionProvider.ManageDiscounts, true, new[] { "Name" }, new[] { "CouponCode", "Name" });
        RegisterGeneric<GiftCard>("giftcard", "کارت‌های هدیه", "gift_cards", StandardPermissionProvider.ManageGiftCards, true, new[] { "GiftCardCouponCode" }, new[] { "GiftCardCouponCode" });
        RegisterGeneric<Affiliate>("affiliate", "بازاریابان", "affiliates", StandardPermissionProvider.ManageAffiliates, true);
        RegisterGeneric<Vendor>("vendor", "فروشندگان", "vendors", StandardPermissionProvider.ManageVendors, true, new[] { "Name" }, new[] { "Email", "Name" });
        RegisterGeneric<Topic>("topic", "صفحات محتوا", "topics", StandardPermissionProvider.ManageTopics, true, new[] { "SystemName" }, new[] { "SystemName" });
        RegisterGeneric<ProductReview>("productreview", "دیدگاه‌های محصولات", "product_reviews", StandardPermissionProvider.ManageProductReviews, true);
        RegisterGeneric<ProductTag>("producttag", "برچسب‌های محصول", "product_tags", StandardPermissionProvider.ManageProductTags, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<ProductAttribute>("productattribute", "ویژگی‌های محصول", "product_attributes", StandardPermissionProvider.ManageAttributes, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<ProductAttributeCombination>("productattributecombination", "ترکیبات ویژگی محصول", "product_attribute_combinations", StandardPermissionProvider.ManageProducts, true, null, new[] { "Sku" });
        RegisterGeneric<SpecificationAttribute>("specificationattribute", "مشخصات فنی", "specification_attributes", StandardPermissionProvider.ManageAttributes, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<SpecificationAttributeGroup>("specificationattributegroup", "گروه‌های مشخصات فنی", "specification_attribute_groups", StandardPermissionProvider.ManageAttributes, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<Guaranty>("guaranty", "گارانتی‌ها", "guaranties", StandardPermissionProvider.ManageGuaranties, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<Currency>("currency", "ارزها", "currencies", StandardPermissionProvider.ManageCurrencies, true, new[] { "Name", "CurrencyCode" }, new[] { "CurrencyCode", "Name" });
        RegisterGeneric<StateProvince>("stateprovince", "استان‌ها", "state_provinces", StandardPermissionProvider.ManageCountries, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<City>("city", "شهرها", "cities", StandardPermissionProvider.ManageCountries, true, new[] { "Name" });
        RegisterGeneric<Warehouse>("warehouse", "انبارها", "warehouses", StandardPermissionProvider.ManageShippingSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<ShippingMethod>("shippingmethod", "روش‌های ارسال", "shipping_methods", StandardPermissionProvider.ManageShippingSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<DeliveryDate>("deliverydate", "زمان‌های تحویل", "delivery_dates", StandardPermissionProvider.ManageShippingSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<ProductAvailabilityRange>("productavailabilityrange", "بازه‌های دسترسی محصول", "availability_ranges", StandardPermissionProvider.ManageShippingSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<StorePickupPoint>("storepickuppoint", "نقاط تحویل حضوری", "pickup_points", StandardPermissionProvider.ManageShippingSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<Festival>("festival", "جشنواره‌ها", "festivals", StandardPermissionProvider.ManageFestivals, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<NewsLetterSubscription>("newslettersubscription", "اعضای خبرنامه", "newsletter_subscriptions", StandardPermissionProvider.ManageNewsletterSubscribers, true, new[] { "Email" }, new[] { "Email" });
        RegisterGeneric<UrlRedirect>("urlredirect", "ریدایرکت‌های آدرس", "url_redirects", StandardPermissionProvider.ManageUrlRedirect, true);
        RegisterGeneric<UrlRecord>("urlrecord", "نامک‌های سئو (URL)", "url_records", StandardPermissionProvider.ManageMaintenance, true, new[] { "Slug" }, new[] { "Slug" });
        RegisterGeneric<ReturnRequest>("returnrequest", "درخواست‌های مرجوعی", "return_requests", StandardPermissionProvider.ManageReturnRequests, true);
        RegisterGeneric<CustomerClub>("customerclub", "باشگاه مشتریان", "customer_club", StandardPermissionProvider.ManageCustomerClub, true);
        RegisterGeneric<CustomerClubLevel>("customerclublevel", "سطوح باشگاه مشتریان", "customer_club_levels", StandardPermissionProvider.ManageCustomerClub, true, new[] { "Title" }, new[] { "Title" });
        RegisterGeneric<CustomerRole>("customerrole", "نقش‌های کاربری", "customer_roles", StandardPermissionProvider.ManageCustomers, true, new[] { "Name" }, new[] { "SystemName", "Name" });
        RegisterGeneric<WalletHistory>("wallet", "تاریخچه کیف پول", "wallet_history", StandardPermissionProvider.ManageWallet, true);
        RegisterGeneric<Campaign>("campaign", "کمپین‌های تبلیغاتی", "campaigns", StandardPermissionProvider.ManageCampaigns, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<Language>("language", "زبان‌ها", "languages", StandardPermissionProvider.ManageLanguages, true, new[] { "Name" }, new[] { "LanguageCulture", "Name" });
        RegisterGeneric<LocaleStringResource>("localestringresource", "منابع ترجمه", "locale_resources", StandardPermissionProvider.ManageLanguages, true, new[] { "ResourceName" }, new[] { "ResourceName" });
        RegisterGeneric<Store>("store", "فروشگاه‌ها", "stores", StandardPermissionProvider.ManageStores, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<TaxCategory>("taxcategory", "دسته‌های مالیاتی", "tax_categories", StandardPermissionProvider.ManageTaxSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<MeasureWeight>("measureweight", "واحدهای وزن", "measure_weights", StandardPermissionProvider.ManageShippingSettings, true, new[] { "Name" }, new[] { "SystemKeyword", "Name" });
        RegisterGeneric<MeasureDimension>("measuredimension", "واحدهای ابعاد", "measure_dimensions", StandardPermissionProvider.ManageShippingSettings, true, new[] { "Name" }, new[] { "SystemKeyword", "Name" });
        RegisterGeneric<EmailAccount>("emailaccount", "حساب‌های ایمیل", "email_accounts", StandardPermissionProvider.ManageEmailAccounts, true, new[] { "Email" }, new[] { "Email" });
        RegisterGeneric<SMSAccount>("sms", "پنل‌های پیامک", "sms_accounts", StandardPermissionProvider.ManageSMSAccounts, true);
        RegisterGeneric<MessageTemplate>("messagetemplate", "قالب‌های ایمیل", "message_templates", StandardPermissionProvider.ManageMessageTemplates, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<SMSTemplate>("smstemplate", "قالب‌های پیامک", "sms_templates", StandardPermissionProvider.ManageSMSTemplates, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<ScheduleTask>("scheduletask", "وظایف زمان‌بندی‌شده", "schedule_tasks", StandardPermissionProvider.ManageScheduleTasks, true, new[] { "Name" }, new[] { "Type", "Name" });
        RegisterGeneric<ReviewType>("reviewtype", "انواع دیدگاه", "review_types", StandardPermissionProvider.ManageSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<CheckoutAttribute>("checkoutattribute", "ویژگی‌های تسویه‌حساب", "checkout_attributes", StandardPermissionProvider.ManageAttributes, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<AddressAttribute>("addressattribute", "ویژگی‌های آدرس", "address_attributes", StandardPermissionProvider.ManageSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<CustomerAttribute>("customerattribute", "ویژگی‌های مشتری", "customer_attributes", StandardPermissionProvider.ManageSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<VendorAttribute>("vendorattribute", "ویژگی‌های فروشنده", "vendor_attributes", StandardPermissionProvider.ManageSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<ActivityLog>("activitylog", "گزارش فعالیت‌ها", "activity_logs", StandardPermissionProvider.ManageActivityLog, supportsImport: false);
        RegisterGeneric<ActivityLogType>("activitylogtype", "انواع گزارش فعالیت", "activity_log_types", StandardPermissionProvider.ManageActivityLog, true, new[] { "Name" }, new[] { "SystemKeyword", "Name" });
        RegisterGeneric<Log>("log", "گزارش خطاهای سیستم", "system_logs", StandardPermissionProvider.ManageSystemLog, supportsImport: false);
        RegisterGeneric<QueuedEmail>("queuedemail", "صف ایمیل‌ها", "queued_emails", StandardPermissionProvider.ManageMessageQueue, true);
        RegisterGeneric<QueuedSMS>("queuedsms", "صف پیامک‌ها", "queued_sms", StandardPermissionProvider.ManageMessageQueue, true);
        RegisterGeneric<RecurringPayment>("recurringpayment", "پرداخت‌های دوره‌ای", "recurring_payments", StandardPermissionProvider.ManageRecurringPayments, true);
        RegisterGeneric<Shipment>("shipment", "مرسوله‌ها", "shipments", StandardPermissionProvider.ManageOrders, true);
        RegisterGeneric<ProductTemplate>("producttemplate", "قالب‌های محصول", "product_templates", StandardPermissionProvider.ManageMaintenance, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<CategoryTemplate>("categorytemplate", "قالب‌های دسته‌بندی", "category_templates", StandardPermissionProvider.ManageMaintenance, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<ManufacturerTemplate>("manufacturertemplate", "قالب‌های برند", "manufacturer_templates", StandardPermissionProvider.ManageMaintenance, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<TopicTemplate>("topictemplate", "قالب‌های صفحات محتوا", "topic_templates", StandardPermissionProvider.ManageMaintenance, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<Setting>("setting", "تنظیمات سیستم", "settings", StandardPermissionProvider.ManageSettings, true, new[] { "Name" }, new[] { "Name" });
        RegisterGeneric<SearchTerm>("searchterm", "عبارات جستجو شده", "search_terms", StandardPermissionProvider.AccessAdminPanel, supportsImport: false);

        return map;
    }

    #endregion

    #region Specialized Handlers: Categories

    private async Task<byte[]> ExportCategoriesAsync(IList<int>? selectedIds)
    {
        var catRepo = _sp.GetRequiredService<IRepository<Category>>();
        var urlRepo = _sp.GetRequiredService<IRepository<UrlRecord>>();

        var allCats = (await catRepo.GetAllAsync(q => q.Where(c => !c.Deleted))).OrderBy(c => c.DisplayOrder).ThenBy(c => c.Id).ToList();
        var catsById = allCats.ToDictionary(c => c.Id, c => c.Name);
        var list = selectedIds != null && selectedIds.Count > 0 ? allCats.Where(c => selectedIds.Contains(c.Id)).ToList() : allCats;
        var ids = list.Select(c => c.Id).ToList();
        var slugs = ids.Count > 0
            ? (await urlRepo.GetAllAsync(q => q.Where(u => u.EntityName == "Category" && u.IsActive && u.LanguageId == 0 && ids.Contains(u.EntityId))))
                .GroupBy(u => u.EntityId).ToDictionary(g => g.Key, g => g.OrderByDescending(u => u.Id).First().Slug)
            : new Dictionary<int, string>();

        var headers = new[]
        {
            "شناسه", "نام دسته‌بندی", "توضیحات", "دسته والد", "شناسه دسته والد", "ترتیب نمایش",
            "منتشر شده", "نمایش در صفحه اصلی", "نمایش در منوی بالا", "تعداد در صفحه",
            "اجازه انتخاب تعداد در صفحه", "گزینه‌های تعداد در صفحه", "فیلتر بازه قیمت",
            "نامک سئو (Slug)", "عنوان متا", "کلمات کلیدی متا", "توضیحات متا", "تاریخ ایجاد"
        };

        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("دسته‌بندی‌ها");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];

            var row = 2;
            foreach (var c in list)
            {
                var col = 1;
                ws.Cells[row, col++].Value = c.Id;
                ws.Cells[row, col++].Value = c.Name;
                ws.Cells[row, col++].Value = c.Description;
                ws.Cells[row, col++].Value = c.ParentCategoryId > 0 && catsById.TryGetValue(c.ParentCategoryId, out var pn) ? pn : string.Empty;
                ws.Cells[row, col++].Value = c.ParentCategoryId;
                ws.Cells[row, col++].Value = c.DisplayOrder;
                ws.Cells[row, col++].Value = c.Published;
                ws.Cells[row, col++].Value = c.ShowOnHomepage;
                ws.Cells[row, col++].Value = c.IncludeInTopMenu;
                ws.Cells[row, col++].Value = c.PageSize;
                ws.Cells[row, col++].Value = c.AllowCustomersToSelectPageSize;
                ws.Cells[row, col++].Value = c.PageSizeOptions;
                ws.Cells[row, col++].Value = c.PriceRangeFiltering;
                ws.Cells[row, col++].Value = slugs.TryGetValue(c.Id, out var sl) ? sl : string.Empty;
                ws.Cells[row, col++].Value = c.MetaTitle;
                ws.Cells[row, col++].Value = c.MetaKeywords;
                ws.Cells[row, col++].Value = c.MetaDescription;
                ws.Cells[row, col++].Value = c.CreatedOnUtc;
                row++;
            }

            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportCategoriesAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "category", EntityTitle = "دسته‌بندی‌ها" };
        var catRepo = _sp.GetRequiredService<IRepository<Category>>();
        var urlRepo = _sp.GetRequiredService<IRepository<UrlRecord>>();

        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "CategoryId", "شناسه", "شناسه دسته‌بندی" }),
            ("Name", new[] { "Name", "نام", "نام دسته‌بندی", "عنوان" }),
            ("Description", new[] { "Description", "توضیحات" }),
            ("ParentCategoryName", new[] { "ParentCategory", "دسته والد", "دسته‌بندی والد" }),
            ("ParentCategoryId", new[] { "ParentCategoryId", "شناسه دسته والد" }),
            ("DisplayOrder", new[] { "DisplayOrder", "ترتیب نمایش" }),
            ("Published", new[] { "Published", "منتشر شده", "فعال" }),
            ("ShowOnHomepage", new[] { "ShowOnHomepage", "نمایش در صفحه اصلی" }),
            ("IncludeInTopMenu", new[] { "IncludeInTopMenu", "نمایش در منوی بالا" }),
            ("PageSize", new[] { "PageSize", "تعداد در صفحه" }),
            ("AllowCustomersToSelectPageSize", new[] { "AllowCustomersToSelectPageSize", "اجازه انتخاب تعداد در صفحه" }),
            ("PageSizeOptions", new[] { "PageSizeOptions", "گزینه‌های تعداد در صفحه" }),
            ("PriceRangeFiltering", new[] { "PriceRangeFiltering", "فیلتر بازه قیمت" }),
            ("SeName", new[] { "SeName", "Slug", "نامک سئو", "نامک سئو (Slug)" }),
            ("MetaTitle", new[] { "MetaTitle", "عنوان متا" }),
            ("MetaKeywords", new[] { "MetaKeywords", "کلمات کلیدی متا" }),
            ("MetaDescription", new[] { "MetaDescription", "توضیحات متا" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null)
        {
            report.Success = false;
            report.Message = "فایل اکسل خالی است یا هیچ برگه‌ای ندارد.";
            return report;
        }

        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0)
        {
            report.Success = false;
            report.Message = "هیچ ستون معتبری برای دسته‌بندی در سطر عنوان فایل یافت نشد.";
            return report;
        }

        var allCats = (await catRepo.GetAllAsync(q => q.Where(c => !c.Deleted))).ToList();

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var identifier = $"ردیف {r}";
            try
            {
                var rowErrors = new List<string>();
                Category? entity = null;

                var idRaw = ReadCell(ws, r, colMap, "Id");
                var nameRaw = ReadCell(ws, r, colMap, "Name");
                if (!string.IsNullOrWhiteSpace(nameRaw)) identifier = nameRaw;

                if (!string.IsNullOrWhiteSpace(idRaw))
                {
                    if (!ExcelStyleHelper.TryParseInt(idRaw, out var parsedId) || parsedId <= 0)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw, Reason = $"مقدار شناسه «{idRaw}» معتبر نیست." });
                        continue;
                    }
                    identifier = $"شناسه {parsedId}" + (string.IsNullOrWhiteSpace(nameRaw) ? "" : $" ({nameRaw})");
                    entity = allCats.FirstOrDefault(c => c.Id == parsedId);
                    if (entity == null)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"دسته‌بندی با شناسه {parsedId} یافت نشد." });
                        continue;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(nameRaw))
                {
                    var norm = ExcelStyleHelper.NormalizePersianText(nameRaw);
                    entity = allCats.FirstOrDefault(c => string.Equals(ExcelStyleHelper.NormalizePersianText(c.Name), norm, StringComparison.OrdinalIgnoreCase));
                }

                var isNew = entity == null;
                if (isNew)
                {
                    if (string.IsNullOrWhiteSpace(nameRaw))
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = "برای ایجاد دسته‌بندی جدید، ستون «نام دسته‌بندی» الزامی است." });
                        continue;
                    }
                    entity = new Category
                    {
                        Name = nameRaw.Trim(),
                        CategoryTemplateId = 1,
                        PageSize = 12,
                        AllowCustomersToSelectPageSize = true,
                        PageSizeOptions = "6, 12, 24",
                        Published = true,
                        CreatedOnUtc = DateTime.UtcNow,
                        UpdatedOnUtc = DateTime.UtcNow
                    };
                }

                if (colMap.ContainsKey("Name") && !string.IsNullOrWhiteSpace(nameRaw)) entity!.Name = nameRaw.Trim();
                if (colMap.ContainsKey("Description")) entity!.Description = ReadCell(ws, r, colMap, "Description") ?? string.Empty;
                if (colMap.ContainsKey("MetaTitle")) entity!.MetaTitle = ReadCell(ws, r, colMap, "MetaTitle") ?? string.Empty;
                if (colMap.ContainsKey("MetaKeywords")) entity!.MetaKeywords = ReadCell(ws, r, colMap, "MetaKeywords") ?? string.Empty;
                if (colMap.ContainsKey("MetaDescription")) entity!.MetaDescription = ReadCell(ws, r, colMap, "MetaDescription") ?? string.Empty;
                if (colMap.ContainsKey("PageSizeOptions")) entity!.PageSizeOptions = ReadCell(ws, r, colMap, "PageSizeOptions") ?? string.Empty;

                TryApplyInt(ws, r, colMap, "DisplayOrder", "ترتیب نمایش", v => entity!.DisplayOrder = v, rowErrors);
                TryApplyInt(ws, r, colMap, "PageSize", "تعداد در صفحه", v => entity!.PageSize = v, rowErrors);
                TryApplyBool(ws, r, colMap, "Published", "منتشر شده", v => entity!.Published = v, rowErrors);
                TryApplyBool(ws, r, colMap, "ShowOnHomepage", "نمایش در صفحه اصلی", v => entity!.ShowOnHomepage = v, rowErrors);
                TryApplyBool(ws, r, colMap, "IncludeInTopMenu", "نمایش در منوی بالا", v => entity!.IncludeInTopMenu = v, rowErrors);
                TryApplyBool(ws, r, colMap, "AllowCustomersToSelectPageSize", "اجازه انتخاب تعداد در صفحه", v => entity!.AllowCustomersToSelectPageSize = v, rowErrors);
                TryApplyBool(ws, r, colMap, "PriceRangeFiltering", "فیلتر بازه قیمت", v => entity!.PriceRangeFiltering = v, rowErrors);

                if (colMap.ContainsKey("ParentCategoryId"))
                {
                    var pIdRaw = ReadCell(ws, r, colMap, "ParentCategoryId");
                    if (!string.IsNullOrWhiteSpace(pIdRaw))
                    {
                        if (ExcelStyleHelper.TryParseInt(pIdRaw, out var pId) && pId >= 0)
                            entity!.ParentCategoryId = pId == entity.Id ? 0 : pId;
                        else
                            rowErrors.Add($"شناسه دسته والد «{pIdRaw}» نامعتبر است.");
                    }
                }
                else if (colMap.ContainsKey("ParentCategoryName"))
                {
                    var pName = ReadCell(ws, r, colMap, "ParentCategoryName");
                    if (string.IsNullOrWhiteSpace(pName))
                        entity!.ParentCategoryId = 0;
                    else
                    {
                        var normP = ExcelStyleHelper.NormalizePersianText(pName);
                        var parent = allCats.FirstOrDefault(c => string.Equals(ExcelStyleHelper.NormalizePersianText(c.Name), normP, StringComparison.OrdinalIgnoreCase));
                        if (parent != null && parent.Id != entity!.Id)
                            entity.ParentCategoryId = parent.Id;
                        else if (parent == null)
                            rowErrors.Add($"دسته والد «{pName}» در سیستم یافت نشد.");
                    }
                }

                if (rowErrors.Count > 0)
                {
                    report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = string.Join(" | ", rowErrors) });
                    continue;
                }

                entity!.UpdatedOnUtc = DateTime.UtcNow;
                if (isNew)
                {
                    await catRepo.InsertAsync(entity, publishEvent: false);
                    allCats.Add(entity);
                    report.CreatedCount++;
                }
                else
                {
                    await catRepo.UpdateAsync(entity, publishEvent: false);
                    report.UpdatedCount++;
                }

                if (colMap.ContainsKey("SeName"))
                {
                    var slug = (ReadCell(ws, r, colMap, "SeName") ?? string.Empty).Trim();
                    if (!string.IsNullOrWhiteSpace(slug))
                        await UpsertUrlRecordAsync(urlRepo, "Category", entity.Id, slug);
                }
            }
            catch (Exception ex)
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"خطا در ذخیره ردیف: {ex.InnerException?.Message ?? ex.Message}" });
            }
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Category>.Prefix);
        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<UrlRecord>.Prefix);
        FinalizeReport(report);
        return report;
    }

    #endregion

    #region Specialized Handlers: Manufacturers

    private async Task<byte[]> ExportManufacturersAsync(IList<int>? selectedIds)
    {
        var manRepo = _sp.GetRequiredService<IRepository<Manufacturer>>();
        var urlRepo = _sp.GetRequiredService<IRepository<UrlRecord>>();

        var list = (await manRepo.GetAllAsync(q =>
        {
            q = q.Where(m => !m.Deleted);
            if (selectedIds != null && selectedIds.Count > 0) q = q.Where(m => selectedIds.Contains(m.Id));
            return q.OrderBy(m => m.DisplayOrder).ThenBy(m => m.Id);
        })).ToList();

        var ids = list.Select(m => m.Id).ToList();
        var slugs = ids.Count > 0
            ? (await urlRepo.GetAllAsync(q => q.Where(u => u.EntityName == "Manufacturer" && u.IsActive && u.LanguageId == 0 && ids.Contains(u.EntityId))))
                .GroupBy(u => u.EntityId).ToDictionary(g => g.Key, g => g.OrderByDescending(u => u.Id).First().Slug)
            : new Dictionary<int, string>();

        var headers = new[]
        {
            "شناسه", "نام برند", "توضیحات", "ترتیب نمایش", "منتشر شده",
            "تعداد در صفحه", "اجازه انتخاب تعداد در صفحه", "گزینه‌های تعداد در صفحه",
            "فیلتر بازه قیمت", "نامک سئو (Slug)", "عنوان متا", "کلمات کلیدی متا", "توضیحات متا", "تاریخ ایجاد"
        };

        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("برندها");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];

            var row = 2;
            foreach (var m in list)
            {
                var col = 1;
                ws.Cells[row, col++].Value = m.Id;
                ws.Cells[row, col++].Value = m.Name;
                ws.Cells[row, col++].Value = m.Description;
                ws.Cells[row, col++].Value = m.DisplayOrder;
                ws.Cells[row, col++].Value = m.Published;
                ws.Cells[row, col++].Value = m.PageSize;
                ws.Cells[row, col++].Value = m.AllowCustomersToSelectPageSize;
                ws.Cells[row, col++].Value = m.PageSizeOptions;
                ws.Cells[row, col++].Value = m.PriceRangeFiltering;
                ws.Cells[row, col++].Value = slugs.TryGetValue(m.Id, out var sl) ? sl : string.Empty;
                ws.Cells[row, col++].Value = m.MetaTitle;
                ws.Cells[row, col++].Value = m.MetaKeywords;
                ws.Cells[row, col++].Value = m.MetaDescription;
                ws.Cells[row, col++].Value = m.CreatedOnUtc;
                row++;
            }

            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportManufacturersAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "manufacturer", EntityTitle = "برندها و تولیدکنندگان" };
        var manRepo = _sp.GetRequiredService<IRepository<Manufacturer>>();
        var urlRepo = _sp.GetRequiredService<IRepository<UrlRecord>>();

        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "ManufacturerId", "شناسه", "شناسه برند" }),
            ("Name", new[] { "Name", "نام", "نام برند", "تولیدکننده", "عنوان" }),
            ("Description", new[] { "Description", "توضیحات" }),
            ("DisplayOrder", new[] { "DisplayOrder", "ترتیب نمایش" }),
            ("Published", new[] { "Published", "منتشر شده", "فعال" }),
            ("PageSize", new[] { "PageSize", "تعداد در صفحه" }),
            ("AllowCustomersToSelectPageSize", new[] { "AllowCustomersToSelectPageSize", "اجازه انتخاب تعداد در صفحه" }),
            ("PageSizeOptions", new[] { "PageSizeOptions", "گزینه‌های تعداد در صفحه" }),
            ("PriceRangeFiltering", new[] { "PriceRangeFiltering", "فیلتر بازه قیمت" }),
            ("SeName", new[] { "SeName", "Slug", "نامک سئو", "نامک سئو (Slug)" }),
            ("MetaTitle", new[] { "MetaTitle", "عنوان متا" }),
            ("MetaKeywords", new[] { "MetaKeywords", "کلمات کلیدی متا" }),
            ("MetaDescription", new[] { "MetaDescription", "توضیحات متا" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null)
        {
            report.Success = false;
            report.Message = "فایل اکسل خالی است.";
            return report;
        }

        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0)
        {
            report.Success = false;
            report.Message = "هیچ ستون معتبری برای برند در فایل یافت نشد.";
            return report;
        }

        var allMans = (await manRepo.GetAllAsync(q => q.Where(m => !m.Deleted))).ToList();

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var identifier = $"ردیف {r}";
            try
            {
                var rowErrors = new List<string>();
                Manufacturer? entity = null;

                var idRaw = ReadCell(ws, r, colMap, "Id");
                var nameRaw = ReadCell(ws, r, colMap, "Name");
                if (!string.IsNullOrWhiteSpace(nameRaw)) identifier = nameRaw;

                if (!string.IsNullOrWhiteSpace(idRaw))
                {
                    if (!ExcelStyleHelper.TryParseInt(idRaw, out var parsedId) || parsedId <= 0)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw, Reason = $"شناسه «{idRaw}» نامعتبر است." });
                        continue;
                    }
                    identifier = $"شناسه {parsedId}" + (string.IsNullOrWhiteSpace(nameRaw) ? "" : $" ({nameRaw})");
                    entity = allMans.FirstOrDefault(m => m.Id == parsedId);
                    if (entity == null)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"برند با شناسه {parsedId} یافت نشد." });
                        continue;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(nameRaw))
                {
                    var norm = ExcelStyleHelper.NormalizePersianText(nameRaw);
                    entity = allMans.FirstOrDefault(m => string.Equals(ExcelStyleHelper.NormalizePersianText(m.Name), norm, StringComparison.OrdinalIgnoreCase));
                }

                var isNew = entity == null;
                if (isNew)
                {
                    if (string.IsNullOrWhiteSpace(nameRaw))
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = "برای ایجاد برند جدید، ستون «نام برند» الزامی است." });
                        continue;
                    }
                    entity = new Manufacturer
                    {
                        Name = nameRaw.Trim(),
                        ManufacturerTemplateId = 1,
                        PageSize = 12,
                        AllowCustomersToSelectPageSize = true,
                        PageSizeOptions = "6, 12, 24",
                        Published = true,
                        CreatedOnUtc = DateTime.UtcNow,
                        UpdatedOnUtc = DateTime.UtcNow
                    };
                }

                if (colMap.ContainsKey("Name") && !string.IsNullOrWhiteSpace(nameRaw)) entity!.Name = nameRaw.Trim();
                if (colMap.ContainsKey("Description")) entity!.Description = ReadCell(ws, r, colMap, "Description") ?? string.Empty;
                if (colMap.ContainsKey("MetaTitle")) entity!.MetaTitle = ReadCell(ws, r, colMap, "MetaTitle") ?? string.Empty;
                if (colMap.ContainsKey("MetaKeywords")) entity!.MetaKeywords = ReadCell(ws, r, colMap, "MetaKeywords") ?? string.Empty;
                if (colMap.ContainsKey("MetaDescription")) entity!.MetaDescription = ReadCell(ws, r, colMap, "MetaDescription") ?? string.Empty;
                if (colMap.ContainsKey("PageSizeOptions")) entity!.PageSizeOptions = ReadCell(ws, r, colMap, "PageSizeOptions") ?? string.Empty;

                TryApplyInt(ws, r, colMap, "DisplayOrder", "ترتیب نمایش", v => entity!.DisplayOrder = v, rowErrors);
                TryApplyInt(ws, r, colMap, "PageSize", "تعداد در صفحه", v => entity!.PageSize = v, rowErrors);
                TryApplyBool(ws, r, colMap, "Published", "منتشر شده", v => entity!.Published = v, rowErrors);
                TryApplyBool(ws, r, colMap, "AllowCustomersToSelectPageSize", "اجازه انتخاب تعداد در صفحه", v => entity!.AllowCustomersToSelectPageSize = v, rowErrors);
                TryApplyBool(ws, r, colMap, "PriceRangeFiltering", "فیلتر بازه قیمت", v => entity!.PriceRangeFiltering = v, rowErrors);

                if (rowErrors.Count > 0)
                {
                    report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = string.Join(" | ", rowErrors) });
                    continue;
                }

                entity!.UpdatedOnUtc = DateTime.UtcNow;
                if (isNew)
                {
                    await manRepo.InsertAsync(entity, publishEvent: false);
                    allMans.Add(entity);
                    report.CreatedCount++;
                }
                else
                {
                    await manRepo.UpdateAsync(entity, publishEvent: false);
                    report.UpdatedCount++;
                }

                if (colMap.ContainsKey("SeName"))
                {
                    var slug = (ReadCell(ws, r, colMap, "SeName") ?? string.Empty).Trim();
                    if (!string.IsNullOrWhiteSpace(slug))
                        await UpsertUrlRecordAsync(urlRepo, "Manufacturer", entity.Id, slug);
                }
            }
            catch (Exception ex)
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"خطا در ذخیره ردیف: {ex.InnerException?.Message ?? ex.Message}" });
            }
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Manufacturer>.Prefix);
        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<UrlRecord>.Prefix);
        FinalizeReport(report);
        return report;
    }

    #endregion

    #region Specialized Handlers: Orders

    private static string OrderStatusToPersian(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "در انتظار بررسی",
        OrderStatus.Processing => "در حال پردازش",
        OrderStatus.Complete => "تکمیل شده",
        OrderStatus.Cancelled => "لغو شده",
        _ => status.ToString()
    };

    private static bool TryParseOrderStatus(string raw, out OrderStatus status)
    {
        var norm = ExcelStyleHelper.NormalizePersianText(raw);
        if (ExcelStyleHelper.TryParseInt(norm, out var id) && Enum.IsDefined(typeof(OrderStatus), id))
        {
            status = (OrderStatus)id;
            return true;
        }
        if (Enum.TryParse<OrderStatus>(norm, true, out status)) return true;
        switch (norm)
        {
            case "در انتظار": case "در انتظار بررسی": case "معلق": status = OrderStatus.Pending; return true;
            case "در حال پردازش": case "پردازش": status = OrderStatus.Processing; return true;
            case "تکمیل شده": case "تکمیل‌شده": case "نهایی": status = OrderStatus.Complete; return true;
            case "لغو شده": case "لغوشده": case "کنسل": status = OrderStatus.Cancelled; return true;
            default: return false;
        }
    }

    private static string PaymentStatusToPersian(PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "در انتظار پرداخت",
        PaymentStatus.Authorized => "تایید شده",
        PaymentStatus.Paid => "پرداخت شده",
        PaymentStatus.PartiallyRefunded => "استرداد جزئی",
        PaymentStatus.Refunded => "مسترد شده",
        PaymentStatus.Voided => "باطل شده",
        _ => status.ToString()
    };

    private static bool TryParsePaymentStatus(string raw, out PaymentStatus status)
    {
        var norm = ExcelStyleHelper.NormalizePersianText(raw);
        if (ExcelStyleHelper.TryParseInt(norm, out var id) && Enum.IsDefined(typeof(PaymentStatus), id))
        {
            status = (PaymentStatus)id;
            return true;
        }
        if (Enum.TryParse<PaymentStatus>(norm, true, out status)) return true;
        switch (norm)
        {
            case "در انتظار پرداخت": case "در انتظار": status = PaymentStatus.Pending; return true;
            case "تایید شده": case "تأیید شده": status = PaymentStatus.Authorized; return true;
            case "پرداخت شده": case "پرداخت‌شده": status = PaymentStatus.Paid; return true;
            case "استرداد جزئی": status = PaymentStatus.PartiallyRefunded; return true;
            case "مسترد شده": case "برگشت خورده": status = PaymentStatus.Refunded; return true;
            case "باطل شده": status = PaymentStatus.Voided; return true;
            default: return false;
        }
    }

    private static string ShippingStatusToPersian(ShippingStatus status) => status switch
    {
        ShippingStatus.ShippingNotRequired => "نیاز به ارسال ندارد",
        ShippingStatus.NotYetShipped => "هنوز ارسال نشده",
        ShippingStatus.PartiallyShipped => "ارسال جزئی",
        ShippingStatus.Shipped => "ارسال شده",
        ShippingStatus.Delivered => "تحویل شده",
        _ => status.ToString()
    };

    private static bool TryParseShippingStatus(string raw, out ShippingStatus status)
    {
        var norm = ExcelStyleHelper.NormalizePersianText(raw);
        if (ExcelStyleHelper.TryParseInt(norm, out var id) && Enum.IsDefined(typeof(ShippingStatus), id))
        {
            status = (ShippingStatus)id;
            return true;
        }
        if (Enum.TryParse<ShippingStatus>(norm, true, out status)) return true;
        switch (norm)
        {
            case "نیاز به ارسال ندارد": status = ShippingStatus.ShippingNotRequired; return true;
            case "هنوز ارسال نشده": case "ارسال نشده": status = ShippingStatus.NotYetShipped; return true;
            case "ارسال جزئی": status = ShippingStatus.PartiallyShipped; return true;
            case "ارسال شده": case "ارسال‌شده": status = ShippingStatus.Shipped; return true;
            case "تحویل شده": case "تحویل‌شده": case "تحویل داده شده": status = ShippingStatus.Delivered; return true;
            default: return false;
        }
    }

    private async Task<byte[]> ExportOrdersAsync(IList<int>? selectedIds)
    {
        var orderRepo = _sp.GetRequiredService<IRepository<Order>>();
        var custRepo = _sp.GetRequiredService<IRepository<Customer>>();
        var addrRepo = _sp.GetRequiredService<IRepository<Address>>();

        var orders = (await orderRepo.GetAllAsync(q =>
        {
            q = q.Where(o => !o.Deleted);
            if (selectedIds != null && selectedIds.Count > 0) q = q.Where(o => selectedIds.Contains(o.Id));
            return q.OrderByDescending(o => o.Id);
        })).ToList();

        var custIds = orders.Select(o => o.CustomerId).Distinct().ToList();
        var addrIds = orders.SelectMany(o => new[] { o.BillingAddressId, o.ShippingAddressId ?? 0 }).Where(x => x > 0).Distinct().ToList();
        var custs = custIds.Count > 0 ? (await custRepo.GetAllAsync(q => q.Where(c => custIds.Contains(c.Id)))).ToDictionary(c => c.Id) : new Dictionary<int, Customer>();
        var addrs = addrIds.Count > 0 ? (await addrRepo.GetAllAsync(q => q.Where(a => addrIds.Contains(a.Id)))).ToDictionary(a => a.Id) : new Dictionary<int, Address>();

        var headers = new[]
        {
            "شناسه سفارش", "شماره سفارش", "وضعیت سفارش", "وضعیت پرداخت", "وضعیت ارسال",
            "نام خریدار", "ایمیل خریدار", "شماره تماس", "گیرنده مرسوله", "آدرس ارسال",
            "جمع کالاها (تومان)", "تخفیف سفارش (تومان)", "تخفیف باشگاه مشتریان (تومان)", "هزینه ارسال (تومان)",
            "مالیات (تومان)", "مبلغ کل (تومان)", "روش پرداخت", "کد پیگیری تراکنش", "روش ارسال",
            "فاکتور رسمی", "کانال ثبت", "تاریخ ثبت سفارش"
        };

        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("سفارشات");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];

            var row = 2;
            foreach (var o in orders)
            {
                custs.TryGetValue(o.CustomerId, out var cust);
                addrs.TryGetValue(o.BillingAddressId, out var bill);
                Address? ship = null;
                if (o.ShippingAddressId.HasValue) addrs.TryGetValue(o.ShippingAddressId.Value, out ship);
                var buyerName = bill != null && !string.IsNullOrWhiteSpace($"{bill.FirstName} {bill.LastName}".Trim())
                    ? $"{bill.FirstName} {bill.LastName}".Trim()
                    : cust != null ? $"{cust.Firstname} {cust.Lastname}".Trim() : string.Empty;
                var receiver = ship != null ? $"{ship.FirstName} {ship.LastName}".Trim() : buyerName;
                var shipAddr = ship ?? bill;

                var col = 1;
                ws.Cells[row, col++].Value = o.Id;
                ws.Cells[row, col++].Value = o.CustomOrderNumber;
                ws.Cells[row, col++].Value = OrderStatusToPersian(o.OrderStatus);
                ws.Cells[row, col++].Value = PaymentStatusToPersian(o.PaymentStatus);
                ws.Cells[row, col++].Value = ShippingStatusToPersian(o.ShippingStatus);
                ws.Cells[row, col++].Value = buyerName;
                ws.Cells[row, col++].Value = bill?.Email ?? cust?.Email ?? string.Empty;
                ws.Cells[row, col++].Value = bill?.PhoneNumber ?? cust?.Phone ?? string.Empty;
                ws.Cells[row, col++].Value = receiver;
                ws.Cells[row, col++].Value = shipAddr != null ? $"{shipAddr.City} - {shipAddr.Address1}".Trim(' ', '-') : string.Empty;
                ws.Cells[row, col++].Value = o.OrderSubtotalInclTax;
                ws.Cells[row, col++].Value = o.OrderDiscount;
                ws.Cells[row, col++].Value = o.CustomerClubDiscount;
                ws.Cells[row, col++].Value = o.OrderShippingInclTax;
                ws.Cells[row, col++].Value = o.OrderTax;
                ws.Cells[row, col++].Value = o.OrderTotal;
                ws.Cells[row, col++].Value = o.PaymentMethodSystemName;
                ws.Cells[row, col++].Value = o.AuthorizationTransactionId;
                ws.Cells[row, col++].Value = o.ShippingMethod;
                ws.Cells[row, col++].Value = o.LegalInvoice ?? false;
                ws.Cells[row, col++].Value = o.Channel;
                ws.Cells[row, col++].Value = o.CreatedOnUtc;
                row++;
            }

            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportOrdersAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "order", EntityTitle = "سفارشات" };
        var orderRepo = _sp.GetRequiredService<IRepository<Order>>();

        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "OrderId", "شناسه", "شناسه سفارش" }),
            ("CustomOrderNumber", new[] { "CustomOrderNumber", "شماره سفارش" }),
            ("OrderStatus", new[] { "OrderStatus", "OrderStatusId", "وضعیت سفارش" }),
            ("PaymentStatus", new[] { "PaymentStatus", "PaymentStatusId", "وضعیت پرداخت" }),
            ("ShippingStatus", new[] { "ShippingStatus", "ShippingStatusId", "وضعیت ارسال" }),
            ("ShippingMethod", new[] { "ShippingMethod", "روش ارسال" }),
            ("LegalInvoice", new[] { "LegalInvoice", "فاکتور رسمی" }),
            ("Channel", new[] { "Channel", "کانال ثبت" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null)
        {
            report.Success = false;
            report.Message = "فایل اکسل خالی است.";
            return report;
        }

        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0)
        {
            report.Success = false;
            report.Message = "هیچ ستون قابل ویرایشی برای سفارش در فایل یافت نشد.";
            return report;
        }

        var allOrders = (await orderRepo.GetAllAsync(q => q.Where(o => !o.Deleted))).ToList();

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var identifier = $"ردیف {r}";
            try
            {
                var idRaw = ReadCell(ws, r, colMap, "Id");
                var numRaw = ReadCell(ws, r, colMap, "CustomOrderNumber");
                Order? order = null;

                if (!string.IsNullOrWhiteSpace(idRaw))
                {
                    if (!ExcelStyleHelper.TryParseInt(idRaw, out var oid) || oid <= 0)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw, Reason = $"شناسه سفارش «{idRaw}» نامعتبر است." });
                        continue;
                    }
                    identifier = $"سفارش #{oid}";
                    order = allOrders.FirstOrDefault(o => o.Id == oid);
                }
                else if (!string.IsNullOrWhiteSpace(numRaw))
                {
                    identifier = $"شماره سفارش {numRaw}";
                    order = allOrders.FirstOrDefault(o => string.Equals(o.CustomOrderNumber, numRaw.Trim(), StringComparison.OrdinalIgnoreCase));
                }

                if (order == null)
                {
                    report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = "سفارش مورد نظر در دیتابیس یافت نشد (برای به‌روزرسانی سفارش، ستون «شناسه سفارش» یا «شماره سفارش» معتبر لازم است)." });
                    continue;
                }

                var rowErrors = new List<string>();
                if (colMap.ContainsKey("OrderStatus"))
                {
                    var raw = ReadCell(ws, r, colMap, "OrderStatus");
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        if (TryParseOrderStatus(raw, out var st)) order.OrderStatus = st;
                        else rowErrors.Add($"وضعیت سفارش «{raw}» نامعتبر است (مقادیر مجاز: در انتظار بررسی، در حال پردازش، تکمیل شده، لغو شده).");
                    }
                }
                if (colMap.ContainsKey("PaymentStatus"))
                {
                    var raw = ReadCell(ws, r, colMap, "PaymentStatus");
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        if (TryParsePaymentStatus(raw, out var st)) order.PaymentStatus = st;
                        else rowErrors.Add($"وضعیت پرداخت «{raw}» نامعتبر است.");
                    }
                }
                if (colMap.ContainsKey("ShippingStatus"))
                {
                    var raw = ReadCell(ws, r, colMap, "ShippingStatus");
                    if (!string.IsNullOrWhiteSpace(raw))
                    {
                        if (TryParseShippingStatus(raw, out var st)) order.ShippingStatus = st;
                        else rowErrors.Add($"وضعیت ارسال «{raw}» نامعتبر است.");
                    }
                }

                if (colMap.ContainsKey("ShippingMethod"))
                    order.ShippingMethod = ReadCell(ws, r, colMap, "ShippingMethod") ?? string.Empty;
                if (colMap.ContainsKey("Channel"))
                    order.Channel = ReadCell(ws, r, colMap, "Channel") ?? string.Empty;

                TryApplyBool(ws, r, colMap, "LegalInvoice", "فاکتور رسمی", v => order.LegalInvoice = v, rowErrors);

                if (rowErrors.Count > 0)
                {
                    report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = string.Join(" | ", rowErrors) });
                    continue;
                }

                order.UpdatedOnUtc = DateTime.UtcNow;
                await orderRepo.UpdateAsync(order, publishEvent: false);
                report.UpdatedCount++;
            }
            catch (Exception ex)
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"خطا در ذخیره سفارش: {ex.InnerException?.Message ?? ex.Message}" });
            }
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Order>.Prefix);
        var activitySvc = _sp.GetService<Application.Logging.ICustomerActivityService>();
        if (activitySvc != null && report.UpdatedCount > 0)
            await activitySvc.InsertActivityAsync("EditOrder", $"به‌روزرسانی گروهی {report.UpdatedCount} سفارش از طریق اکسل");
        FinalizeReport(report);
        return report;
    }

    #endregion

    #region Specialized Handlers: Customers

    private async Task<byte[]> ExportCustomersAsync(IList<int>? selectedIds)
    {
        var custRepo = _sp.GetRequiredService<IRepository<Customer>>();
        var customers = (await custRepo.GetAllAsync(q =>
        {
            q = q.Where(c => !c.Deleted && !c.IsSystemAccount);
            if (selectedIds != null && selectedIds.Count > 0) q = q.Where(c => selectedIds.Contains(c.Id));
            return q.OrderByDescending(c => c.Id);
        })).ToList();

        var headers = new[]
        {
            "شناسه", "نام کاربری", "ایمیل", "نام", "نام خانوادگی", "شماره تماس",
            "کد ملی", "شرکت / سازمان", "شناسه ملی شرکت", "کد اقتصادی", "شماره ثبت",
            "شماره شبا", "خرید حقوقی پیش‌فرض", "شهر", "آدرس", "کد پستی",
            "معاف از مالیات", "فعال", "یادداشت ادمین", "تاریخ عضویت"
        };

        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("مشتریان");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];

            var row = 2;
            foreach (var c in customers)
            {
                var col = 1;
                ws.Cells[row, col++].Value = c.Id;
                ws.Cells[row, col++].Value = c.Username;
                ws.Cells[row, col++].Value = c.Email;
                ws.Cells[row, col++].Value = c.Firstname;
                ws.Cells[row, col++].Value = c.Lastname;
                ws.Cells[row, col++].Value = c.Phone ?? string.Empty;
                ws.Cells[row, col++].Value = c.NationalCode;
                ws.Cells[row, col++].Value = c.Company;
                ws.Cells[row, col++].Value = c.NationalId;
                ws.Cells[row, col++].Value = c.EconomicCode;
                ws.Cells[row, col++].Value = c.RegistrationNumber;
                ws.Cells[row, col++].Value = c.IBANNumber;
                ws.Cells[row, col++].Value = c.UseLegalInfo ?? false;
                ws.Cells[row, col++].Value = c.City ?? string.Empty;
                ws.Cells[row, col++].Value = c.StreetAddress ?? string.Empty;
                ws.Cells[row, col++].Value = c.ZipPostalCode ?? string.Empty;
                ws.Cells[row, col++].Value = c.IsTaxExempt;
                ws.Cells[row, col++].Value = c.Active;
                ws.Cells[row, col++].Value = c.AdminComment;
                ws.Cells[row, col++].Value = c.CreatedOnUtc;
                row++;
            }

            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportCustomersAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "customer", EntityTitle = "مشتریان" };
        var custRepo = _sp.GetRequiredService<IRepository<Customer>>();

        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "CustomerId", "شناسه", "شناسه مشتری" }),
            ("Username", new[] { "Username", "نام کاربری" }),
            ("Email", new[] { "Email", "ایمیل" }),
            ("Firstname", new[] { "Firstname", "FirstName", "نام" }),
            ("Lastname", new[] { "Lastname", "LastName", "نام خانوادگی" }),
            ("Phone", new[] { "Phone", "Mobile", "شماره تماس", "موبایل" }),
            ("NationalCode", new[] { "NationalCode", "کد ملی" }),
            ("Company", new[] { "Company", "شرکت", "شرکت / سازمان" }),
            ("NationalId", new[] { "NationalId", "شناسه ملی", "شناسه ملی شرکت" }),
            ("EconomicCode", new[] { "EconomicCode", "کد اقتصادی" }),
            ("RegistrationNumber", new[] { "RegistrationNumber", "شماره ثبت" }),
            ("IBANNumber", new[] { "IBANNumber", "شماره شبا", "شبا" }),
            ("UseLegalInfo", new[] { "UseLegalInfo", "خرید حقوقی پیش‌فرض" }),
            ("City", new[] { "City", "شهر" }),
            ("StreetAddress", new[] { "StreetAddress", "آدرس" }),
            ("ZipPostalCode", new[] { "ZipPostalCode", "کد پستی" }),
            ("IsTaxExempt", new[] { "IsTaxExempt", "معاف از مالیات" }),
            ("Active", new[] { "Active", "فعال" }),
            ("AdminComment", new[] { "AdminComment", "یادداشت ادمین" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null)
        {
            report.Success = false;
            report.Message = "فایل اکسل خالی است.";
            return report;
        }

        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0)
        {
            report.Success = false;
            report.Message = "هیچ ستون معتبری برای مشتری یافت نشد.";
            return report;
        }

        var allCustomers = (await custRepo.GetAllAsync(q => q.Where(c => !c.Deleted))).ToList();

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var identifier = $"ردیف {r}";
            try
            {
                var idRaw = ReadCell(ws, r, colMap, "Id");
                var emailRaw = (ReadCell(ws, r, colMap, "Email") ?? string.Empty).Trim();
                var userRaw = (ReadCell(ws, r, colMap, "Username") ?? string.Empty).Trim();
                Customer? entity = null;

                if (!string.IsNullOrWhiteSpace(idRaw))
                {
                    if (!ExcelStyleHelper.TryParseInt(idRaw, out var cid) || cid <= 0)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw, Reason = $"شناسه «{idRaw}» نامعتبر است." });
                        continue;
                    }
                    identifier = $"مشتری #{cid}";
                    entity = allCustomers.FirstOrDefault(c => c.Id == cid);
                    if (entity == null)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"مشتری با شناسه {cid} یافت نشد." });
                        continue;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(emailRaw))
                {
                    identifier = emailRaw;
                    entity = allCustomers.FirstOrDefault(c => string.Equals(c.Email, emailRaw, StringComparison.OrdinalIgnoreCase));
                }
                else if (!string.IsNullOrWhiteSpace(userRaw))
                {
                    identifier = userRaw;
                    entity = allCustomers.FirstOrDefault(c => string.Equals(c.Username, userRaw, StringComparison.OrdinalIgnoreCase));
                }

                var isNew = entity == null;
                if (isNew)
                {
                    if (string.IsNullOrWhiteSpace(emailRaw) && string.IsNullOrWhiteSpace(userRaw))
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = "برای ایجاد مشتری جدید، حداقل یکی از ستون‌های «ایمیل» یا «نام کاربری» الزامی است." });
                        continue;
                    }
                    entity = new Customer
                    {
                        CustomerGuid = Guid.NewGuid(),
                        Email = emailRaw,
                        Username = string.IsNullOrWhiteSpace(userRaw) ? emailRaw : userRaw,
                        Active = true,
                        CreatedOnUtc = DateTime.UtcNow,
                        LastActivityDateUtc = DateTime.UtcNow
                    };
                }

                var rowErrors = new List<string>();
                if (colMap.ContainsKey("Username") && !string.IsNullOrWhiteSpace(userRaw)) entity!.Username = userRaw;
                if (colMap.ContainsKey("Email") && !string.IsNullOrWhiteSpace(emailRaw)) entity!.Email = emailRaw;
                if (colMap.ContainsKey("Firstname")) entity!.Firstname = ReadCell(ws, r, colMap, "Firstname") ?? string.Empty;
                if (colMap.ContainsKey("Lastname")) entity!.Lastname = ReadCell(ws, r, colMap, "Lastname") ?? string.Empty;
                if (colMap.ContainsKey("Phone")) entity!.Phone = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "Phone") ?? string.Empty);
                if (colMap.ContainsKey("NationalCode")) entity!.NationalCode = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "NationalCode") ?? string.Empty);
                if (colMap.ContainsKey("Company")) entity!.Company = ReadCell(ws, r, colMap, "Company") ?? string.Empty;
                if (colMap.ContainsKey("NationalId")) entity!.NationalId = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "NationalId") ?? string.Empty);
                if (colMap.ContainsKey("EconomicCode")) entity!.EconomicCode = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "EconomicCode") ?? string.Empty);
                if (colMap.ContainsKey("RegistrationNumber")) entity!.RegistrationNumber = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "RegistrationNumber") ?? string.Empty);
                if (colMap.ContainsKey("IBANNumber")) entity!.IBANNumber = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "IBANNumber") ?? string.Empty);
                if (colMap.ContainsKey("City")) entity!.City = ReadCell(ws, r, colMap, "City") ?? string.Empty;
                if (colMap.ContainsKey("StreetAddress")) entity!.StreetAddress = ReadCell(ws, r, colMap, "StreetAddress") ?? string.Empty;
                if (colMap.ContainsKey("ZipPostalCode")) entity!.ZipPostalCode = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "ZipPostalCode") ?? string.Empty);
                if (colMap.ContainsKey("AdminComment")) entity!.AdminComment = ReadCell(ws, r, colMap, "AdminComment") ?? string.Empty;

                TryApplyBool(ws, r, colMap, "UseLegalInfo", "خرید حقوقی پیش‌فرض", v => entity!.UseLegalInfo = v, rowErrors);
                TryApplyBool(ws, r, colMap, "IsTaxExempt", "معاف از مالیات", v => entity!.IsTaxExempt = v, rowErrors);
                TryApplyBool(ws, r, colMap, "Active", "فعال", v => entity!.Active = v, rowErrors);

                if (rowErrors.Count > 0)
                {
                    report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = string.Join(" | ", rowErrors) });
                    continue;
                }

                entity!.UpdatedOnUtc = DateTime.UtcNow;
                if (isNew)
                {
                    await custRepo.InsertAsync(entity, publishEvent: false);
                    allCustomers.Add(entity);
                    report.CreatedCount++;
                }
                else
                {
                    await custRepo.UpdateAsync(entity, publishEvent: false);
                    report.UpdatedCount++;
                }
            }
            catch (Exception ex)
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"خطا در ذخیره مشتری: {ex.InnerException?.Message ?? ex.Message}" });
            }
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Customer>.Prefix);
        FinalizeReport(report);
        return report;
    }

    #endregion

    #region Specialized Handlers: Blog & Custom GenericAttribute Tables

    private async Task<byte[]> ExportBlogPostsAsync(IList<int>? selectedIds)
    {
        var repo = _sp.GetRequiredService<IRepository<Topic>>();
        var posts = (await repo.GetAllAsync(q => q))
            .Where(t => !string.IsNullOrWhiteSpace(t.SystemName) && t.SystemName.StartsWith("Blog-", StringComparison.OrdinalIgnoreCase))
            .Where(t => selectedIds == null || selectedIds.Count == 0 || selectedIds.Contains(t.Id))
            .OrderBy(t => t.DisplayOrder).ThenByDescending(t => t.Id)
            .ToList();

        var headers = new[] { "شناسه", "عنوان مقاله", "نامک (Slug)", "خلاصه", "برچسب‌ها", "عنوان متا", "متن مقاله", "ترتیب نمایش", "منتخب صفحه اصلی", "منتشر شده", "تاریخ ایجاد" };
        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("مطالب بلاگ");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
            var row = 2;
            foreach (var p in posts)
            {
                var slug = p.SystemName.Length > 5 ? p.SystemName[5..] : p.SystemName;
                var col = 1;
                ws.Cells[row, col++].Value = p.Id;
                ws.Cells[row, col++].Value = p.Title;
                ws.Cells[row, col++].Value = slug;
                ws.Cells[row, col++].Value = p.MetaDescription;
                ws.Cells[row, col++].Value = p.MetaKeywords;
                ws.Cells[row, col++].Value = p.MetaTitle;
                ws.Cells[row, col++].Value = p.Body;
                ws.Cells[row, col++].Value = p.DisplayOrder;
                ws.Cells[row, col++].Value = p.IncludeInSitemap;
                ws.Cells[row, col++].Value = p.Published;
                ws.Cells[row, col++].Value = p.CreatedOnUtc;
                row++;
            }
            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportBlogPostsAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "blog", EntityTitle = "مطالب بلاگ" };
        var repo = _sp.GetRequiredService<IRepository<Topic>>();
        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "شناسه" }),
            ("Title", new[] { "Title", "عنوان", "عنوان مقاله" }),
            ("Slug", new[] { "Slug", "SystemName", "نامک", "نامک (Slug)" }),
            ("Excerpt", new[] { "Excerpt", "MetaDescription", "خلاصه" }),
            ("Tags", new[] { "Tags", "MetaKeywords", "برچسب‌ها" }),
            ("MetaTitle", new[] { "MetaTitle", "عنوان متا" }),
            ("Body", new[] { "Body", "متن مقاله", "محتوا" }),
            ("DisplayOrder", new[] { "DisplayOrder", "ترتیب نمایش" }),
            ("Featured", new[] { "Featured", "IncludeInSitemap", "منتخب صفحه اصلی" }),
            ("Published", new[] { "Published", "منتشر شده" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null) { report.Success = false; report.Message = "فایل اکسل خالی است."; return report; }

        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0) { report.Success = false; report.Message = "هیچ ستون معتبری برای مطالب بلاگ یافت نشد."; return report; }

        var allTopics = (await repo.GetAllAsync(q => q)).ToList();
        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var identifier = $"ردیف {r}";
            try
            {
                var idRaw = ReadCell(ws, r, colMap, "Id");
                var titleRaw = ReadCell(ws, r, colMap, "Title");
                var slugRaw = (ReadCell(ws, r, colMap, "Slug") ?? string.Empty).Trim();
                Topic? topic = null;

                if (!string.IsNullOrWhiteSpace(idRaw))
                {
                    if (!ExcelStyleHelper.TryParseInt(idRaw, out var tid) || tid <= 0)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw, Reason = $"شناسه «{idRaw}» نامعتبر است." });
                        continue;
                    }
                    identifier = $"مقاله #{tid}";
                    topic = allTopics.FirstOrDefault(t => t.Id == tid);
                    if (topic == null)
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"مقاله‌ای با شناسه {tid} یافت نشد." });
                        continue;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(slugRaw))
                {
                    var sys = slugRaw.StartsWith("Blog-", StringComparison.OrdinalIgnoreCase) ? slugRaw : $"Blog-{slugRaw}";
                    identifier = slugRaw;
                    topic = allTopics.FirstOrDefault(t => string.Equals(t.SystemName, sys, StringComparison.OrdinalIgnoreCase));
                }

                var isNew = topic == null;
                if (isNew)
                {
                    if (string.IsNullOrWhiteSpace(titleRaw))
                    {
                        report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = "برای ایجاد مقاله جدید، ستون «عنوان مقاله» الزامی است." });
                        continue;
                    }
                    var cleanSlug = string.IsNullOrWhiteSpace(slugRaw) ? $"post-{DateTime.UtcNow:yyyyMMddHHmmss}-{r}" : slugRaw.Replace(" ", "-");
                    if (!cleanSlug.StartsWith("Blog-", StringComparison.OrdinalIgnoreCase)) cleanSlug = $"Blog-{cleanSlug}";
                    topic = new Topic
                    {
                        SystemName = cleanSlug,
                        Title = titleRaw.Trim(),
                        Body = string.Empty,
                        MetaTitle = titleRaw.Trim(),
                        MetaDescription = string.Empty,
                        MetaKeywords = string.Empty,
                        Password = string.Empty,
                        Published = true,
                        IncludeInSitemap = true,
                        AccessibleWhenStoreClosed = true,
                        TopicTemplateId = 1,
                        DisplayOrder = 1,
                        CreatedOnUtc = DateTime.UtcNow
                    };
                }

                var rowErrors = new List<string>();
                if (colMap.ContainsKey("Title") && !string.IsNullOrWhiteSpace(titleRaw)) topic!.Title = titleRaw.Trim();
                if (colMap.ContainsKey("Slug") && !string.IsNullOrWhiteSpace(slugRaw))
                    topic!.SystemName = slugRaw.StartsWith("Blog-", StringComparison.OrdinalIgnoreCase) ? slugRaw : $"Blog-{slugRaw}";
                if (colMap.ContainsKey("Excerpt")) topic!.MetaDescription = ReadCell(ws, r, colMap, "Excerpt") ?? string.Empty;
                if (colMap.ContainsKey("Tags")) topic!.MetaKeywords = ReadCell(ws, r, colMap, "Tags") ?? string.Empty;
                if (colMap.ContainsKey("MetaTitle")) topic!.MetaTitle = ReadCell(ws, r, colMap, "MetaTitle") ?? string.Empty;
                if (colMap.ContainsKey("Body")) topic!.Body = ReadCell(ws, r, colMap, "Body") ?? string.Empty;
                TryApplyInt(ws, r, colMap, "DisplayOrder", "ترتیب نمایش", v => topic!.DisplayOrder = v, rowErrors);
                TryApplyBool(ws, r, colMap, "Featured", "منتخب صفحه اصلی", v => topic!.IncludeInSitemap = v, rowErrors);
                TryApplyBool(ws, r, colMap, "Published", "منتشر شده", v => topic!.Published = v, rowErrors);

                if (rowErrors.Count > 0)
                {
                    report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = string.Join(" | ", rowErrors) });
                    continue;
                }

                topic!.UpdatedOnUtc = DateTime.UtcNow;
                if (isNew) { await repo.InsertAsync(topic, publishEvent: false); allTopics.Add(topic); report.CreatedCount++; }
                else { await repo.UpdateAsync(topic, publishEvent: false); report.UpdatedCount++; }
            }
            catch (Exception ex)
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"خطا در ذخیره مقاله: {ex.InnerException?.Message ?? ex.Message}" });
            }
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<Topic>.Prefix);
        FinalizeReport(report);
        return report;
    }

    private async Task<byte[]> ExportContactMessagesAsync(IList<int>? selectedIds)
    {
        var repo = _sp.GetRequiredService<IRepository<GenericAttribute>>();
        var attrs = (await repo.GetAllAsync(q => q.Where(a => a.KeyGroup == ContactMessageRecord.KeyGroup && a.Key == ContactMessageRecord.AttributeKey)))
            .OrderByDescending(a => a.Id).ToList();
        var items = attrs.Select(a => ContactMessageRecord.Deserialize(a.Value, a.Id)).Where(x => x != null).Cast<ContactMessageRecord>()
            .Where(x => selectedIds == null || selectedIds.Count == 0 || selectedIds.Contains(x.Id)).ToList();

        var headers = new[] { "شناسه", "کد پیگیری", "نام و نام خانوادگی", "شماره تماس", "ایمیل", "موضوع", "متن پیام", "وضعیت", "خوانده شده", "یادداشت ادمین", "تاریخ ثبت" };
        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("پیام‌های تماس با ما");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
            var row = 2;
            foreach (var m in items)
            {
                var col = 1;
                ws.Cells[row, col++].Value = m.Id;
                ws.Cells[row, col++].Value = m.TrackingCode;
                ws.Cells[row, col++].Value = m.FullName;
                ws.Cells[row, col++].Value = m.Phone;
                ws.Cells[row, col++].Value = m.Email;
                ws.Cells[row, col++].Value = m.Subject;
                ws.Cells[row, col++].Value = m.Message;
                ws.Cells[row, col++].Value = m.Status;
                ws.Cells[row, col++].Value = m.IsRead;
                ws.Cells[row, col++].Value = m.AdminNote;
                ws.Cells[row, col++].Value = m.CreatedOnUtc;
                row++;
            }
            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportContactMessagesAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "contactmessages", EntityTitle = "پیام‌های تماس با ما" };
        var repo = _sp.GetRequiredService<IRepository<GenericAttribute>>();
        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "شناسه" }),
            ("FullName", new[] { "FullName", "نام و نام خانوادگی" }),
            ("Phone", new[] { "Phone", "شماره تماس" }),
            ("Email", new[] { "Email", "ایمیل" }),
            ("Subject", new[] { "Subject", "موضوع" }),
            ("Message", new[] { "Message", "متن پیام" }),
            ("Status", new[] { "Status", "وضعیت" }),
            ("IsRead", new[] { "IsRead", "خوانده شده" }),
            ("AdminNote", new[] { "AdminNote", "یادداشت ادمین" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null) { report.Success = false; report.Message = "فایل اکسل خالی است."; return report; }
        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0) { report.Success = false; report.Message = "هیچ ستون معتبری یافت نشد."; return report; }

        var attrs = (await repo.GetAllAsync(q => q.Where(a => a.KeyGroup == ContactMessageRecord.KeyGroup && a.Key == ContactMessageRecord.AttributeKey))).ToDictionary(a => a.Id);

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var idRaw = ReadCell(ws, r, colMap, "Id");
            if (!ExcelStyleHelper.TryParseInt(idRaw, out var id) || !attrs.TryGetValue(id, out var attr))
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw ?? $"ردیف {r}", Reason = "پیام با این شناسه یافت نشد." });
                continue;
            }
            var rec = ContactMessageRecord.Deserialize(attr.Value, attr.Id);
            if (rec == null) { report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = $"شناسه {id}", Reason = "داده پیام نامعتبر است." }); continue; }
            var rowErrors = new List<string>();
            if (colMap.ContainsKey("FullName")) rec.FullName = ReadCell(ws, r, colMap, "FullName") ?? string.Empty;
            if (colMap.ContainsKey("Phone")) rec.Phone = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "Phone") ?? string.Empty);
            if (colMap.ContainsKey("Email")) rec.Email = ReadCell(ws, r, colMap, "Email") ?? string.Empty;
            if (colMap.ContainsKey("Subject")) rec.Subject = ReadCell(ws, r, colMap, "Subject") ?? string.Empty;
            if (colMap.ContainsKey("Message")) rec.Message = ReadCell(ws, r, colMap, "Message") ?? string.Empty;
            if (colMap.ContainsKey("Status")) rec.Status = (ReadCell(ws, r, colMap, "Status") ?? "new").Trim();
            if (colMap.ContainsKey("AdminNote")) rec.AdminNote = ReadCell(ws, r, colMap, "AdminNote") ?? string.Empty;
            TryApplyBool(ws, r, colMap, "IsRead", "خوانده شده", v => rec.IsRead = v, rowErrors);
            if (rowErrors.Count > 0) { report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = $"شناسه {id}", Reason = string.Join(" | ", rowErrors) }); continue; }
            rec.UpdatedOnUtc = DateTime.UtcNow;
            attr.Value = ContactMessageRecord.Serialize(rec);
            await repo.UpdateAsync(attr, publishEvent: false);
            report.UpdatedCount++;
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<GenericAttribute>.Prefix);
        FinalizeReport(report);
        return report;
    }

    private async Task<byte[]> ExportCorporateSalesAsync(IList<int>? selectedIds)
    {
        var repo = _sp.GetRequiredService<IRepository<GenericAttribute>>();
        var attrs = (await repo.GetAllAsync(q => q.Where(a => a.KeyGroup == CorporateSalesRequestRecord.KeyGroup && a.Key == CorporateSalesRequestRecord.AttributeKey)))
            .OrderByDescending(a => a.Id).ToList();
        var items = attrs.Select(a => CorporateSalesRequestRecord.Deserialize(a.Value, a.Id)).Where(x => x != null).Cast<CorporateSalesRequestRecord>()
            .Where(x => selectedIds == null || selectedIds.Count == 0 || selectedIds.Contains(x.Id)).ToList();

        var headers = new[] { "شناسه", "کد پیگیری", "نام سازمان / شرکت", "شماره تماس", "نوع فعالیت", "متن پیام", "وضعیت", "خوانده شده", "یادداشت ادمین", "تاریخ ثبت" };
        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("خرید سازمانی");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
            var row = 2;
            foreach (var m in items)
            {
                var col = 1;
                ws.Cells[row, col++].Value = m.Id;
                ws.Cells[row, col++].Value = m.TrackingCode;
                ws.Cells[row, col++].Value = m.OrganizationName;
                ws.Cells[row, col++].Value = m.Phone;
                ws.Cells[row, col++].Value = m.ActivityType;
                ws.Cells[row, col++].Value = m.Message;
                ws.Cells[row, col++].Value = m.Status;
                ws.Cells[row, col++].Value = m.IsRead;
                ws.Cells[row, col++].Value = m.AdminNote;
                ws.Cells[row, col++].Value = m.CreatedOnUtc;
                row++;
            }
            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportCorporateSalesAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "corporatesales", EntityTitle = "درخواست‌های خرید سازمانی" };
        var repo = _sp.GetRequiredService<IRepository<GenericAttribute>>();
        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "شناسه" }),
            ("OrganizationName", new[] { "OrganizationName", "نام سازمان / شرکت", "نام سازمان" }),
            ("Phone", new[] { "Phone", "شماره تماس" }),
            ("ActivityType", new[] { "ActivityType", "نوع فعالیت" }),
            ("Message", new[] { "Message", "متن پیام" }),
            ("Status", new[] { "Status", "وضعیت" }),
            ("IsRead", new[] { "IsRead", "خوانده شده" }),
            ("AdminNote", new[] { "AdminNote", "یادداشت ادمین" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null) { report.Success = false; report.Message = "فایل اکسل خالی است."; return report; }
        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0) { report.Success = false; report.Message = "هیچ ستون معتبری یافت نشد."; return report; }

        var attrs = (await repo.GetAllAsync(q => q.Where(a => a.KeyGroup == CorporateSalesRequestRecord.KeyGroup && a.Key == CorporateSalesRequestRecord.AttributeKey))).ToDictionary(a => a.Id);

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var idRaw = ReadCell(ws, r, colMap, "Id");
            if (!ExcelStyleHelper.TryParseInt(idRaw, out var id) || !attrs.TryGetValue(id, out var attr))
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw ?? $"ردیف {r}", Reason = "درخواست سازمانی با این شناسه یافت نشد." });
                continue;
            }
            var rec = CorporateSalesRequestRecord.Deserialize(attr.Value, attr.Id);
            if (rec == null) { report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = $"شناسه {id}", Reason = "داده نامعتبر است." }); continue; }
            var rowErrors = new List<string>();
            if (colMap.ContainsKey("OrganizationName")) rec.OrganizationName = ReadCell(ws, r, colMap, "OrganizationName") ?? string.Empty;
            if (colMap.ContainsKey("Phone")) rec.Phone = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "Phone") ?? string.Empty);
            if (colMap.ContainsKey("ActivityType")) rec.ActivityType = ReadCell(ws, r, colMap, "ActivityType") ?? string.Empty;
            if (colMap.ContainsKey("Message")) rec.Message = ReadCell(ws, r, colMap, "Message") ?? string.Empty;
            if (colMap.ContainsKey("Status")) rec.Status = (ReadCell(ws, r, colMap, "Status") ?? "new").Trim();
            if (colMap.ContainsKey("AdminNote")) rec.AdminNote = ReadCell(ws, r, colMap, "AdminNote") ?? string.Empty;
            TryApplyBool(ws, r, colMap, "IsRead", "خوانده شده", v => rec.IsRead = v, rowErrors);
            if (rowErrors.Count > 0) { report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = $"شناسه {id}", Reason = string.Join(" | ", rowErrors) }); continue; }
            rec.UpdatedOnUtc = DateTime.UtcNow;
            attr.Value = CorporateSalesRequestRecord.Serialize(rec);
            await repo.UpdateAsync(attr, publishEvent: false);
            report.UpdatedCount++;
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<GenericAttribute>.Prefix);
        FinalizeReport(report);
        return report;
    }

    private async Task<byte[]> ExportProductRequestsAsync(IList<int>? selectedIds)
    {
        var repo = _sp.GetRequiredService<IRepository<GenericAttribute>>();
        var attrs = (await repo.GetAllAsync(q => q.Where(a => a.KeyGroup == ProductRequestRecord.KeyGroup && a.Key == ProductRequestRecord.AttributeKey)))
            .OrderByDescending(a => a.Id).ToList();
        var items = attrs.Select(a => ProductRequestRecord.Deserialize(a.Value, a.Id)).Where(x => x != null).Cast<ProductRequestRecord>()
            .Where(x => selectedIds == null || selectedIds.Count == 0 || selectedIds.Contains(x.Id)).ToList();

        var headers = new[] { "شناسه", "کد پیگیری", "نام محصول", "لینک محصول", "شماره تماس", "ایمیل", "توضیحات", "وضعیت", "خوانده شده", "یادداشت ادمین", "تاریخ ثبت" };
        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("درخواست‌های محصول");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
            var row = 2;
            foreach (var m in items)
            {
                var col = 1;
                ws.Cells[row, col++].Value = m.Id;
                ws.Cells[row, col++].Value = m.TrackingCode;
                ws.Cells[row, col++].Value = m.ProductName;
                ws.Cells[row, col++].Value = m.ProductUrl;
                ws.Cells[row, col++].Value = m.Phone;
                ws.Cells[row, col++].Value = m.Email;
                ws.Cells[row, col++].Value = m.Description;
                ws.Cells[row, col++].Value = m.Status;
                ws.Cells[row, col++].Value = m.IsRead;
                ws.Cells[row, col++].Value = m.AdminNote;
                ws.Cells[row, col++].Value = m.CreatedOnUtc;
                row++;
            }
            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportProductRequestsAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "productrequests", EntityTitle = "درخواست‌های تأمین محصول" };
        var repo = _sp.GetRequiredService<IRepository<GenericAttribute>>();
        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "شناسه" }),
            ("ProductName", new[] { "ProductName", "نام محصول" }),
            ("ProductUrl", new[] { "ProductUrl", "لینک محصول" }),
            ("Phone", new[] { "Phone", "شماره تماس" }),
            ("Email", new[] { "Email", "ایمیل" }),
            ("Description", new[] { "Description", "توضیحات" }),
            ("Status", new[] { "Status", "وضعیت" }),
            ("IsRead", new[] { "IsRead", "خوانده شده" }),
            ("AdminNote", new[] { "AdminNote", "یادداشت ادمین" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null) { report.Success = false; report.Message = "فایل اکسل خالی است."; return report; }
        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0) { report.Success = false; report.Message = "هیچ ستون معتبری یافت نشد."; return report; }

        var attrs = (await repo.GetAllAsync(q => q.Where(a => a.KeyGroup == ProductRequestRecord.KeyGroup && a.Key == ProductRequestRecord.AttributeKey))).ToDictionary(a => a.Id);

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var idRaw = ReadCell(ws, r, colMap, "Id");
            if (!ExcelStyleHelper.TryParseInt(idRaw, out var id) || !attrs.TryGetValue(id, out var attr))
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw ?? $"ردیف {r}", Reason = "درخواست محصول با این شناسه یافت نشد." });
                continue;
            }
            var rec = ProductRequestRecord.Deserialize(attr.Value, attr.Id);
            if (rec == null) { report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = $"شناسه {id}", Reason = "داده نامعتبر است." }); continue; }
            var rowErrors = new List<string>();
            if (colMap.ContainsKey("ProductName")) rec.ProductName = ReadCell(ws, r, colMap, "ProductName") ?? string.Empty;
            if (colMap.ContainsKey("ProductUrl")) rec.ProductUrl = ReadCell(ws, r, colMap, "ProductUrl") ?? string.Empty;
            if (colMap.ContainsKey("Phone")) rec.Phone = ExcelStyleHelper.ToEnglishDigits(ReadCell(ws, r, colMap, "Phone") ?? string.Empty);
            if (colMap.ContainsKey("Email")) rec.Email = ReadCell(ws, r, colMap, "Email") ?? string.Empty;
            if (colMap.ContainsKey("Description")) rec.Description = ReadCell(ws, r, colMap, "Description") ?? string.Empty;
            if (colMap.ContainsKey("Status")) rec.Status = (ReadCell(ws, r, colMap, "Status") ?? "new").Trim();
            if (colMap.ContainsKey("AdminNote")) rec.AdminNote = ReadCell(ws, r, colMap, "AdminNote") ?? string.Empty;
            TryApplyBool(ws, r, colMap, "IsRead", "خوانده شده", v => rec.IsRead = v, rowErrors);
            if (rowErrors.Count > 0) { report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = $"شناسه {id}", Reason = string.Join(" | ", rowErrors) }); continue; }
            rec.UpdatedOnUtc = DateTime.UtcNow;
            attr.Value = ProductRequestRecord.Serialize(rec);
            await repo.UpdateAsync(attr, publishEvent: false);
            report.UpdatedCount++;
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<GenericAttribute>.Prefix);
        FinalizeReport(report);
        return report;
    }

    private async Task<byte[]> ExportProductFeedbackAsync(IList<int>? selectedIds)
    {
        var repo = _sp.GetRequiredService<IRepository<GenericAttribute>>();
        var attrs = (await repo.GetAllAsync(q => q.Where(a => a.KeyGroup == "ProductDissatisfaction")))
            .Where(a => selectedIds == null || selectedIds.Count == 0 || selectedIds.Contains(a.Id))
            .OrderByDescending(a => a.Id).ToList();

        var headers = new[] { "شناسه", "شناسه محصول", "نام محصول", "ارسال‌کننده", "دلیل نارضایتی", "بررسی شده", "یادداشت ادمین", "تاریخ ثبت" };
        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add("نارضایتی محصولات");
            for (var c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
            var row = 2;
            foreach (var a in attrs)
            {
                string title = string.Empty, author = "کاربر دای‌تک", reason = a.Value ?? string.Empty, note = string.Empty;
                var reviewed = false;
                try
                {
                    var obj = JObject.Parse(a.Value ?? "{}");
                    title = obj.Value<string>("productTitle") ?? string.Empty;
                    author = obj.Value<string>("author") ?? author;
                    reason = obj.Value<string>("reason") ?? reason;
                    reviewed = obj.Value<bool?>("reviewed") ?? false;
                    note = obj.Value<string>("adminNote") ?? string.Empty;
                }
                catch { }
                var col = 1;
                ws.Cells[row, col++].Value = a.Id;
                ws.Cells[row, col++].Value = a.EntityId;
                ws.Cells[row, col++].Value = title;
                ws.Cells[row, col++].Value = author;
                ws.Cells[row, col++].Value = reason;
                ws.Cells[row, col++].Value = reviewed;
                ws.Cells[row, col++].Value = note;
                ws.Cells[row, col++].Value = a.CreatedOnUtc;
                row++;
            }
            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }
        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportProductFeedbackAsync(Stream excelStream)
    {
        var report = new ExcelImportReport { EntityKey = "productfeedback", EntityTitle = "گزارش‌های نارضایتی محصول" };
        var repo = _sp.GetRequiredService<IRepository<GenericAttribute>>();
        var columnDefs = new (string Key, string[] Aliases)[]
        {
            ("Id", new[] { "Id", "شناسه" }),
            ("Reviewed", new[] { "Reviewed", "بررسی شده" }),
            ("AdminNote", new[] { "AdminNote", "یادداشت ادمین" })
        };

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null) { report.Success = false; report.Message = "فایل اکسل خالی است."; return report; }
        var colMap = MapWorksheetColumns(ws, columnDefs, report);
        if (colMap.Count == 0) { report.Success = false; report.Message = "هیچ ستون معتبری یافت نشد."; return report; }

        var attrs = (await repo.GetAllAsync(q => q.Where(a => a.KeyGroup == "ProductDissatisfaction"))).ToDictionary(a => a.Id);

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var idRaw = ReadCell(ws, r, colMap, "Id");
            if (!ExcelStyleHelper.TryParseInt(idRaw, out var id) || !attrs.TryGetValue(id, out var attr))
            {
                report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw ?? $"ردیف {r}", Reason = "گزارش با این شناسه یافت نشد." });
                continue;
            }
            JObject obj;
            try { obj = JObject.Parse(attr.Value ?? "{}"); } catch { obj = new JObject { ["reason"] = attr.Value ?? string.Empty }; }
            var rowErrors = new List<string>();
            TryApplyBool(ws, r, colMap, "Reviewed", "بررسی شده", v => obj["reviewed"] = v, rowErrors);
            if (colMap.ContainsKey("AdminNote")) obj["adminNote"] = ReadCell(ws, r, colMap, "AdminNote") ?? string.Empty;
            if (rowErrors.Count > 0) { report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = $"شناسه {id}", Reason = string.Join(" | ", rowErrors) }); continue; }
            attr.Value = obj.ToString(Formatting.None);
            await repo.UpdateAsync(attr, publishEvent: false);
            report.UpdatedCount++;
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<GenericAttribute>.Prefix);
        FinalizeReport(report);
        return report;
    }

    #endregion

    #region Generic Reflection Engine (Covers ALL Remaining Admin Tables)

    private static readonly HashSet<string> ExcludedGenericProperties = new(StringComparer.OrdinalIgnoreCase)
    {
        "Deleted", "IsDeleted", "PictureId", "LandingPictureId", "LogoId", "PictureBannerId", "PictureRibonId",
        "CustomCustomerAttributesXML", "CustomValuesXml", "CheckoutAttributesXml", "Password", "PasswordSalt",
        "EncryptedPassword", "SecretKey"
    };

    private static readonly Dictionary<string, string> PersianPropertyLabels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Id"] = "شناسه",
        ["ParentId"] = "شناسه والد",
        ["Name"] = "نام",
        ["Title"] = "عنوان",
        ["SystemName"] = "نام سیستمی",
        ["SystemKeyword"] = "کلید سیستمی",
        ["Description"] = "توضیحات",
        ["Descriptions"] = "توضیحات",
        ["Body"] = "متن",
        ["Subject"] = "موضوع",
        ["Email"] = "ایمیل",
        ["Username"] = "نام کاربری",
        ["Phone"] = "شماره تماس",
        ["PhoneNumber"] = "شماره تماس",
        ["Mobile"] = "موبایل",
        ["Active"] = "فعال",
        ["IsActive"] = "فعال",
        ["Enabled"] = "فعال",
        ["Published"] = "منتشر شده",
        ["IsApproved"] = "تایید شده",
        ["DisplayOrder"] = "ترتیب نمایش",
        ["AdminComment"] = "یادداشت ادمین",
        ["Comment"] = "توضیحات",
        ["ReviewText"] = "متن دیدگاه",
        ["ReplyText"] = "پاسخ ادمین",
        ["Rating"] = "امتیاز",
        ["ProductId"] = "شناسه محصول",
        ["CustomerId"] = "شناسه مشتری",
        ["StoreId"] = "شناسه فروشگاه",
        ["LanguageId"] = "شناسه زبان",
        ["OrderId"] = "شناسه سفارش",
        ["CouponCode"] = "کد تخفیف",
        ["RequiresCouponCode"] = "نیاز به کد تخفیف",
        ["UsePercentage"] = "درصدی",
        ["DiscountPercentage"] = "درصد تخفیف",
        ["DiscountAmount"] = "مبلغ تخفیف",
        ["MaximumDiscountAmount"] = "سقف تخفیف",
        ["StartDateUtc"] = "تاریخ شروع",
        ["EndDateUtc"] = "تاریخ پایان",
        ["StartDate"] = "تاریخ شروع",
        ["EndDate"] = "تاریخ پایان",
        ["DiscountTypeId"] = "نوع تخفیف",
        ["DiscountLimitationId"] = "محدودیت تخفیف",
        ["LimitationTimes"] = "تعداد دفعات مجاز",
        ["IsCumulative"] = "قابل تجمیع",
        ["GiftCardCouponCode"] = "کد کارت هدیه",
        ["Amount"] = "مبلغ",
        ["IsGiftCardActivated"] = "فعال‌شده",
        ["RecipientName"] = "نام گیرنده",
        ["RecipientEmail"] = "ایمیل گیرنده",
        ["SenderName"] = "نام فرستنده",
        ["SenderEmail"] = "ایمیل فرستنده",
        ["Message"] = "پیام",
        ["CurrencyCode"] = "کد ارز",
        ["Rate"] = "نرخ تبدیل",
        ["DisplayLocale"] = "محلی‌سازی نمایش",
        ["CustomFormatting"] = "فرمت نمایش",
        ["RoundingTypeId"] = "نوع گرد کردن",
        ["Abbreviation"] = "اختصار",
        ["CountryId"] = "شناسه کشور",
        ["StateProvinceId"] = "شناسه استان",
        ["AddressId"] = "شناسه آدرس",
        ["FriendlyUrlName"] = "نامک اختصاصی",
        ["Slug"] = "نامک سئو",
        ["EntityId"] = "شناسه رکورد",
        ["EntityName"] = "نام موجودیت",
        ["OldUrl"] = "آدرس قدیم",
        ["NewUrl"] = "آدرس جدید",
        ["Value"] = "مقدار",
        ["ResourceName"] = "کلید ترجمه",
        ["ResourceValue"] = "مقدار ترجمه",
        ["Ratio"] = "ضریب",
        ["Host"] = "میزبان (Host)",
        ["Port"] = "پورت",
        ["EnableSsl"] = "SSL فعال",
        ["DisplayName"] = "نام نمایشی",
        ["Seconds"] = "بازه اجرا (ثانیه)",
        ["Type"] = "نوع سیستمی",
        ["StopOnError"] = "توقف در خطا",
        ["LastStartUtc"] = "آخرین شروع",
        ["LastEndUtc"] = "آخرین پایان",
        ["LastSuccessUtc"] = "آخرین موفقیت",
        ["TrackingNumber"] = "کد رهگیری مرسوله",
        ["TotalWeight"] = "وزن کل",
        ["ShippedDateUtc"] = "تاریخ ارسال",
        ["DeliveryDateUtc"] = "تاریخ تحویل",
        ["Price"] = "قیمت",
        ["Point"] = "امتیاز",
        ["MinPoint"] = "حداقل امتیاز",
        ["MaxPoint"] = "حداکثر امتیاز",
        ["DiscountPercent"] = "درصد تخفیف",
        ["MetaTitle"] = "عنوان متا",
        ["MetaKeywords"] = "کلمات کلیدی متا",
        ["MetaDescription"] = "توضیحات متا",
        ["ViewPath"] = "مسیر قالب",
        ["Url"] = "آدرس اینترنتی",
        ["Hosts"] = "دامنه‌ها",
        ["CompanyName"] = "نام شرکت",
        ["CompanyAddress"] = "آدرس شرکت",
        ["CompanyPhoneNumber"] = "تلفن شرکت",
        ["ShortMessage"] = "پیام کوتاه",
        ["FullMessage"] = "پیام کامل",
        ["IpAddress"] = "آدرس IP",
        ["PageUrl"] = "آدرس صفحه",
        ["ReferrerUrl"] = "آدرس ارجاع‌دهنده",
        ["Keyword"] = "عبارت جستجو",
        ["Count"] = "تعداد",
        ["To"] = "گیرنده",
        ["ToName"] = "نام گیرنده",
        ["From"] = "فرستنده",
        ["FromName"] = "نام فرستنده",
        ["SentTries"] = "تعداد تلاش",
        ["SentOnUtc"] = "تاریخ ارسال",
        ["IsFreeShipping"] = "ارسال رایگان",
        ["FreeShipping"] = "ارسال رایگان",
        ["TaxExempt"] = "معاف از مالیات",
        ["IsSystemRole"] = "نقش سیستمی",
        ["CreatedOnUtc"] = "تاریخ ایجاد",
        ["UpdatedOnUtc"] = "تاریخ ویرایش"
    };

    private static List<PropertyInfo> GetExportableProperties(Type entityType)
    {
        var allProps = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
            .ToList();

        var propNames = new HashSet<string>(allProps.Select(p => p.Name), StringComparer.OrdinalIgnoreCase);

        var selected = new List<PropertyInfo>();
        foreach (var p in allProps)
        {
            if (ExcludedGenericProperties.Contains(p.Name))
                continue;

            var uType = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;

            // Skip computed enum wrapper if entity already exposes `<Name>Id`
            if (uType.IsEnum && propNames.Contains(p.Name + "Id"))
                continue;

            if (IsSupportedScalarType(uType))
                selected.Add(p);
        }

        // Put Id first, CreatedOnUtc/UpdatedOnUtc last
        return selected
            .OrderBy(p => p.Name == "Id" ? 0 : (p.Name == "CreatedOnUtc" ? 2 : (p.Name == "UpdatedOnUtc" ? 3 : 1)))
            .ToList();
    }

    private static bool IsSupportedScalarType(Type t)
    {
        return t == typeof(string)
            || t == typeof(int)
            || t == typeof(long)
            || t == typeof(short)
            || t == typeof(byte)
            || t == typeof(decimal)
            || t == typeof(double)
            || t == typeof(float)
            || t == typeof(bool)
            || t == typeof(DateTime)
            || t == typeof(Guid)
            || t.IsEnum;
    }

    private static string GetPersianPropertyHeader(string propertyName)
    {
        return PersianPropertyLabels.TryGetValue(propertyName, out var label) ? label : propertyName;
    }

    private async Task<byte[]> ExportGenericEntityAsync<TEntity>(string sheetTitle, IList<int>? selectedIds)
        where TEntity : BaseEntity
    {
        var repo = _sp.GetRequiredService<IRepository<TEntity>>();
        var entities = (await repo.GetAllAsync(q =>
        {
            if (selectedIds != null && selectedIds.Count > 0)
                q = q.Where(e => selectedIds.Contains(e.Id));
            return q.OrderByDescending(e => e.Id);
        })).ToList();

        // Filter out soft-deleted items
        if (typeof(ISoftDeletedEntity).IsAssignableFrom(typeof(TEntity)))
            entities = entities.Where(e => !((ISoftDeletedEntity)e).Deleted).ToList();
        else
        {
            var isDeletedProp = typeof(TEntity).GetProperty("IsDeleted", BindingFlags.Public | BindingFlags.Instance);
            if (isDeletedProp != null && isDeletedProp.PropertyType == typeof(bool))
                entities = entities.Where(e => !(bool)(isDeletedProp.GetValue(e) ?? false)).ToList();
        }

        var props = GetExportableProperties(typeof(TEntity));

        using var stream = new MemoryStream();
        using (var xl = new ExcelPackage(stream))
        {
            var ws = xl.Workbook.Worksheets.Add(SanitizeSheetName(sheetTitle));
            for (var c = 0; c < props.Count; c++)
                ws.Cells[1, c + 1].Value = GetPersianPropertyHeader(props[c].Name);

            var row = 2;
            foreach (var entity in entities)
            {
                for (var c = 0; c < props.Count; c++)
                {
                    var prop = props[c];
                    var val = prop.GetValue(entity);
                    if (ShouldMaskSensitiveCell(entity, prop.Name))
                        ws.Cells[row, c + 1].Value = MaskedSecretPlaceholder;
                    else if (val is Guid g)
                        ws.Cells[row, c + 1].Value = g.ToString();
                    else if (val != null && val.GetType().IsEnum)
                        ws.Cells[row, c + 1].Value = val.ToString();
                    else if (val is string s)
                        ws.Cells[row, c + 1].Value = SanitizeExcelFormulaCell(s);
                    else
                        ws.Cells[row, c + 1].Value = val;
                }
                row++;
            }

            ExcelStyleHelper.ApplyPersianVazirmatnStyle(ws, hasHeader: true);
            xl.Save();
        }

        return stream.ToArray();
    }

    private async Task<ExcelImportReport> ImportGenericEntityAsync<TEntity>(
        string entityKey,
        string entityTitle,
        Stream excelStream,
        string[]? requiredForCreate,
        string[]? naturalLookupProps)
        where TEntity : BaseEntity, new()
    {
        var report = new ExcelImportReport { EntityKey = entityKey, EntityTitle = entityTitle };
        var repo = _sp.GetRequiredService<IRepository<TEntity>>();
        var props = GetExportableProperties(typeof(TEntity)).Where(p => p.CanWrite).ToList();

        var aliasToProp = new Dictionary<string, PropertyInfo>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in props)
        {
            aliasToProp[ExcelStyleHelper.NormalizeHeaderKey(p.Name)] = p;
            var persian = GetPersianPropertyHeader(p.Name);
            var normFa = ExcelStyleHelper.NormalizeHeaderKey(persian);
            if (!aliasToProp.ContainsKey(normFa))
                aliasToProp[normFa] = p;
        }
        // Extra common Id aliases
        var idProp = props.FirstOrDefault(p => p.Name == "Id");
        if (idProp != null)
        {
            aliasToProp[ExcelStyleHelper.NormalizeHeaderKey("شناسه")] = idProp;
            aliasToProp[ExcelStyleHelper.NormalizeHeaderKey("کد سیستمی")] = idProp;
        }

        using var xl = new ExcelPackage(excelStream);
        var ws = xl.Workbook.Worksheets.FirstOrDefault();
        if (ws?.Dimension == null)
        {
            report.Success = false;
            report.Message = "فایل اکسل خالی است یا هیچ برگه‌ای ندارد.";
            return report;
        }

        var colToProp = new Dictionary<int, (PropertyInfo Prop, string Header)>();
        var propNameToCol = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var c = 1; c <= ws.Dimension.End.Column; c++)
        {
            var rawHeader = ws.Cells[1, c].Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(rawHeader)) continue;
            var norm = ExcelStyleHelper.NormalizeHeaderKey(rawHeader);
            if (aliasToProp.TryGetValue(norm, out var prop) && !propNameToCol.ContainsKey(prop.Name))
            {
                colToProp[c] = (prop, rawHeader);
                propNameToCol[prop.Name] = c;
                report.MatchedColumns.Add(rawHeader);
            }
            else
            {
                report.IgnoredColumns.Add(rawHeader);
            }
        }

        if (colToProp.Count == 0)
        {
            report.Success = false;
            report.Message = $"هیچ ستون معتبری برای بخش «{entityTitle}» در سطر اول فایل یافت نشد.";
            return report;
        }

        var allEntities = (await repo.GetAllAsync(q => q)).ToList();
        var byId = allEntities.ToDictionary(e => e.Id);

        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            if (IsWorksheetRowEmpty(ws, r, ws.Dimension.End.Column)) continue;
            report.TotalRows++;
            var identifier = $"ردیف {r}";

            try
            {
                TEntity? entity = null;

                if (propNameToCol.TryGetValue("Id", out var idCol))
                {
                    var idRaw = ws.Cells[r, idCol].Text?.Trim();
                    if (!string.IsNullOrWhiteSpace(idRaw))
                    {
                        if (!ExcelStyleHelper.TryParseInt(idRaw, out var parsedId) || parsedId <= 0)
                        {
                            report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = idRaw, Reason = $"مقدار شناسه «{idRaw}» نامعتبر است." });
                            continue;
                        }
                        identifier = $"شناسه {parsedId}";
                        if (!byId.TryGetValue(parsedId, out entity))
                        {
                            report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = $"رکوردی با شناسه {parsedId} در جدول «{entityTitle}» یافت نشد." });
                            continue;
                        }
                    }
                }

                // Fallback lookup by natural key if Id was empty
                if (entity == null && naturalLookupProps != null)
                {
                    foreach (var lookupName in naturalLookupProps)
                    {
                        if (!propNameToCol.TryGetValue(lookupName, out var lCol)) continue;
                        var lVal = ws.Cells[r, lCol].Text?.Trim();
                        if (string.IsNullOrWhiteSpace(lVal)) continue;
                        identifier = lVal;
                        var lProp = typeof(TEntity).GetProperty(lookupName, BindingFlags.Public | BindingFlags.Instance);
                        if (lProp == null) continue;
                        var normVal = ExcelStyleHelper.NormalizePersianText(lVal);
                        entity = allEntities.FirstOrDefault(e =>
                            string.Equals(ExcelStyleHelper.NormalizePersianText(lProp.GetValue(e)?.ToString()), normVal, StringComparison.OrdinalIgnoreCase));
                        if (entity != null) break;
                    }
                }

                var isNew = entity == null;
                if (isNew)
                {
                    if (requiredForCreate != null && requiredForCreate.Length > 0)
                    {
                        var missing = new List<string>();
                        foreach (var req in requiredForCreate)
                        {
                            if (!propNameToCol.TryGetValue(req, out var reqCol) || string.IsNullOrWhiteSpace(ws.Cells[r, reqCol].Text))
                                missing.Add(GetPersianPropertyHeader(req));
                        }
                        if (missing.Count > 0)
                        {
                            report.Errors.Add(new ExcelImportRowError
                            {
                                RowNumber = r,
                                Identifier = identifier,
                                Reason = $"برای ایجاد رکورد جدید، ستون(های) الزامی تکمیل نشده‌اند: {string.Join("، ", missing)}"
                            });
                            continue;
                        }
                    }
                    entity = new TEntity { CreatedOnUtc = DateTime.UtcNow };
                    InitializeNonNullStrings(entity, props);
                }

                var rowErrors = new List<string>();
                foreach (var (colIdx, (prop, headerName)) in colToProp)
                {
                    if (prop.Name == "Id" || prop.Name == "CreatedOnUtc" || prop.Name == "UpdatedOnUtc")
                        continue;

                    var cellObj = ws.Cells[r, colIdx].Value;
                    var cellText = ws.Cells[r, colIdx].Text?.Trim();

                    // Never overwrite masked secrets on re-import
                    if (string.Equals(cellText, MaskedSecretPlaceholder, StringComparison.Ordinal))
                        continue;

                    if (!TryAssignPropertyValue(entity!, prop, cellObj, cellText, headerName, out var err))
                        rowErrors.Add(err!);
                }

                if (rowErrors.Count > 0)
                {
                    report.Errors.Add(new ExcelImportRowError { RowNumber = r, Identifier = identifier, Reason = string.Join(" | ", rowErrors) });
                    continue;
                }

                // Ensure no string property is null (PostgreSQL NOT NULL safety)
                EnsureNoNullStrings(entity!, props);
                entity!.UpdatedOnUtc = DateTime.UtcNow;

                if (isNew)
                {
                    await repo.InsertAsync(entity, publishEvent: false);
                    allEntities.Add(entity);
                    byId[entity.Id] = entity;
                    report.CreatedCount++;
                }
                else
                {
                    await repo.UpdateAsync(entity, publishEvent: false);
                    report.UpdatedCount++;
                }
            }
            catch (Exception ex)
            {
                report.Errors.Add(new ExcelImportRowError
                {
                    RowNumber = r,
                    Identifier = identifier,
                    Reason = $"خطا در ذخیره ردیف: {ex.InnerException?.Message ?? ex.Message}"
                });
            }
        }

        await _cacheManager.RemoveByPrefixAsync(SiteGeekEntityCacheDefaults<TEntity>.Prefix);
        FinalizeReport(report);
        return report;
    }

    private static bool TryAssignPropertyValue(
        object target,
        PropertyInfo prop,
        object? cellObj,
        string? cellText,
        string headerName,
        out string? error)
    {
        error = null;
        var pType = prop.PropertyType;
        var nullableType = Nullable.GetUnderlyingType(pType);
        var uType = nullableType ?? pType;
        var isNullable = nullableType != null;

        if (uType == typeof(string))
        {
            prop.SetValue(target, cellText ?? string.Empty);
            return true;
        }

        if (string.IsNullOrWhiteSpace(cellText))
        {
            if (isNullable) prop.SetValue(target, null);
            return true;
        }

        if (uType == typeof(bool))
        {
            if (ExcelStyleHelper.TryParseBool(cellObj ?? cellText, out var b)) { prop.SetValue(target, b); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» بولی معتبر (بله/خیر) نیست.";
            return false;
        }

        if (uType == typeof(int))
        {
            if (ExcelStyleHelper.TryParseInt(cellObj ?? cellText, out var i)) { prop.SetValue(target, i); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» عدد صحیح معتبر نیست.";
            return false;
        }

        if (uType == typeof(long))
        {
            if (ExcelStyleHelper.TryParseDecimal(cellObj ?? cellText, out var d)) { prop.SetValue(target, (long)Math.Round(d, 0)); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» عدد صحیح معتبر نیست.";
            return false;
        }

        if (uType == typeof(short))
        {
            if (ExcelStyleHelper.TryParseInt(cellObj ?? cellText, out var i) && i >= short.MinValue && i <= short.MaxValue) { prop.SetValue(target, (short)i); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» عدد معتبر نیست.";
            return false;
        }

        if (uType == typeof(byte))
        {
            if (ExcelStyleHelper.TryParseInt(cellObj ?? cellText, out var i) && i >= byte.MinValue && i <= byte.MaxValue) { prop.SetValue(target, (byte)i); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» عدد معتبر نیست.";
            return false;
        }

        if (uType == typeof(decimal))
        {
            if (ExcelStyleHelper.TryParseDecimal(cellObj ?? cellText, out var dec)) { prop.SetValue(target, dec); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» عدد اعشاری معتبر نیست.";
            return false;
        }

        if (uType == typeof(double))
        {
            if (ExcelStyleHelper.TryParseDecimal(cellObj ?? cellText, out var dec)) { prop.SetValue(target, (double)dec); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» عدد معتبر نیست.";
            return false;
        }

        if (uType == typeof(float))
        {
            if (ExcelStyleHelper.TryParseDecimal(cellObj ?? cellText, out var dec)) { prop.SetValue(target, (float)dec); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» عدد معتبر نیست.";
            return false;
        }

        if (uType == typeof(DateTime))
        {
            if (ExcelStyleHelper.TryParseDateTime(cellObj ?? cellText, out var dt)) { prop.SetValue(target, dt); return true; }
            error = $"ستون «{headerName}»: تاریخ «{cellText}» معتبر نیست (فرمت مجاز: 1404/10/02 یا میلادی).";
            return false;
        }

        if (uType == typeof(Guid))
        {
            if (Guid.TryParse(cellText, out var g)) { prop.SetValue(target, g); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» شناسه GUID معتبر نیست.";
            return false;
        }

        if (uType.IsEnum)
        {
            if (ExcelStyleHelper.TryParseInt(cellText, out var ev) && Enum.IsDefined(uType, ev)) { prop.SetValue(target, Enum.ToObject(uType, ev)); return true; }
            if (Enum.TryParse(uType, cellText, true, out var parsedEnum)) { prop.SetValue(target, parsedEnum); return true; }
            error = $"ستون «{headerName}»: مقدار «{cellText}» در مقادیر مجاز نیست.";
            return false;
        }

        return true;
    }

    private static void InitializeNonNullStrings(object target, IEnumerable<PropertyInfo> props)
    {
        foreach (var p in props)
        {
            if (p.PropertyType == typeof(string) && p.CanWrite && p.GetValue(target) == null)
                p.SetValue(target, string.Empty);
        }
    }

    private static void EnsureNoNullStrings(object target, IEnumerable<PropertyInfo> props)
    {
        foreach (var p in props)
        {
            if (p.PropertyType == typeof(string) && p.CanWrite && p.GetValue(target) == null)
                p.SetValue(target, string.Empty);
        }
    }

    #endregion

    #region Shared Helpers

    private static Dictionary<string, int> MapWorksheetColumns(
        ExcelWorksheet ws,
        (string Key, string[] Aliases)[] defs,
        ExcelImportReport report)
    {
        var aliasLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in defs)
        {
            aliasLookup[ExcelStyleHelper.NormalizeHeaderKey(def.Key)] = def.Key;
            foreach (var alias in def.Aliases)
                aliasLookup[ExcelStyleHelper.NormalizeHeaderKey(alias)] = def.Key;
        }

        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var c = 1; c <= ws.Dimension.End.Column; c++)
        {
            var header = ws.Cells[1, c].Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(header)) continue;
            var norm = ExcelStyleHelper.NormalizeHeaderKey(header);
            if (aliasLookup.TryGetValue(norm, out var key) && !map.ContainsKey(key))
            {
                map[key] = c;
                report.MatchedColumns.Add(header);
            }
            else
            {
                report.IgnoredColumns.Add(header);
            }
        }
        return map;
    }

    private static bool IsWorksheetRowEmpty(ExcelWorksheet ws, int row, int maxCol)
    {
        for (var c = 1; c <= maxCol; c++)
        {
            if (!string.IsNullOrWhiteSpace(ws.Cells[row, c].Text))
                return false;
        }
        return true;
    }

    private static string? ReadCell(ExcelWorksheet ws, int row, Dictionary<string, int> colMap, string key)
    {
        if (!colMap.TryGetValue(key, out var col)) return null;
        return ws.Cells[row, col].Text?.Trim();
    }

    private static void TryApplyInt(ExcelWorksheet ws, int row, Dictionary<string, int> colMap, string key, string label, Action<int> apply, List<string> errors)
    {
        if (!colMap.TryGetValue(key, out var col)) return;
        var text = ws.Cells[row, col].Text?.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;
        if (ExcelStyleHelper.TryParseInt(ws.Cells[row, col].Value ?? text, out var val)) apply(val);
        else errors.Add($"ستون «{label}»: مقدار «{text}» عدد صحیح معتبر نیست.");
    }

    private static void TryApplyDecimal(ExcelWorksheet ws, int row, Dictionary<string, int> colMap, string key, string label, Action<decimal> apply, List<string> errors, bool allowNegative = true)
    {
        if (!colMap.TryGetValue(key, out var col)) return;
        var text = ws.Cells[row, col].Text?.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;
        if (ExcelStyleHelper.TryParseDecimal(ws.Cells[row, col].Value ?? text, out var val))
        {
            if (!allowNegative && val < 0)
                errors.Add($"ستون «{label}»: مقدار منفی ({text}) مجاز نیست.");
            else
                apply(val);
        }
        else errors.Add($"ستون «{label}»: مقدار «{text}» عدد معتبر نیست.");
    }

    private static void TryApplyBool(ExcelWorksheet ws, int row, Dictionary<string, int> colMap, string key, string label, Action<bool> apply, List<string> errors)
    {
        if (!colMap.TryGetValue(key, out var col)) return;
        var text = ws.Cells[row, col].Text?.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;
        if (ExcelStyleHelper.TryParseBool(ws.Cells[row, col].Value ?? text, out var val)) apply(val);
        else errors.Add($"ستون «{label}»: مقدار «{text}» بولی معتبر (بله/خیر) نیست.");
    }

    private static async Task UpsertUrlRecordAsync(IRepository<UrlRecord> urlRepo, string entityName, int entityId, string slug)
    {
        var cleanSlug = slug.Trim().Trim('/').ToLowerInvariant().Replace(' ', '-');
        if (string.IsNullOrWhiteSpace(cleanSlug)) return;

        var existing = (await urlRepo.GetAllAsync(q =>
            q.Where(u => u.EntityName == entityName && u.EntityId == entityId && u.LanguageId == 0)))
            .OrderByDescending(u => u.Id).FirstOrDefault();

        if (existing != null)
        {
            existing.Slug = cleanSlug;
            existing.IsActive = true;
            await urlRepo.UpdateAsync(existing, publishEvent: false);
        }
        else
        {
            await urlRepo.InsertAsync(new UrlRecord
            {
                EntityId = entityId,
                EntityName = entityName,
                Slug = cleanSlug,
                IsActive = true,
                LanguageId = 0,
                CreatedOnUtc = DateTime.UtcNow
            }, publishEvent: false);
        }
    }

    private static void FinalizeReport(ExcelImportReport report)
    {
        report.Success = report.SuccessCount > 0 || report.ErrorCount == 0;
        report.Message = report.ErrorCount == 0
            ? $"عملیات با موفقیت انجام شد: {report.UpdatedCount} ردیف به‌روزرسانی و {report.CreatedCount} ردیف جدید ایجاد شد."
            : $"پردازش تکمیل شد: {report.SuccessCount} ردیف موفق ({report.UpdatedCount} به‌روزرسانی، {report.CreatedCount} ایجاد) و {report.ErrorCount} ردیف دارای خطا.";
    }

    private static string SanitizeSheetName(string name)
    {
        var invalid = new[] { '\\', '/', '*', '?', ':', '[', ']' };
        var cleaned = new string((name ?? "گزارش").Where(ch => !invalid.Contains(ch)).ToArray()).Trim();
        if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "گزارش";
        return cleaned.Length > 31 ? cleaned[..31] : cleaned;
    }

    private const string MaskedSecretPlaceholder = "••••••••";

    private static bool ShouldMaskSensitiveCell(object entity, string propertyName)
    {
        if (entity is EmailAccount && propertyName.Equals("Password", StringComparison.OrdinalIgnoreCase))
            return true;
        if (entity is SMSAccount && (propertyName.Equals("Token", StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals("Password", StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals("ApiKey", StringComparison.OrdinalIgnoreCase)
            || propertyName.Equals("ApiToken", StringComparison.OrdinalIgnoreCase)))
            return true;
        if (entity is Setting setting && propertyName.Equals("Value", StringComparison.OrdinalIgnoreCase))
        {
            var n = (setting.Name ?? string.Empty).ToLowerInvariant();
            if (n.Contains("password") || n.Contains("secret") || n.Contains("apikey") || n.Contains("api_key")
                || n.Contains("token") || n.Contains("privatekey") || n.Contains("neshan")
                || n.Contains("paymentmethods") || n.Contains("smsproviderconfig"))
                return true;
        }
        return false;
    }

    private static string SanitizeExcelFormulaCell(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        var first = value[0];
        if (first == '=' || first == '+' || first == '@' || first == '\t' || first == '\r')
            return "'" + value;
        if (first == '-' && !decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            return "'" + value;
        return value;
    }

    private static bool IsLikelyCodeOrPhoneHeader(string header)
    {
        var h = (header ?? string.Empty).ToLowerInvariant();
        return h.Contains("شناسه") || h.Contains("کد") || h.Contains("شماره") || h.Contains("موبایل") || h.Contains("تلفن")
            || h.Contains("sku") || h.Contains("id") || h.Contains("phone") || h.Contains("code") || h.Contains("تاریخ");
    }

    #endregion
}
