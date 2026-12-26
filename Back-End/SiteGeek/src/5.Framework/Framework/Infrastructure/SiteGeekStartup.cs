using Application.Affiliates;
using Application.Authentication;
using Application.Authentication.External;
using Application.Authentication.Interfaces;
using Application.Authentication.MultiFactor;
using Application.Catalog;
using Application.Catalog.Interfaces;
using Application.Cms;
using Application.Common;
using Application.Common.Interfaces;
using Application.Configuration;
using Application.Customers;
using Application.Customers.Interfaces;
using Application.Directory;
using Application.Directory.Interfaces;
using Application.Discounts;
using Application.Discounts.Interfaces;
using Application.Events;
using Application.ExportImport;
using Application.Festivals;
using Application.Gdpr;
using Application.Guaranties;
using Application.Helpers;
using Application.Localization;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Media;
using Application.Media.Interfaces;
using Application.Messages;
using Application.Messages.Interfaces;
using Application.Orders;
using Application.Orders.Interfaces;
using Application.Payments;
using Application.Payments.Interfaces;
using Application.ScheduleTasks;
using Application.Security;
using Application.Seo;
using Application.Shipping;
using Application.Shipping.Providers;
using Application.StorePickupPoints;
using Application.Stores;
using Application.Tasks;
using Application.Tax;
using Application.Tax.Interfaces;
using Application.Themes;
using Application.Topics;
using Application.Vendors;
using Application.Vendors.Interfaces;
using Application.Wallet;
using Domain;
using Domain.Interfaces;
using Domain.Interfaces.Infrastructure;
using Framework.Factories;
using Framework.Installation;
using Framework.Menu;
using Framework.Mvc.Routing;
using Framework.Themes;
using Framework.UI;
using Infrastructure.Caching;
using Infrastructure.Helpers;
using Infrastructure.Infrastructure;
using Infrastructure.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using SharedKernel.Configuration;
using SharedKernel.Extensions.Events;
using SharedKernel.Infrastructure;
using SharedKernel.Settings;

namespace Framework.Infrastructure;

/// <summary>
/// Represents the registering services on application startup
/// </summary>
public partial class SiteGeekStartup : ISiteGeekStartup
{
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public virtual void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //file provider
        services.AddScoped<ISiteGeekFileProvider, SiteGeekFileProvider>();

        //web helper
        services.AddScoped<IWebHelper, WebHelper>();

        // TODO: Check the commented codes

        //user agent helper
        services.AddScoped<IUserAgentHelper, UserAgentHelper>();

        //static cache manager
        var appSettings = Singleton<AppSettings>.Instance;
        var distributedCacheConfig = appSettings.Get<DistributedCacheConfig>();
        services.AddTransient(typeof(IConcurrentCollection<>), typeof(ConcurrentTrie<>));

        services.AddSingleton<ICacheKeyManager, CacheKeyManager>();
        services.AddScoped<IShortTermCacheManager, PerRequestCacheManager>();

        if (distributedCacheConfig.Enabled)
        {
            switch (distributedCacheConfig.DistributedCacheType)
            {
                case DistributedCacheType.Memory:
                    //services.AddScoped<IStaticCacheManager, MemoryDistributedCacheManager>();
                    //services.AddScoped<ICacheKeyService, MemoryDistributedCacheManager>();
                    break;
                case DistributedCacheType.SqlServer:
                    //services.AddScoped<IStaticCacheManager, MsSqlServerCacheManager>();
                    //services.AddScoped<ICacheKeyService, MsSqlServerCacheManager>();
                    break;
                case DistributedCacheType.Redis:
                    //services.AddSingleton<IRedisConnectionWrapper, RedisConnectionWrapper>();
                    //services.AddScoped<IStaticCacheManager, RedisCacheManager>();
                    //services.AddScoped<ICacheKeyService, RedisCacheManager>();
                    break;
                case DistributedCacheType.RedisSynchronizedMemory:
                    //services.AddSingleton<IRedisConnectionWrapper, RedisConnectionWrapper>();
                    //services.AddSingleton<ISynchronizedMemoryCache, RedisSynchronizedMemoryCache>();
                    services.AddSingleton<IStaticCacheManager, SynchronizedMemoryCacheManager>();
                    services.AddScoped<ICacheKeyService, SynchronizedMemoryCacheManager>();
                    break;
            }

            services.AddSingleton<ILocker, DistributedCacheLocker>();
        }
        else
        {
            services.AddSingleton<ILocker, MemoryCacheLocker>();
            services.AddSingleton<IStaticCacheManager, MemoryCacheManager>();
            services.AddScoped<ICacheKeyService, MemoryCacheManager>();
        }

