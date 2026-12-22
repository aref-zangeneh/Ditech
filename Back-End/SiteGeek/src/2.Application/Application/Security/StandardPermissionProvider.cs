using Domain.Entities.Security;
using SharedKernel.Defaults;

namespace Application.Security;

/// <summary>
/// Standard permission provider
/// </summary>
public partial class StandardPermissionProvider : IPermissionProvider
{
    //admin area permissions
    public static readonly PermissionRecord AccessAdminPanel = new PermissionRecord { Name = "Access admin area", SystemName = "AccessAdminPanel", Category = "Standard" };
    public static readonly PermissionRecord AllowCustomerImpersonation = new PermissionRecord { Name = "Admin area. Allow Customer Impersonation", SystemName = "AllowCustomerImpersonation", Category = "Customers" };
    public static readonly PermissionRecord ManageProducts = new PermissionRecord { Name = "Admin area. Manage Products", SystemName = "ManageProducts", Category = "Catalog" };
    public static readonly PermissionRecord ManageCategories = new PermissionRecord { Name = "Admin area. Manage Categories", SystemName = "ManageCategories", Category = "Catalog" };
    public static readonly PermissionRecord ManageManufacturers = new PermissionRecord { Name = "Admin area. Manage Manufacturers", SystemName = "ManageManufacturers", Category = "Catalog" };
    public static readonly PermissionRecord ManageProductReviews = new PermissionRecord { Name = "Admin area. Manage Product Reviews", SystemName = "ManageProductReviews", Category = "Catalog" };
    public static readonly PermissionRecord ManageProductTags = new PermissionRecord { Name = "Admin area. Manage Product Tags", SystemName = "ManageProductTags", Category = "Catalog" };
    public static readonly PermissionRecord ManageAttributes = new PermissionRecord { Name = "Admin area. Manage Attributes", SystemName = "ManageAttributes", Category = "Catalog" };
    public static readonly PermissionRecord ManageCustomers = new PermissionRecord { Name = "Admin area. Manage Customers", SystemName = "ManageCustomers", Category = "Customers" };
    public static readonly PermissionRecord InsertToCustomerClub = new PermissionRecord { Name = "Admin area. Add CustomerClub", SystemName = "AddCustomerClub", Category = "CustomerClub" };
    public static readonly PermissionRecord DeleteCustomerClub = new PermissionRecord { Name = "Admin area. Delete CustomerClub", SystemName = "DeleteCustomerClub", Category = "CustomerClub" };
    public static readonly PermissionRecord ApproveCustomerClub = new PermissionRecord { Name = "Admin area. Approve CustomerClub", SystemName = "ApproveCustomerClub", Category = "CustomerClub" };
    public static readonly PermissionRecord ManageCustomerClubConfiguration = new PermissionRecord { Name = "Admin area. Manage CustomerClub Configuration", SystemName = "ManageCustomerClubConfiguration", Category = "CustomerClub" };
    public static readonly PermissionRecord ManageCustomerClub = new PermissionRecord { Name = "Admin area. Manage Customer Club", SystemName = "ManageCustomerClub", Category = "CustomerClub" };
    public static readonly PermissionRecord ManageWallet = new PermissionRecord { Name = "Admin area. Manage Wallet", SystemName = "ManageWallet", Category = "Customers" };
    public static readonly PermissionRecord ManageVendors = new PermissionRecord { Name = "Admin area. Manage Vendors", SystemName = "ManageVendors", Category = "Customers" };
    public static readonly PermissionRecord ManageCurrentCarts = new PermissionRecord { Name = "Admin area. Manage Current Carts", SystemName = "ManageCurrentCarts", Category = "Orders" };
    public static readonly PermissionRecord ManageOrders = new PermissionRecord { Name = "Admin area. Manage Orders", SystemName = "ManageOrders", Category = "Orders" };
    public static readonly PermissionRecord ManageRecurringPayments = new PermissionRecord { Name = "Admin area. Manage Recurring Payments", SystemName = "ManageRecurringPayments", Category = "Orders" };
    public static readonly PermissionRecord ManageGiftCards = new PermissionRecord { Name = "Admin area. Manage Gift Cards", SystemName = "ManageGiftCards", Category = "Orders" };
    public static readonly PermissionRecord ManageReturnRequests = new PermissionRecord { Name = "Admin area. Manage Return Requests", SystemName = "ManageReturnRequests", Category = "Orders" };
    public static readonly PermissionRecord OrderStateProvinceReport = new PermissionRecord { Name = "Admin area. Access order stateProvince report", SystemName = "OrderStateProvinceReport", Category = "Orders" };
    public static readonly PermissionRecord ManageAffiliates = new PermissionRecord { Name = "Admin area. Manage Affiliates", SystemName = "ManageAffiliates", Category = "Promo" };
    public static readonly PermissionRecord ManageCampaigns = new PermissionRecord { Name = "Admin area. Manage Campaigns", SystemName = "ManageCampaigns", Category = "Promo" };
    public static readonly PermissionRecord ManageFestivals = new PermissionRecord { Name = "Admin area. Manage Festivals", SystemName = "ManageFestivals", Category = "Festival" };
    public static readonly PermissionRecord ManageDiscounts = new PermissionRecord { Name = "Admin area. Manage Discounts", SystemName = "ManageDiscounts", Category = "Promo" };
    public static readonly PermissionRecord ManageNewsletterSubscribers = new PermissionRecord { Name = "Admin area. Manage Newsletter Subscribers", SystemName = "ManageNewsletterSubscribers", Category = "Promo" };
    public static readonly PermissionRecord ManagePolls = new PermissionRecord { Name = "Admin area. Manage Polls", SystemName = "ManagePolls", Category = "Content Management" };
    public static readonly PermissionRecord ManageNews = new PermissionRecord { Name = "Admin area. Manage News", SystemName = "ManageNews", Category = "Content Management" };
    public static readonly PermissionRecord ManageBlog = new PermissionRecord { Name = "Admin area. Manage Blog", SystemName = "ManageBlog", Category = "Content Management" };
    public static readonly PermissionRecord ManageWidgets = new PermissionRecord { Name = "Admin area. Manage Widgets", SystemName = "ManageWidgets", Category = "Content Management" };
    public static readonly PermissionRecord ManageTopics = new PermissionRecord { Name = "Admin area. Manage Topics", SystemName = "ManageTopics", Category = "Content Management" };
    public static readonly PermissionRecord ManageForums = new PermissionRecord { Name = "Admin area. Manage Forums", SystemName = "ManageForums", Category = "Content Management" };
    public static readonly PermissionRecord ManageMessageTemplates = new PermissionRecord { Name = "Admin area. Manage Message Templates", SystemName = "ManageMessageTemplates", Category = "Content Management" };
    public static readonly PermissionRecord ManageCountries = new PermissionRecord { Name = "Admin area. Manage Countries", SystemName = "ManageCountries", Category = "Configuration" };
    public static readonly PermissionRecord ManageLanguages = new PermissionRecord { Name = "Admin area. Manage Languages", SystemName = "ManageLanguages", Category = nameof(Configuration) };
    public static readonly PermissionRecord ManageSettings = new PermissionRecord { Name = "Admin area. Manage Settings", SystemName = "ManageSettings", Category = "Configuration" };
    public static readonly PermissionRecord ManageUrlRedirect = new PermissionRecord { Name = "UrlRedirects", SystemName = "ManageUrlRedirects", Category = "Configuration" };
    public static readonly PermissionRecord ManagePaymentMethods = new PermissionRecord { Name = "Admin area. Manage Payment Methods", SystemName = "ManagePaymentMethods", Category = "Configuration" };
    public static readonly PermissionRecord ManageExternalAuthenticationMethods = new PermissionRecord { Name = "Admin area. Manage External Authentication Methods", SystemName = "ManageExternalAuthenticationMethods", Category = "Configuration" };
    public static readonly PermissionRecord ManageMultifactorAuthenticationMethods = new PermissionRecord { Name = "Admin area. Manage Multi-factor Authentication Methods", SystemName = "ManageMultifactorAuthenticationMethods", Category = "Configuration" };
    public static readonly PermissionRecord ManageTaxSettings = new PermissionRecord { Name = "Admin area. Manage Tax Settings", SystemName = "ManageTaxSettings", Category = "Configuration" };
    public static readonly PermissionRecord ManageShippingSettings = new PermissionRecord { Name = "Admin area. Manage Shipping Settings", SystemName = "ManageShippingSettings", Category = "Configuration" };
    public static readonly PermissionRecord ManageCurrencies = new PermissionRecord { Name = "Admin area. Manage Currencies", SystemName = "ManageCurrencies", Category = "Configuration" };
    public static readonly PermissionRecord ManageActivityLog = new PermissionRecord { Name = "Admin area. Manage Activity Log", SystemName = "ManageActivityLog", Category = "Configuration" };
    public static readonly PermissionRecord ManageAcl = new PermissionRecord { Name = "Admin area. Manage ACL", SystemName = "ManageACL", Category = "Configuration" };
    public static readonly PermissionRecord ManageEmailAccounts = new PermissionRecord { Name = "Admin area. Manage Email Accounts", SystemName = "ManageEmailAccounts", Category = "Configuration" };
    public static readonly PermissionRecord ManageSMSAccounts = new PermissionRecord { Name = "Admin area. Manage SMS Accounts", SystemName = "ManageSMSAccounts", Category = "Configuration" };
    public static readonly PermissionRecord SendMarketingSMS = new PermissionRecord { Name = "Admin area. Send Marketing SMS", SystemName = "SendMarketingSMS", Category = "Configuration" };
    public static readonly PermissionRecord ManageSMSTemplates = new PermissionRecord { Name = "Admin area. Manage SMS Templates", SystemName = "ManageSMSTemplates", Category = "Configuration" };
    public static readonly PermissionRecord ManageStores = new PermissionRecord { Name = "Admin area. Manage Stores", SystemName = "ManageStores", Category = "Configuration" };
    public static readonly PermissionRecord ManagePlugins = new PermissionRecord { Name = "Admin area. Manage Plugins", SystemName = "ManagePlugins", Category = "Configuration" };
    public static readonly PermissionRecord ManageSystemLog = new PermissionRecord { Name = "Admin area. Manage System Log", SystemName = "ManageSystemLog", Category = "Configuration" };
    public static readonly PermissionRecord ManageMessageQueue = new PermissionRecord { Name = "Admin area. Manage Message Queue", SystemName = "ManageMessageQueue", Category = "Configuration" };
    public static readonly PermissionRecord ManageMaintenance = new PermissionRecord { Name = "Admin area. Manage Maintenance", SystemName = "ManageMaintenance", Category = "Configuration" };
    public static readonly PermissionRecord HtmlEditorManagePictures = new PermissionRecord { Name = "Admin area. HTML Editor. Manage pictures", SystemName = "HtmlEditor.ManagePictures", Category = "Configuration" };
    public static readonly PermissionRecord ManageGuaranties = new PermissionRecord { Name = "Admin area. Guaranty", SystemName = "ManageGuaranties", Category = nameof(Configuration) };
    public static readonly PermissionRecord ManageScheduleTasks = new PermissionRecord { Name = "Admin area. Manage Schedule Tasks", SystemName = "ManageScheduleTasks", Category = "Configuration" };

