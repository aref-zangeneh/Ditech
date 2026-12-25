using Application.Authentication;
using Application.Catalog;
using Application.Catalog.Interfaces;
using Application.Directory;
using Application.Directory.Interfaces;
using Application.Media.Interfaces;
using Application.Messages;
using Application.Messages.Interfaces;
using Application.OneTimePassword;
using Framework.Factories;
using Framework.Interfaces;
using Framework.UI;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Helpers;
using Presentation.Areas.Admin.Services;
using Presentation.Factories;
using Presentation.Infrastructure.Installation;
using Presentation.Infrastructure.Media;
using SharedKernel.Infrastructure;
using CustomerModelFactory = Presentation.Areas.Admin.Factories.CustomerModelFactory;
using IAddressModelFactory = Presentation.Areas.Admin.Factories.IAddressModelFactory;
using ICustomerModelFactory = Presentation.Areas.Admin.Factories.ICustomerModelFactory;
using IGiftCardModelFactory = Presentation.Areas.Admin.Factories.IGiftCardModelFactory;
using IManufacturerModelFactory = Presentation.Areas.Admin.Factories.IManufacturerModelFactory;
using IOrderModelFactory = Presentation.Areas.Admin.Factories.IOrderModelFactory;
using IPaymentModelFactory = Presentation.Areas.Admin.Factories.IPaymentModelFactory;
using IProductModelFactory = Presentation.Areas.Admin.Factories.IProductModelFactory;
using IReturnRequestModelFactory = Presentation.Areas.Admin.Factories.IReturnRequestModelFactory;
using IShoppingCartModelFactory = Presentation.Areas.Admin.Factories.IShoppingCartModelFactory;
using IStateProvinceModelFactory = Presentation.Areas.Admin.Factories.IStateProvinceModelFactory;
using ITopicModelFactory = Presentation.Areas.Admin.Factories.ITopicModelFactory;
using IVendorModelFactory = Presentation.Areas.Admin.Factories.IVendorModelFactory;
using IWidgetModelFactory = Presentation.Areas.Admin.Factories.IWidgetModelFactory;
using ManufacturerModelFactory = Presentation.Areas.Admin.Factories.ManufacturerModelFactory;
using OrderModelFactory = Presentation.Areas.Admin.Factories.OrderModelFactory;
using PaymentModelFactory = Presentation.Areas.Admin.Factories.PaymentModelFactory;
using ProductModelFactory = Presentation.Areas.Admin.Factories.ProductModelFactory;
using ReturnRequestModelFactory = Presentation.Areas.Admin.Factories.ReturnRequestModelFactory;
using ShoppingCartModelFactory = Presentation.Areas.Admin.Factories.ShoppingCartModelFactory;
using StateProvinceModelFactory = Presentation.Areas.Admin.Factories.StateProvinceModelFactory;
using TopicModelFactory = Presentation.Areas.Admin.Factories.TopicModelFactory;
using VendorModelFactory = Presentation.Areas.Admin.Factories.VendorModelFactory;
using WidgetModelFactory = Presentation.Areas.Admin.Factories.WidgetModelFactory;

namespace Presentation.Infrastructure;

public class SiteGeekPresentationStartup : ISiteGeekStartup
{
    /// <summary>
    /// Add and configure any of the middleware
    /// </summary>
    /// <param name="services">Collection of service descriptors</param>
    /// <param name="configuration">Configuration of the application</param>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //installation localization service
        services.AddScoped<IInstallationLocalizationService, InstallationLocalizationService>();

        //common factories
        services.AddScoped<IAclSupportedModelFactory, AclSupportedModelFactory>();
        services.AddScoped<IDiscountSupportedModelFactory, DiscountSupportedModelFactory>();
        services.AddScoped<ILocalizedModelFactory, LocalizedModelFactory>();
        services.AddScoped<IStoreMappingSupportedModelFactory, StoreMappingSupportedModelFactory>();

        //admin factories
        services.AddScoped<IBaseAdminModelFactory, BaseAdminModelFactory>();
        services.AddScoped<IActivityLogModelFactory, ActivityLogModelFactory>();
        services.AddScoped<IAddressModelFactory, Presentation.Areas.Admin.Factories.AddressModelFactory>();
        services.AddScoped<IAddressAttributeModelFactory, AddressAttributeModelFactory>();
        services.AddScoped<IAffiliateModelFactory, AffiliateModelFactory>();
        services.AddScoped<IWorkflowSMSService, WorkflowSMSService>();
        services.AddScoped<IWalletHistoryModelFactory, WalletHistoryModelFactory>();

        services.AddScoped<ITinyMceHelper, TinyMceHelper>();