        //work context
        services.AddScoped<IWorkContext, WebWorkContext>();

        //store context
        services.AddScoped<IStoreContext, WebStoreContext>();

        ////services
        services.AddScoped<IBackInStockSubscriptionService, BackInStockSubscriptionService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICompareProductsService, CompareProductsService>();
        services.AddScoped<IRecentlyViewedProductsService, RecentlyViewedProductsService>();
        services.AddScoped<IManufacturerService, ManufacturerService>();
        services.AddScoped<IPriceFormatter, PriceFormatter>();
        services.AddScoped<IProductAttributeFormatter, ProductAttributeFormatter>();
        services.AddScoped<IProductAttributeParser, ProductAttributeParser>();
        services.AddScoped<IProductAttributeService, ProductAttributeService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISMSTemplateService, SMSTemplateService>();
        services.AddScoped<ICopyProductService, CopyProductService>();
        services.AddScoped<ISpecificationAttributeService, SpecificationAttributeService>();
        services.AddScoped<IProductTemplateService, ProductTemplateService>();
        services.AddScoped<ICategoryTemplateService, CategoryTemplateService>();
        services.AddScoped<IManufacturerTemplateService, ManufacturerTemplateService>();
        services.AddScoped<ITopicTemplateService, TopicTemplateService>();
        services.AddScoped<IProductTagService, ProductTagService>();
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<IAffiliateService, AffiliateService>();
        services.AddScoped<IVendorService, VendorService>();
        services.AddScoped<ISearchTermService, SearchTermService>();
        services.AddScoped<IGenericAttributeService, GenericAttributeService>();
        services.AddScoped<IMaintenanceService, MaintenanceService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ICustomerRegistrationService, CustomerRegistrationService>();
        services.AddScoped<ICustomerReportService, CustomerReportService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IAclService, AclService>();
        services.AddScoped<IPriceCalculationService, PriceCalculationService>();
        services.AddScoped<IGeoLookupService, GeoLookupService>();
        services.AddScoped<ICurrencyService, CurrencyService>();
        services.AddScoped<IMeasureService, MeasureService>();
        services.AddScoped<IStateProvinceService, StateProvinceService>();
        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<IStoreMappingService, StoreMappingService>();
        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<ILocalizationService, LocalizationService>();
        services.AddScoped<ILocalizedEntityService, LocalizedEntityService>();
        services.AddScoped<ILanguageService, LanguageService>();
        services.AddScoped<IDownloadService, DownloadService>();
        services.AddScoped<IMessageTemplateService, MessageTemplateService>();
        services.AddScoped<IQueuedEmailService, QueuedEmailService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ICampaignService, CampaignService>();
        services.AddScoped<IEmailAccountService, EmailAccountService>();
        services.AddScoped<IWorkflowMessageService, WorkflowMessageService>();
        services.AddScoped<IMessageTokenProvider, MessageTokenProvider>();
        services.AddScoped<ITokenizer, Tokenizer>();
        services.AddScoped<ISmtpBuilder, SmtpBuilder>();
        services.AddScoped<IEmailSender, EmailSender>();
        services.AddScoped<ICheckoutAttributeFormatter, CheckoutAttributeFormatter>();
        services.AddScoped<IAddressAttributeFormatter, AddressAttributeFormatter>();
        services.AddScoped<ICustomerAttributeFormatter, CustomerAttributeFormatter>();
        services.AddScoped<IAddressAttributeService, AddressAttributeService>();
        services.AddScoped<ICheckoutAttributeService, CheckoutAttributeService>();
        services.AddScoped<ICheckoutAttributeParser, CheckoutAttributeParser>();
        services.AddScoped<IAddressAttributeParser, AddressAttributeParser>();
        services.AddScoped<ICustomerAttributeParser, CustomerAttributeParser>();
        services.AddScoped<INewsLetterSubscriptionService, NewsLetterSubscriptionService>();
        services.AddScoped<ICustomerAttributeService, CustomerAttributeService>();
        services.AddScoped<IPaymentTransactionService, PaymentTransactionService>();
        services.AddScoped<IVendorAttributeFormatter, VendorAttributeFormatter>();
        services.AddScoped<IVendorAttributeParser, VendorAttributeParser>();
        services.AddScoped<IVendorAttributeService, VendorAttributeService>();
        services.AddScoped<IGuarantyService, GuarantyService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<IFestivalService, FestivalService>();
        services.AddScoped<IShippingByWeightByTotalService, ShippingByWeightByTotalService>();
        services.AddScoped<IGiftCardService, GiftCardService>();
        services.AddScoped<IStorePickupPointService, StorePickupPointService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderReportService, OrderReportService>();
        services.AddScoped<IOrderProcessingService, OrderProcessingService>();
        services.AddScoped<IOrderTotalCalculationService, OrderTotalCalculationService>();
        services.AddScoped<IReturnRequestService, ReturnRequestService>();
        services.AddScoped<IRewardPointService, RewardPointService>();
        services.AddScoped<IPickupPointProvider, PickupInStoreProvider>();
        services.AddScoped<IShoppingCartService, ShoppingCartService>();
        services.AddScoped<ICustomNumberFormatter, CustomNumberFormatter>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<IAuthenticationService, CookieAuthenticationService>();
        services.AddScoped<IUrlRecordService, UrlRecordService>();
        services.AddScoped<ISitemapGenerator, SitemapGenerator>();
        services.AddScoped<IShippingRateComputationMethod, FixedByWeightByTotalComputationMethod>();
        services.AddScoped<IShipmentService, ShipmentService>();
        services.AddScoped<IShippingService, ShippingService>();
        services.AddScoped<IDateRangeService, DateRangeService>();
        services.AddScoped<ITaxCategoryService, TaxCategoryService>();
        //services.AddScoped<ICheckVatService, CheckVatService>();
        services.AddScoped<ICustomerClubService, CustomerClubService>();
        services.AddScoped<ITaxService, TaxService>();
        services.AddScoped<ILogger, DefaultLogger>();
        services.AddScoped<ICustomerActivityService, CustomerActivityService>();
        services.AddScoped<IGdprService, GdprService>();
        services.AddScoped<ITopicService, TopicService>();
        services.AddScoped<IDateTimeHelper, DateTimeHelper>();
        services.AddScoped<ISiteGeekHtmlHelper, SiteGeekHtmlHelper>();
        services.AddScoped<IScheduleTaskService, ScheduleTaskService>();
        services.AddScoped<IExportManager, ExportManager>();
        services.AddScoped<IImportManager, ImportManager>();
        services.AddScoped<IPdfService, PdfService>();
        //services.AddScoped<IUploadService, UploadService>();
        services.AddScoped<IThemeProvider, ThemeProvider>();
        services.AddScoped<ISMSAccountService, SMSAccountService>();
        services.AddScoped<Application.Messages.Providers.ISmsProviderConfigService, Application.Messages.Providers.SmsProviderConfigService>();
        services.AddScoped<Application.Messages.Providers.ISmsGatewayProvider, Application.Messages.Providers.KavenegarSmsProvider>();
        services.AddScoped<Application.Messages.Providers.ISmsGatewayProvider, Application.Messages.Providers.SmsIrSmsProvider>();
        services.AddScoped<Application.Messages.Providers.ISmsGatewayProvider, Application.Messages.Providers.MelipayamakSmsProvider>();
        services.AddScoped<Application.Messages.Providers.ISmsGatewayDispatcher, Application.Messages.Providers.SmsGatewayDispatcher>();
        services.AddScoped<ISMSSender, SMSSender>();
        services.AddScoped<IThemeContext, ThemeContext>();
        services.AddScoped<IExternalAuthenticationService, ExternalAuthenticationService>();
        services.AddSingleton<IRoutePublisher, RoutePublisher>();
        services.AddScoped<IReviewTypeService, ReviewTypeService>();
        services.AddSingleton<IEventPublisher, EventPublisher>();
        services.AddScoped<ISettingService, SettingService>();
        //services.AddScoped<IBBCodeHelper, BBCodeHelper>();
        //services.AddScoped<IHtmlFormatter, HtmlFormatter>();
        services.AddScoped<IVideoService, VideoService>();
        services.AddScoped<ISiteGeekUrlHelper, SiteGeekUrlHelper>();
        services.AddScoped<IWidgetModelFactory, WidgetModelFactory>();
        services.AddScoped<IShippingProviderService, ShippingProviderService>();
        services.AddScoped<IPickupPointProviderService, PickupPointProviderService>();
        services.AddScoped<IPictureService, PictureService>();
        services.AddScoped<IWalletService, WalletService>();