    //public store permissions
    public static readonly PermissionRecord DisplayPrices = new PermissionRecord { Name = "Public store. Display Prices", SystemName = "DisplayPrices", Category = "PublicStore" };
    public static readonly PermissionRecord EnableShoppingCart = new PermissionRecord { Name = "Public store. Enable shopping cart", SystemName = "EnableShoppingCart", Category = "PublicStore" };
    public static readonly PermissionRecord EnableWishlist = new PermissionRecord { Name = "Public store. Enable wishlist", SystemName = "EnableWishlist", Category = "PublicStore" };
    public static readonly PermissionRecord PublicStoreAllowNavigation = new PermissionRecord { Name = "Public store. Allow navigation", SystemName = "PublicStoreAllowNavigation", Category = "PublicStore" };
    public static readonly PermissionRecord AccessClosedStore = new PermissionRecord { Name = "Public store. Access a closed store", SystemName = "AccessClosedStore", Category = "PublicStore" };
    public static readonly PermissionRecord AccessProfiling = new PermissionRecord { Name = "Public store. Access MiniProfiler results", SystemName = "AccessProfiling", Category = "PublicStore" };

    //seller permissions
    public static readonly PermissionRecord SellerInsertToCustomerClub = new PermissionRecord { Name = "Seller. Add CustomerClub", SystemName = "SellerAddCustomerClub", Category = "CustomerClub" };
    public static readonly PermissionRecord SellerApproveCustomerClub = new PermissionRecord { Name = "Seller. Approve CustomerClub", SystemName = "SellerApproveCustomerClub", Category = "CustomerClub" };