        services.AddScoped<ICampaignModelFactory, CampaignModelFactory>();
        services.AddScoped<ICategoryModelFactory, CategoryModelFactory>();
        services.AddScoped<ICheckoutAttributeModelFactory, CheckoutAttributeModelFactory>();
        services.AddScoped<IStateProvinceModelFactory, StateProvinceModelFactory>();
        services.AddScoped<ICurrencyModelFactory, CurrencyModelFactory>();
        services.AddScoped<ICustomerAttributeModelFactory, CustomerAttributeModelFactory>();
        services.AddScoped<ICustomerClubModelFactory, CustomerClubModelFactory>();
        services.AddScoped<ICustomerModelFactory, CustomerModelFactory>();
        services.AddScoped<ICustomerRoleModelFactory, CustomerRoleModelFactory>();
        services.AddScoped<IDiscountModelFactory, DiscountModelFactory>();
        services.AddScoped<IEmailAccountModelFactory, EmailAccountModelFactory>();
        services.AddScoped<IAttributeCategoryService, AttributeCategoryService>();
        services.AddScoped<ISMSAccountModelFactory, SMSAccountModelFactory>();
        services.AddScoped<IGuarantyModelFactory, Areas.Admin.Factories.GuarantyModelFactory>();
        services.AddScoped<IProductFestivalModelFactory, ProductFestivalModelFactory>();
        services.AddScoped<ISMSTemplateModelFactory, SMSTemplateModelFactory>();
        services.AddScoped<IExternalAuthenticationMethodModelFactory, ExternalAuthenticationMethodModelFactory>();
        services.AddScoped<IGiftCardModelFactory, Presentation.Areas.Admin.Factories.GiftCardModelFactory>();
        services.AddScoped<Presentation.Factories.IGiftCardModelFactory, Presentation.Factories.GiftCardModelFactory>();
        services.AddScoped<IHomeModelFactory, HomeModelFactory>();
        services.AddScoped<ILanguageModelFactory, LanguageModelFactory>();
        services.AddScoped<ILogModelFactory, LogModelFactory>();
        services.AddScoped<IManufacturerModelFactory, ManufacturerModelFactory>();
        services.AddScoped<IMeasureModelFactory, MeasureModelFactory>();
        services.AddScoped<IMessageTemplateModelFactory, MessageTemplateModelFactory>();
        services.AddScoped<IMultiFactorAuthenticationMethodModelFactory, MultiFactorAuthenticationMethodModelFactory>();
        services.AddScoped<INewsletterSubscriptionModelFactory, NewsletterSubscriptionModelFactory>();
        services.AddScoped<IOrderModelFactory, OrderModelFactory>();
        services.AddScoped<IPaymentModelFactory, PaymentModelFactory>();
        services.AddScoped<IProductModelFactory, ProductModelFactory>();
        services.AddScoped<IProductAttributeModelFactory, ProductAttributeModelFactory>();
        services.AddScoped<IOneTimePasswordAuthenticationService, OneTimePasswordAuthenticationService>();
        services.AddScoped<IZoneService, ZoneService>();
        services.AddScoped<ISMSSender, SMSSender>();
        services.AddScoped<IQueuedSMSService, QueuedSMSService>();
        services.AddScoped<IQueuedEmailService, QueuedEmailService>();
        services.AddScoped<IProductReviewModelFactory, ProductReviewModelFactory>();
        services.AddScoped<IReportModelFactory, ReportModelFactory>();
        services.AddScoped<IQueuedEmailModelFactory, QueuedEmailModelFactory>();
        services.AddScoped<IQueuedSMSModelFactory, QueuedSMSModelFactory>();
        services.AddScoped<IRecurringPaymentModelFactory, RecurringPaymentModelFactory>();
        services.AddScoped<IPageHeadBuilder, PageHeadBuilder>();
        services.AddScoped<IWidgetModelFactory, WidgetModelFactory>();
        services.AddScoped<Presentation.Factories.IWidgetModelFactory, Presentation.Factories.WidgetModelFactory>();
        services.AddScoped<IReturnRequestModelFactory, ReturnRequestModelFactory>();
        services.AddScoped<IReviewTypeModelFactory, ReviewTypeModelFactory>();
        services.AddScoped<IScheduleTaskModelFactory, ScheduleTaskModelFactory>();
        services.AddScoped<ISecurityModelFactory, SecurityModelFactory>();
        services.AddScoped<ISettingModelFactory, SettingModelFactory>();
        services.AddScoped<IRoxyFilemanService, DisabledRoxyFilemanService>();
        services.AddScoped<IShippingModelFactory, ShippingModelFactory>();
        services.AddScoped<IShoppingCartModelFactory, ShoppingCartModelFactory>();
        services.AddScoped<ISpecificationAttributeModelFactory, SpecificationAttributeModelFactory>();
        services.AddScoped<IStoreModelFactory, StoreModelFactory>();
        services.AddScoped<ITaxModelFactory, TaxModelFactory>();
        services.AddScoped<ITemplateModelFactory, TemplateModelFactory>();
        services.AddScoped<ITopicModelFactory, TopicModelFactory>();
        services.AddScoped<IUrlRedirectModelFactory, UrlRedirectModelFactory>();
        services.AddScoped<IVendorAttributeModelFactory, VendorAttributeModelFactory>();
        services.AddScoped<IVendorModelFactory, VendorModelFactory>();
        services.AddScoped<IWidgetModelFactory, WidgetModelFactory>();
        services.AddScoped<ICatalogModelFactory, CatalogModelFactory>();
        services.AddScoped<Presentation.Areas.Admin.Factories.ICommonModelFactory, Presentation.Areas.Admin.Factories.CommonModelFactory>();
        services.AddScoped<Presentation.Factories.ICommonModelFactory, Presentation.Factories.CommonModelFactory>();
        services.AddScoped<Presentation.Factories.IAddressModelFactory, Presentation.Factories.AddressModelFactory>();
        services.AddScoped<Presentation.Factories.ICustomerModelFactory, Presentation.Factories.CustomerModelFactory>();

        //universal admin Excel export/import service
        services.AddScoped<IAdminUniversalExcelService, AdminUniversalExcelService>();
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
    public int Order => 2100;
}