        ////attribute services
        //services.AddScoped(typeof(IAttributeService<,>), typeof(AttributeService<,>));

        ////attribute parsers
        //services.AddScoped(typeof(IAttributeParser<,>), typeof(Services.Attributes.AttributeParser<,>));

        ////attribute formatter
        //services.AddScoped(typeof(IAttributeFormatter<,>), typeof(AttributeFormatter<,>));

        //plugin managers
        services.AddScoped<IMultiFactorAuthenticationService, MultiFactorAuthenticationService>();
        services.AddScoped<GoogleAuthenticatorService>();
        services.AddScoped<IGoogleAuthenticatorService, GoogleAuthenticatorService>();
        services.AddScoped<IWidgetService, WidgetService>();
        //services.AddScoped<IExchangeRatePluginManager, ExchangeRatePluginManager>();
        //services.AddScoped<IDiscountPluginManager, DiscountPluginManager>();
        //services.AddScoped<IPaymentPluginManager, PaymentPluginManager>();
        services.AddScoped<IPaymentMethodManager, PaymentMethodManager>();

        // Register payment processors
        services.AddScoped<CheckMoneyOrderPaymentProcessor>();
        services.AddScoped<ManualPaymentProcessor>();
        //services.AddScoped<IPickupPluginManager, PickupPluginManager>();
        //services.AddScoped<IShippingPluginManager, ShippingPluginManager>();
        //services.AddScoped<ITaxPluginManager, TaxPluginManager>();
        //services.AddScoped<ISearchPluginManager, SearchPluginManager>();