    // plugins' different parts permissions
    public static readonly PermissionRecord JCarouselSetting = new PermissionRecord { Name = "Access JCarousel setting", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.JcarouselSetting", Category = "Plugin Configuration" };
    public static readonly PermissionRecord JCarouselCreate = new PermissionRecord { Name = "Access JCarousel create", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.JCarouselCreate", Category = "Plugin Configuration" };
    public static readonly PermissionRecord JCarouselUpdate = new PermissionRecord { Name = "Access JCarousel update", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.JCarouselUpdate", Category = "Plugin Configuration" };
    public static readonly PermissionRecord JCarouselDelete = new PermissionRecord { Name = "Access JCarousel delete", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.JCarouselDelete", Category = "Plugin Configuration" };
    public static readonly PermissionRecord MegaMenuSetting = new PermissionRecord { Name = "Access MegaMenu setting", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.MegaMenuSetting", Category = "Plugin Configuration" };
    public static readonly PermissionRecord MegaMenuCreate = new PermissionRecord { Name = "Access MegaMenu create", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.MegaMenuCreate", Category = "Plugin Configuration" };
    public static readonly PermissionRecord MegaMenuUpdate = new PermissionRecord { Name = "Access MegaMenu update", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.MegaMenuUpdate", Category = "Plugin Configuration" };
    public static readonly PermissionRecord MegaMenuDelete = new PermissionRecord { Name = "Access MegaMenu delete", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.MegaMenuDelete", Category = "Plugin Configuration" };
    public static readonly PermissionRecord SiteGeekSmartSEOSetting = new PermissionRecord { Name = "Access SiteGeekSmartSEO setting", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.SiteGeekSmartSEOSetting", Category = "Plugin Configuration" };
    public static readonly PermissionRecord SiteGeekSmartSEOCreate = new PermissionRecord { Name = "Access SiteGeekSmartSEO create", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.SiteGeekSmartSEOCreate", Category = "Plugin Configuration" };
    public static readonly PermissionRecord AnywhereSlidersCreate = new PermissionRecord { Name = "Access AnywhereSliders create", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.AnywhereSlidersCreate", Category = "Plugin Configuration" };
    public static readonly PermissionRecord AnywhereSlidersUpdate = new PermissionRecord { Name = "Access AnywhereSliders update", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.AnywhereSlidersUpdate", Category = "Plugin Configuration" };
    public static readonly PermissionRecord AnywhereSlidersDelete = new PermissionRecord { Name = "Access AnywhereSliders delete", SystemName = "ManageSevenSpikes.SiteGeek.Plugins.AnywhereSlidersDelete", Category = "Plugin Configuration" };

    // back in subscription
    public static readonly PermissionRecord ManageBackInSubscription = new PermissionRecord { Name = "CC. Manage Back In Subscription", SystemName = "ManageBackInSubscription", Category = "CustomerClub" };

    /// <summary>
    /// Get permissions
    /// </summary>
    /// <returns>Permissions</returns>
    public virtual IEnumerable<PermissionRecord> GetPermissions()
    {
        return new[]
        {
                AccessAdminPanel,
                AllowCustomerImpersonation,
                ManageProducts,
                ManageCategories,
                ManageManufacturers,
                ManageProductReviews,
                ManageProductTags,
                ManageAttributes,
                ManageCustomers,
                InsertToCustomerClub,
                ManageCustomerClubConfiguration,
                ApproveCustomerClub,
                ManageCustomerClub,
                ManageWallet,
                ManageVendors,
                ManageCurrentCarts,
                ManageOrders,
                ManageRecurringPayments,
                ManageGiftCards,
                ManageReturnRequests,
                OrderStateProvinceReport,
                ManageAffiliates,
                ManageCampaigns,
                ManageFestivals,
                ManageDiscounts,
                ManageNewsletterSubscribers,
                ManagePolls,
                ManageNews,
                ManageBlog,
                ManageWidgets,
                ManageTopics,
                ManageForums,
                ManageMessageTemplates,
                ManageCountries,
                ManageLanguages,
                ManageSettings,
                ManageUrlRedirect,
                ManagePaymentMethods,
                ManageExternalAuthenticationMethods,
                ManageMultifactorAuthenticationMethods,
                ManageTaxSettings,
                ManageShippingSettings,
                ManageCurrencies,
                ManageActivityLog,
                ManageAcl,
                ManageEmailAccounts,
                ManageSMSAccounts,
                SendMarketingSMS,
                ManageSMSTemplates,
                ManageStores,
                ManagePlugins,
                ManageSystemLog,
                ManageMessageQueue,
                ManageMaintenance,
                HtmlEditorManagePictures,
                ManageScheduleTasks,
                DisplayPrices,
                EnableShoppingCart,
                EnableWishlist,
                PublicStoreAllowNavigation,
                AccessClosedStore,
                AccessProfiling,
                ManageGuaranties,
                JCarouselSetting,
                JCarouselCreate,
                JCarouselUpdate,
                JCarouselDelete,
                MegaMenuSetting,
                MegaMenuCreate,
                MegaMenuUpdate,
                MegaMenuDelete,
                SiteGeekSmartSEOSetting,
                SiteGeekSmartSEOCreate,
                AnywhereSlidersCreate,
                AnywhereSlidersUpdate,
                AnywhereSlidersDelete,
                SellerInsertToCustomerClub,
                SellerApproveCustomerClub,
                ManageBackInSubscription,
                DeleteCustomerClub
            };
    }

    /// <summary>
    /// Get default permissions
    /// </summary>
    /// <returns>Permissions</returns>
    public virtual HashSet<(string systemRoleName, PermissionRecord[] permissions)> GetDefaultPermissions()
    {
        return new HashSet<(string, PermissionRecord[])>
            {
                (
                    SiteGeekCustomerDefaults.AdministratorsRoleName,
                    new[]
                    {
                        AccessAdminPanel,
                        AllowCustomerImpersonation,
                        ManageProducts,
                        ManageCategories,
                        ManageManufacturers,
                        ManageProductReviews,
                        ManageProductTags,
                        ManageAttributes,
                        ManageCustomers,
                        InsertToCustomerClub,
                        DeleteCustomerClub,
                        ApproveCustomerClub,
                        ManageCustomerClubConfiguration,
                        ManageCustomerClub,
                        ManageVendors,
                        ManageWallet,
                        ManageCurrentCarts,
                        ManageOrders,
                        ManageRecurringPayments,
                        ManageGiftCards,
                        ManageReturnRequests,
                        OrderStateProvinceReport,
                        ManageAffiliates,
                        ManageCampaigns,
                        ManageFestivals,
                        ManageDiscounts,
                        ManageNewsletterSubscribers,
                        ManagePolls,
                        ManageNews,
                        ManageBlog,
                        ManageWidgets,
                        ManageTopics,
                        ManageForums,
                        ManageMessageTemplates,
                        ManageCountries,
                        ManageLanguages,
                        ManageSettings,
                        ManageUrlRedirect,
                        ManagePaymentMethods,
                        ManageExternalAuthenticationMethods,
                        ManageMultifactorAuthenticationMethods,
                        ManageTaxSettings,
                        ManageShippingSettings,
                        ManageCurrencies,
                        ManageActivityLog,
                        ManageAcl,
                        ManageEmailAccounts,
                        ManageSMSAccounts,
                        SendMarketingSMS,
                        ManageSMSTemplates,
                        ManageStores,
                        ManagePlugins,
                        ManageSystemLog,
                        ManageMessageQueue,
                        ManageMaintenance,
                        HtmlEditorManagePictures,
                        ManageScheduleTasks,
                        DisplayPrices,
                        EnableShoppingCart,
                        EnableWishlist,
                        PublicStoreAllowNavigation,
                        AccessClosedStore,
                        AccessProfiling,
                        ManageGuaranties,
                        JCarouselSetting,
                        JCarouselCreate,
                        JCarouselUpdate,
                        JCarouselDelete,
                        MegaMenuSetting,
                        MegaMenuCreate,
                        MegaMenuUpdate,
                        MegaMenuDelete,
                        SiteGeekSmartSEOSetting,
                        SiteGeekSmartSEOCreate,
                        AnywhereSlidersCreate,
                        AnywhereSlidersUpdate,
                        AnywhereSlidersDelete,
                        SellerInsertToCustomerClub,
                        SellerApproveCustomerClub,
                        ManageBackInSubscription
                    }
                ),
                (
                    SiteGeekCustomerDefaults.ForumModeratorsRoleName,
                    new[]
                    {
                        DisplayPrices,
                        EnableShoppingCart,
                        EnableWishlist,
                        PublicStoreAllowNavigation
                    }
                ),
                (
                    SiteGeekCustomerDefaults.GuestsRoleName,
                    new[]
                    {
                        DisplayPrices,
                        EnableShoppingCart,
                        EnableWishlist,
                        PublicStoreAllowNavigation
                    }
                ),
                (
                    SiteGeekCustomerDefaults.RegisteredRoleName,
                    new[]
                    {
                        DisplayPrices,
                        EnableShoppingCart,
                        EnableWishlist,
                        PublicStoreAllowNavigation
                    }
                ),
                (
                    SiteGeekCustomerDefaults.VendorsRoleName,
                    new[]
                    {
                        AccessAdminPanel,
                        ManageProducts,
                        ManageProductReviews,
                        ManageOrders
                    }
                )
            };
    }
}