        services.AddScoped<Application.Discounts.Rules.PurchasedAllProductsDiscountRequirementRule>();
        services.AddScoped<Application.Discounts.Rules.HasOneProductDiscountRequirementRule>();
        services.AddScoped<Application.Discounts.Rules.HasAllProductsDiscountRequirementRule>();
        services.AddScoped<Application.Discounts.Rules.HadSpentAmountDiscountRequirementRule>();
        services.AddScoped<IDiscountRequirementRuleFactory, Application.Discounts.Rules.DiscountRequirementRuleFactory>();

        services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

        //register all settings
        var typeFinder = Singleton<ITypeFinder>.Instance;

        var settings = typeFinder.FindClassesOfType(typeof(ISettings), false).ToList();
        foreach (var setting in settings)
        {
            services.AddScoped(setting, serviceProvider =>
            {
                var storeId = DataSettingsManager.IsDatabaseInstalled()
                    ? serviceProvider.GetRequiredService<IStoreContext>().GetCurrentStore()?.Id ?? 0
                    : 0;

                return serviceProvider.GetRequiredService<ISettingService>().LoadSettingAsync(setting, storeId).Result;
            });
        }

        ////picture service
        //if (appSettings.Get<AzureBlobConfig>().Enabled)
        //    services.AddScoped<IPictureService, AzurePictureService>();
        //else
        //    services.AddScoped<IPictureService, PictureService>();

        ////roxy file manager
        //services.AddScoped<IRoxyFilemanService, RoxyFilemanService>();
        //services.AddScoped<IRoxyFilemanFileProvider, RoxyFilemanFileProvider>();

        ////installation service
        services.AddScoped<IInstallationService, InstallationService>();

        //slug route transformer
        if (DataSettingsManager.IsDatabaseInstalled())
            services.AddScoped<SlugRouteTransformer>();

        //installation service
        services.AddScoped<IInstallationService, InstallationService>();

        //schedule tasks
        //services.AddSingleton<ITaskScheduler, TaskScheduler>();
        //services.AddTransient<IScheduleTaskRunner, ScheduleTaskRunner>();

        //event consumers
        var consumers = typeFinder.FindClassesOfType(typeof(IConsumer<>)).ToList();
        foreach (var consumer in consumers)
            foreach (var findInterface in consumer.FindInterfaces((type, criteria) =>
                     {
                         var isMatch = type.IsGenericType && ((Type)criteria).IsAssignableFrom(type.GetGenericTypeDefinition());
                         return isMatch;
                     }, typeof(IConsumer<>)))
                services.AddScoped(findInterface, consumer);

        //admin menu
        services.AddScoped<IAdminMenu, AdminMenu>();

        //register the Lazy resolver for .Net IoC
        var useAutofac = appSettings.Get<CommonConfig>().UseAutofac;
        if (!useAutofac)
            services.AddScoped(typeof(Lazy<>), typeof(LazyInstance<>));
    }

    /// <summary>
    /// Configure the using of added middleware
    /// </summary>
    /// <param name="application">Builder for configuring an application's request pipeline</param>
    public void Configure(IApplicationBuilder application)
    {
    }

    /// <summary>
    /// Gets order of this startup configuration implementation
    /// </summary>
    public int Order => 2000;
}