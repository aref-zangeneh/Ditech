using Application.Localization.Interfaces;
using FluentMigrator;
using Persistence.Extensions;
using Persistence.Migrations.Enums;
using SharedKernel.Infrastructure;

namespace Persistence.Migrations.Installation;

[SiteGeekUpdateMigration("2025/09/21 21:06:00:2551771", "4.40", UpdateMigrationType.Localization)]
public class LocalizationMigration : MigrationBase
{
    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        //do not use DI, because it produces exception on the installation process
        var localizationService = EngineContext.Current.Resolve<ILocalizationService>();

        var (languageId, languages) = this.GetLanguageData();

        #region Delete Locales

        localizationService.DeleteLocaleResources(new List<string>
        {
            "Account.Fields.VatNumber.Status",
            "Account.Fields.VatNumberStatus",
            "Account.PasswordRecovery.OldPassword",
            "Account.PasswordRecovery.OldPassword.Required",
            "Account.Register.Unsuccessful",
            "Account.ShoppingCart",
            "ActivityLog.AddNewWidget",
            "ActivityLog.DeleteWidget",
            "ActivityLog.EditWidget",
            "Admin.Address.Fields.StateProvince.Required",
            "Admin.Catalog.AdditionalProductReviews.Fields.Description",
            "Admin.Catalog.Categories.Breadcrumb",
            "Admin.Catalog.Categories.Fields.CreatedOn",
            "Admin.Catalog.Categories.SwitchToListView",
            "Admin.Catalog.Manufacturers.Fields.CreatedOn",
            "Admin.Catalog.Products.ProductAttributes.Attributes.ValidationRules.ViewLink",
            "Admin.Catalog.Products.ProductAttributes.Attributes.Values.EditAttributeDetails",
            "Admin.Catalog.Products.SpecificationAttributes.NoAttributeOptions",
            "Admin.Catalog.Products.SpecificationAttributes.SelectOption",
            "Admin.Common.CancelChanges",
            "Admin.Common.Check",
            "Admin.Common.DeleteConfirmationParam",
            "Admin.Common.List",
            "Admin.Common.LoseUnsavedChanges",
            "Admin.Common.SaveChanges",
            "Admin.Configuration.Currencies.Localization",
            "Admin.Configuration.Currencies.Select",
            "Admin.Configuration.EmailAccounts.Fields.SendTestEmailTo.Button",
            "Admin.Configuration.PaymentMethods",
            "Admin.Configuration.PaymentMethodsAndRestrictions",
            "Admin.Configuration.Settings.CustomerUser.BlockTitle.DefaultFields",
            "Admin.Configuration.Settings.CustomerUser.BlockTitle.ExternalAuthentication",
            "Admin.Configuration.Settings.CustomerUser.BlockTitle.TimeZone",
            "Admin.Configuration.Settings.CustomerUser.CustomerSettings",
            "Admin.Configuration.Settings.Order.OrderSettings",
            "Admin.Configuration.Settings.ProductEditor.BlockTitle.LinkedProducts",
            "Admin.Configuration.Settings.ProductEditor.Id",
            "Admin.Configuration.Shipping.Measures.Dimensions.Description",
            "Admin.Configuration.Shipping.Measures.Weights.Description",
            "Admin.Configuration.SMSProviders",
            "Admin.Configuration.SMSProviders.BackToList",
            "Admin.Configuration.SMSProviders.Configure",
            "Admin.Configuration.SMSProviders.Fields.FriendlyName",
            "Admin.Configuration.SMSProviders.Fields.IsActive",
            "Admin.Configuration.SMSProviders.Fields.SystemName",
            "Admin.ContentManagement.Topics.Fields.Store.AllStores",
            "Admin.ContentManagement.Widgets.ChooseZone",
            "Admin.ContentManagement.Widgets.ChooseZone.Hint",
            "Admin.Customers.Customers.Fields.Email.Required",
            "Admin.Customers.Customers.Fields.FirstName.Required",
            "Admin.Customers.Customers.Fields.LastName.Required",
            "Admin.Customers.Customers.Fields.SystemName",
            "Admin.Customers.Customers.Fields.SystemName.Hint",
            "Admin.Customers.Customers.Fields.Username.Required",
            "Admin.Customers.Customers.RewardPoints.Alert.HistoryAdd",
            "Admin.DT.Processing",
            "Admin.SiteGeekNews.HideAdv",
            "Admin.SiteGeekNews.ShowAdv",
            "Admin.Orders.OrderNotes.Alert.Add",
            "Admin.Promotions.Discounts.Fields.AppliedToCategories",
            "Admin.Promotions.Discounts.Fields.AppliedToCategories.Hint",
            "Admin.Promotions.Discounts.Fields.AppliedToCategories.NoRecords",
            "Admin.System.QueuedEmails.Fields.Priority.Required",
            "Common.DeleteConfirmationParam",
            "Common.ExportImportExtensions.RelativeFormat",
            "Common.Home",
            "EUCookieLaw.CannotBrowse",
            "EUCookieLaw.Title",
            "Filtering.FilterResults",
            "Forum.Replies.Count",
            "Forum.Topics.Count",
            "News.Archive",
            "Newsletter.ResultAlreadyDeactivated",
            "PageTitle.EmailRevalidation",
            "PDFInvoice.CreatedOn",
            "PDFInvoice.Note",
            "PrivateMessages.Send.Subject.Required",
            "PrivateMessages.Sent.DateColumn",
            "PrivateMessages.Sent.DeleteSelected",
            "PrivateMessages.Sent.SubjectColumn",
            "PrivateMessages.Sent.ToColumn",
            "Profile.FullName",
            "RewardPoints.Message.Expired",
            "ShoppingCart.AddToWishlist.Update",
            "ShoppingCart.UpdateCartItem",
            "Tax.SelectType",
            "Admin.Configuration.Settings.GeneralCommon.BlockTitle.FullText",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.CurrenlyDisabled",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.CurrenlyEnabled",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.Disable",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.Disabled",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.Enable",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.Enabled",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.NoiseWords",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.NotSupported",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.SearchMode",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.SearchMode.Hint",
            "Admin.Configuration.Settings.GeneralCommon.FullTextSettings.Supported",
            "Enums.SiteGeek.Core.Domain.Common.FulltextSearchMode.And",
            "Enums.SiteGeek.Core.Domain.Common.FulltextSearchMode.ExactMatch",
            "Enums.SiteGeek.Core.Domain.Common.FulltextSearchMode.Or",
            "Admin.System.SystemInfo.UseRedisForCaching",
            "Admin.System.SystemInfo.UseRedisForCaching.Hint",
            "Admin.Configuration.AppSettings.Redis",
            "Admin.Configuration.AppSettings.Redis.Enabled",
            "Admin.Configuration.AppSettings.Redis.Enabled.Hint",
            "Admin.Configuration.AppSettings.Redis.ConnectionString",
            "Admin.Configuration.AppSettings.Redis.ConnectionString.Hint",
            "Admin.Configuration.AppSettings.Redis.DatabaseId",
            "Admin.Configuration.AppSettings.Redis.DatabaseId.Hint",
            "Admin.Configuration.AppSettings.Redis.UseCaching",
            "Admin.Configuration.AppSettings.Redis.UseCaching.Hint",
            "Admin.Configuration.AppSettings.Redis.StoreDataProtectionKeys",
            "Admin.Configuration.AppSettings.Redis.StoreDataProtectionKeys.Hint",
            "Admin.Configuration.AppSettings.Redis.StorePluginsInfo",
            "Admin.Configuration.AppSettings.Redis.StorePluginsInfo.Hint",
            "Admin.Configuration.AppSettings.Redis.IgnoreTimeoutException",
            "Admin.Configuration.AppSettings.Redis.IgnoreTimeoutException.Hint",
            "Admin.System.SystemInfo.RedisEnabled",
            "Admin.System.SystemInfo.RedisEnabled.Hint",
            "Admin.System.SystemInfo.UseRedisToStoreDataProtectionKeys",
            "Admin.System.SystemInfo.UseRedisToStoreDataProtectionKeys.Hint",
            "Admin.System.SystemInfo.UseRedisToStorePluginsInfo",
            "Admin.System.SystemInfo.UseRedisToStorePluginsInfo.Hint",
            "Admin.Catalog.Categories.Fields.PriceRanges",
            "Admin.Catalog.Categories.Fields.PriceRanges.Hint",
            "Admin.Catalog.Manufacturers.Fields.PriceRanges",
            "Admin.Catalog.Manufacturers.Fields.PriceRanges.Hint",
            "Filtering.PriceRangeFilter.Under",
            "Filtering.PriceRangeFilter.Over",
            "Filtering.PriceRangeFilter.Remove",
            "Filtering.SpecificationFilter.CurrentlyFilteredBy",
            "Filtering.SpecificationFilter.Remove",
            "Filtering.SpecificationFilter.Separator",
            "Admin.Configuration.AppSettings.Hosting.UseHttpClusterHttps",
            "Admin.Configuration.AppSettings.Hosting.UseHttpClusterHttps.Hint",
            "Admin.Configuration.AppSettings.Hosting.UseHttpXForwardedProto",
            "Admin.Configuration.AppSettings.Hosting.UseHttpXForwardedProto.Hint",
            "Admin.Configuration.AppSettings.Hosting.ForwardedHttpHeader",
            "Admin.Configuration.AppSettings.Hosting.ForwardedHttpHeader.Hint",

            //#5042
            "Admin.Help.Topics",

            //#6102
            "Admin.Configuration.AppSettings.Plugin.ClearPluginShadowDirectoryOnStartup",
            "Admin.Configuration.AppSettings.Plugin.ClearPluginShadowDirectoryOnStartup.Hint",
            "Admin.Configuration.AppSettings.Plugin.CopyLockedPluginAssembilesToSubdirectoriesOnStartup",
            "Admin.Configuration.AppSettings.Plugin.CopyLockedPluginAssembilesToSubdirectoriesOnStartup.Hint",
            "Admin.Configuration.AppSettings.Plugin.UsePluginsShadowCopy",
            "Admin.Configuration.AppSettings.Plugin.UsePluginsShadowCopy.Hint",

            //#5123
            "Admin.Catalog.Products.Pictures.Alert.AddNew",

            //#7
            "Admin.Catalog.Products.Pictures.SaveBeforeEdit",
            "Admin.Catalog.Products.Pictures.AddButton",

            "Admin.Configuration.AppSettings.Common.SupportPreviousVersions",
            "Admin.Configuration.AppSettings.Common.SupportPreviousVersions.Hint",
            
            //4622
            "PDFInvoice.OrderDate",
            "PDFInvoice.Company",
            "PDFInvoice.Name",
            "PDFInvoice.Phone",
            "PDFInvoice.Fax",
            "PDFInvoice.Address",
            "PDFInvoice.Address2",
            "PDFInvoice.VATNumber",
            "PDFInvoice.PaymentMethod",
            "PDFInvoice.ShippingMethod",
            "PDFInvoice.BillingInformation",
            "PDFInvoice.ShippingInformation",
            "PDFInvoice.OrderNotes",
            "PDFInvoice.OrderNotes.CreatedOn",
            "PDFInvoice.OrderNotes.Note",
            "PDFPackagingSlip.Shipment",
            "PDFInvoice.Order#",
            "PDFInvoice.Discount",
            "PDFInvoice.Sub-Total",
            "PDFInvoice.Shipping",
            "PDFInvoice.OrderTotal",
            "PDFInvoice.PaymentMethodAdditionalFee",
            "PDFInvoice.Pickup",
            "PDFInvoice.Product(s)",
            "PDFInvoice.Tax",
            "PDFPackagingSlip.Address",
            "PDFPackagingSlip.Address2",
            "PDFPackagingSlip.Company",
            "PDFPackagingSlip.Name",
            "PDFPackagingSlip.Order",
            "PDFPackagingSlip.Phone",
            "PDFPackagingSlip.ProductName",
            "PDFPackagingSlip.QTY",
            "PDFPackagingSlip.ShippingMethod",
            "PDFPackagingSlip.SKU",
            "PDFProductCatalog.Price",
            "PDFProductCatalog.SKU",

            //#6814
            "Admin.ConfigurationSteps.ShippingProviders.ShipStation.Title",
            "Admin.ConfigurationSteps.ShippingProviders.ShipStation.Text"
        });

        #endregion

        #region Add or update locales

        localizationService.AddOrUpdateLocaleResource(new Dictionary<string, string>
        {
            ["Admin.System.Warnings.PluginNotEnabled.AutoFixAndRestart"] = "Uninstall and delete all not used plugins automatically (site will be restarted)",
            ["Admin.Configuration.AppSettings"] = "App settings",
            ["Admin.Configuration.AppSettings.Cache"] = "Cache configuration",
            ["Admin.Configuration.AppSettings.Cache.DefaultCacheTime"] = "Default cache time",
            ["Admin.Configuration.AppSettings.Cache.DefaultCacheTime.Hint"] = "Set default cache time (in minutes).",
            ["Admin.Configuration.AppSettings.Cache.ShortTermCacheTime"] = "Short term cache time",
            ["Admin.Configuration.AppSettings.Cache.ShortTermCacheTime.Hint"] = "Set short term cache time (in minutes).",
            ["Admin.Configuration.AppSettings.Cache.BundledFilesCacheTime"] = "Bundled files cache time",
            ["Admin.Configuration.AppSettings.Cache.BundledFilesCacheTime.Hint"] = "Set bundled files cache time (in minutes).",
            ["Admin.Configuration.AppSettings.Hosting"] = "Hosting configuration",
            ["Admin.Configuration.AppSettings.Hosting.UseHttpClusterHttps"] = "Use HTTP_CLUSTER_HTTPS",
            ["Admin.Configuration.AppSettings.Hosting.UseHttpClusterHttps.Hint"] = "Enable this setting if your hosting uses a load balancer. It'll be used to determine whether the current request is HTTPS.",
            ["Admin.Configuration.AppSettings.Hosting.UseHttpXForwardedProto"] = "Use HTTP_X_FORWARDED_PROTO",
            ["Admin.Configuration.AppSettings.Hosting.UseHttpXForwardedProto.Hint"] = "Enable this setting if you use a reverse proxy server (for example, if you host your site on Linux with Nginx/Apache and SSL).",
            ["Admin.Configuration.AppSettings.Hosting.ForwardedHttpHeader"] = "Forwarded HTTP header",
            ["Admin.Configuration.AppSettings.Hosting.ForwardedHttpHeader.Hint"] = "Use this setting if your hosting doesn't use 'X-FORWARDED-FOR' header to determine IP address. You can specify a custom HTTP header (e.g. CF-Connecting-IP, X-FORWARDED-PROTO, etc).",
            ["Admin.Configuration.AppSettings.AzureBlob"] = "Azure Blob storage configuration",
            ["Admin.Configuration.AppSettings.AzureBlob.ConnectionString"] = "Connection string",
            ["Admin.Configuration.AppSettings.AzureBlob.ConnectionString.Hint"] = "Specify the connection string for Azure Blob storage.",
            ["Admin.Configuration.AppSettings.AzureBlob.ContainerName"] = "Container name",
            ["Admin.Configuration.AppSettings.AzureBlob.ContainerName.Hint"] = "Specify the container name for Azure Blob storage.",
            ["Admin.Configuration.AppSettings.AzureBlob.EndPoint"] = "Endpoint",
            ["Admin.Configuration.AppSettings.AzureBlob.EndPoint.Hint"] = "Specify the endpoint for Azure Blob storage.",
            ["Admin.Configuration.AppSettings.AzureBlob.AppendContainerName"] = "Append container name",
            ["Admin.Configuration.AppSettings.AzureBlob.AppendContainerName.Hint"] = "Enable this setting to append the endpoint with the container name when constructing the URL.",
            ["Admin.Configuration.AppSettings.AzureBlob.StoreDataProtectionKeys"] = "Store Data Protection keys",
            ["Admin.Configuration.AppSettings.AzureBlob.StoreDataProtectionKeys.Hint"] = "Enable this setting to store the Data Protection keys in Azure Blob Storage.",
            ["Admin.Configuration.AppSettings.AzureBlob.DataProtectionKeysContainerName"] = "Container name for Data Protection keys",
            ["Admin.Configuration.AppSettings.AzureBlob.DataProtectionKeysContainerName.Hint"] = "Specify the container name for the Data Protection keys. This should be a private container separate from the Blob container used for media storage.",
            ["Admin.Configuration.AppSettings.AzureBlob.DataProtectionKeysVaultId"] = "Key vault ID",
            ["Admin.Configuration.AppSettings.AzureBlob.DataProtectionKeysVaultId.Hint"] = "Specify the Azure key vault ID used to encrypt the Data Protection keys.",
            ["Admin.Configuration.AppSettings.Installation"] = "Installation configuration",
            ["Admin.Configuration.AppSettings.Installation.DisableSampleData"] = "Disable sample data",
            ["Admin.Configuration.AppSettings.Installation.DisableSampleData.Hint"] = "Enable this setting to disable sample data for installation.",
            ["Admin.Configuration.AppSettings.Installation.DisabledPlugins"] = "Disabled plugins",
            ["Admin.Configuration.AppSettings.Installation.DisabledPlugins.Hint"] = "Specify a list of plugins (comma separated) ignored during installation.",
            ["Admin.Configuration.AppSettings.Plugin"] = "Plugin configuration",
            ["Admin.Configuration.AppSettings.Plugin.ClearPluginShadowDirectoryOnStartup"] = "Clear plugin shadow directory on startup",
            ["Admin.Configuration.AppSettings.Plugin.ClearPluginShadowDirectoryOnStartup.Hint"] = "Enable this setting to clear the plugin shadow directory (/Plugins/bin) on application startup.",
            ["Admin.Configuration.AppSettings.Plugin.CopyLockedPluginAssembilesToSubdirectoriesOnStartup"] = "Copy locked plugins to subdirectories on startup",
            ["Admin.Configuration.AppSettings.Plugin.CopyLockedPluginAssembilesToSubdirectoriesOnStartup.Hint"] = "Enable this setting to copy 'locked' assemblies from the plugin shadow directory (/Plugins/bin) to temporary subdirectories on application startup.",
            ["Admin.Configuration.AppSettings.Plugin.UseUnsafeLoadAssembly"] = "Use unsafe load assembly",
            ["Admin.Configuration.AppSettings.Plugin.UseUnsafeLoadAssembly.Hint"] = "Enable this setting to load an assembly into the load-from context, bypassing some security checks.",
            ["Admin.Configuration.AppSettings.Plugin.UsePluginsShadowCopy"] = "Use plugins shadow copy",
            ["Admin.Configuration.AppSettings.Plugin.UsePluginsShadowCopy.Hint"] = "Enable this setting to copy plugins to the shadow directory (/Plugins/bin) on application startup.",
            ["Admin.Configuration.AppSettings.Common"] = "Common configuration",
            ["Admin.Configuration.AppSettings.Common.DisplayFullErrorStack"] = "Display full error",
            ["Admin.Configuration.AppSettings.Common.DisplayFullErrorStack.Hint"] = "Enable this setting to display the full error in production environment. It's ignored (always enabled) in development environment.",
            ["Admin.Configuration.AppSettings.Common.MiniProfilerEnabled"] = "Enable MiniProfiler",
            ["Admin.Configuration.AppSettings.Common.MiniProfilerEnabled.Hint"] = "Enable this setting to display the performance indicator by MiniProfiler. By default, the performance indicator can see only Administrators, to change this behavior set ACL rules in the admin area.",
            ["Admin.Configuration.AppSettings.Common.UserAgentStringsPath"] = "User agent strings path",
            ["Admin.Configuration.AppSettings.Common.UserAgentStringsPath.Hint"] = "Specify a path to the file with user agent strings.",
            ["Admin.Configuration.AppSettings.Common.CrawlerOnlyUserAgentStringsPath"] = "Crawler user agent strings path",
            ["Admin.Configuration.AppSettings.Common.CrawlerOnlyUserAgentStringsPath.Hint"] = "Specify a path to the file with crawler only user agent strings. Leave empty to always use full version of user agent strings file.",
            ["Admin.Configuration.AppSettings.Common.UseSessionStateTempDataProvider"] = "Use session state for TempData",
            ["Admin.Configuration.AppSettings.Common.UseSessionStateTempDataProvider.Hint"] = "Enable this setting to store TempData in the session state. By default the cookie-based TempData provider is used to store TempData in cookies.",
            ["ActivityLog.AddNewSpecAttributeGroup"] = "Added a new specification attribute group ('{0}')",
            ["ActivityLog.EditSpecAttributeGroup"] = "Edited a specification attribute group ('{0}')",
            ["ActivityLog.DeleteSpecAttributeGroup"] = "Deleted a specification attribute group ('{0}')",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Buttons.AddNew"] = "Add attribute",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Buttons.DeleteSelected"] = "Delete attributes (selected)",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.SpecificationAttributeGroup"] = "Group",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.SpecificationAttributeGroup.Hint"] = "The group of the specification attribute.",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.SpecificationAttributeGroup.None"] = "None",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Added"] = "The new attribute group has been added successfully.",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.AddNew"] = "Add a new specification attribute group",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.BackToList"] = "back to specification attribute list",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Buttons.AddNew"] = "Add group",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.DefaultGroupName"] = "Default group (non-grouped specification attributes)",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Deleted"] = "The attribute group has been deleted successfully.",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.EditAttributeGroupDetails"] = "Edit specification attribute group details",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.DisplayOrder"] = "Display order",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.DisplayOrder.Hint"] = "The display order of the specification attribute group.",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.Name"] = "Name",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.Name.Hint"] = "The name of the specification attribute group.",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.Name.Required"] = "Please provide a name.",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Info"] = "Attribute group info",
            ["Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Updated"] = "The attribute group has been updated successfully.",
            ["Admin.Catalog.Products.SpecificationAttributes.NameFormat"] = "{0} >> {1}",
            ["Admin.System.Warnings.PluginsOverrideSameService"] = "The \"{0}\" interface/class has been overridden in those assemblies: {1}. This situation may cause errors because there is only one of them will be used (Please contact the assembly(ies) developers to solve this problem.)",

            //#475
            ["Admin.Configuration.Authentication"] = "Authentication",
            ["Admin.Configuration.Authentication.MultiFactorMethods"] = "Multi-factor authentication",
            ["Admin.Configuration.Authentication.MultiFactorMethods.BackToList"] = "back to multi-factor authentication method list",
            ["Admin.Configuration.Authentication.MultiFactorMethods.Configure"] = "Configure",
            ["Admin.Configuration.Authentication.MultiFactorMethods.Fields.DisplayOrder"] = "Display order",
            ["Admin.Configuration.Authentication.MultiFactorMethods.Fields.FriendlyName"] = "Friendly name",
            ["Admin.Configuration.Authentication.MultiFactorMethods.Fields.IsActive"] = "Is active",
            ["Admin.Configuration.Authentication.MultiFactorMethods.Fields.SystemName"] = "System name",
            ["Permission.Authentication.ManageMultifactorMethods"] = "Admin area. Manage Multi-factor Authentication Methods",
            ["MultiFactorAuthentication.Notification.SelectedMethodIsNotActive"] = "The multi-factor authentication provider specified in your account settings has been deactivated. Please contact your administrator.",
            ["PageTitle.MultiFactorAuthentication"] = "Multi-factor authentication",
            ["PageTitle.MultiFactorVerification"] = "Multi-factor verification",
            ["Account.MultiFactorAuthentication.Fields.IsEnabled"] = "Is enabled",
            ["Account.MultiFactorAuthentication.Settings"] = "Settings",
            ["Account.MultiFactorAuthentication.Providers"] = "Authentication providers",
            ["Account.MultiFactorAuthentication.Providers.NoActive"] = "No active providers",
            ["Account.MultiFactorAuthentication.Description"] = "<p>To activate multi-factor authentication for your account, you need: </p></br><ol><li>1. Activate the 'Is enabled' setting.</li><li>2. Choose one of the multi-factor authentication providers.</li><li>3. Save.</li><li>4. Configure the selected multi-factor authentication provider by following the instructions on the individual settings page of the selected provider.</li></ol></br><p> WARNING. After saving the selected provider, be sure to configure it, otherwise you will be denied access the next time you try to enter your account.</p>",
            ["Admin.Customers.Customers.Fields.MultiFactorAuthenticationProvider"] = "Multi-factor authentication provider",
            ["Admin.Customers.Customers.Fields.MultiFactorAuthenticationProvider.Hint"] = "Name of the multi-factor authentication provider to which the customer is associated.",
            ["Admin.Customers.Customers.UnbindMFAProvider"] = "The customer has unbinded from the multifactor authentication provider successfully.",

            ["Admin.Configuration.Plugins.Description.DownloadMorePlugins"] = "You can download more SiteGeek plugins in our <a href=\"{0}\" target=\"_blank\">marketplace</a>",
            ["Admin.Configuration.Payment.Methods.DownloadMorePlugins"] = "You can download more plugins in our <a href=\"{0}\" target=\"_blank\">marketplace</a>",
            ["Admin.Configuration.Shipping.Providers.DownloadMorePlugins"] = "You can download more plugins in our <a href=\"{0}\" target=\"_blank\">marketplace</a>",
            ["Admin.Configuration.Tax.Providers.DownloadMorePlugins"] = "You can download more plugins in our <a href=\"{0}\" target=\"_blank\">marketplace</a>",
            ["Admin.Configuration.Settings.GeneralCommon.DefaultStoreTheme.GetMore"] = "You can get more themes in our <a href=\"{0}\" target=\"_blank\">marketplace</a>",
            ["Admin.Configuration.Plugins.OfficialFeed.Instructions"] = "Here you can find third-party extensions and themes which are developed by our community and partners. They are also available in our <a href=\"{0}\" target=\"_blank\">marketplace</a>",
            ["Admin.Catalog.Attributes.CheckoutAttributes.Values.AddNew"] = "Add a new checkout attribute value",

            ["Admin.Configuration.Settings.Catalog.OneReviewPerProductFromCustomer"] = "One review per product from customer",
            ["Admin.Configuration.Settings.Catalog.OneReviewPerProductFromCustomer.Hint"] = "Check to restrict customer to add just 1 review per product.",
            ["Reviews.AlreadyAddedProductReviews"] = "Product review is already added for this product",
            ["Admin.Configuration.Plugins.ChangesApplyAfterReboot"] = "Changes will be applied after restart application",
            ["Admin.Configuration.Plugins.Fields.IsEnabled"] = "Enabled",
            ["Admin.Customers.ActivityLog.Fields.IpAddress.Hint"] = "A customer IP address.",
            ["Plugins.Widgets.GoogleAnalytics.UseJsToSendEcommerceInfo"] = "Use JS to send eCommerce info",
            ["Plugins.Widgets.GoogleAnalytics.UseJsToSendEcommerceInfo.Hint"] = "Check to use JS code to send eCommerce info from the order completed page. But in case of redirection payment methods some customers may skip it. Otherwise, eCommerce information will be sent using HTTP request. Information is sent each time an order is paid but UTM is not supported in this mode.",
            ["Plugins.Widgets.GoogleAnalytics.IncludeCustomerId"] = "Include customer ID",
            ["Plugins.Widgets.GoogleAnalytics.IncludeCustomerId.Hint"] = "Check to include customer identifier to script.",
            ["Admin.Configuration.Plugins.DiscardChanges"] = "Discard changes",
            ["Admin.Configuration.Plugins.DiscardChanges.Progress"] = "Discarding changes on plugins...",
            ["Admin.Configuration.Plugins.ApplyChanges"] = "Restart application to apply changes",
            ["Admin.Configuration.Plugins.ApplyChanges.Progress"] = "Applying changes on plugins...",
            ["Products.EstimateShipping.NoSelectedShippingOption"] = "Please select the address you want to ship to",
            ["Admin.Configuration.Settings.CustomerUser.ForceMultifactorAuthentication"] = "Force multi-factor authentication",
            ["Admin.Configuration.Settings.CustomerUser.ForceMultifactorAuthentication.Hint"] = "Force activation of multi-factor authentication for all users (at least one MFA provider must be active).",
            ["Account.MultiFactorAuthentication.Warning.ForceActivation"] = "Enforce multi-factor authentication for all users is enabled.",
            ["Admin.Configuration.Settings.CustomerUser.ForceMultifactorAuthentication.Warning"] = "There are currently no active authentication providers. To use this setting, you must activate one of the multi-factor authentication providers.",

            //#1730
            ["Admin.Configuration.AppSettings.Installation.InstallRegionalResources"] = "Install regional resources",
            ["Admin.Configuration.AppSettings.Installation.InstallRegionalResources.Hint"] = "Enable this setting to download and setup the regional language pack during installation.",

            //#5213
            ["Admin.System.Log.List.PremiumSupport"] = "Have questions or need help? Get dedicated support from the SiteGeek team with a guaranteed response within 24 hours. Please find more about our premium support services <a href=\"{0}\" target=\"_blank\">here</a>.",
            ["Admin.System.Log.PremiumSupport"] = "Have questions or need help? Get dedicated support from the SiteGeek team with a guaranteed response within 24 hours. Please find more about our premium support services <a href=\"{0}\" target=\"_blank\">here</a>.",

            //#4699
            ["Admin.Configuration.AppSettings.DistributedCache"] = "Distributed cache configuration",
            ["Admin.Configuration.AppSettings.DistributedCache.ConnectionString"] = "Connection string",
            ["Admin.Configuration.AppSettings.DistributedCache.ConnectionString.Hint"] = "Specify connection string",
            ["Admin.Configuration.AppSettings.DistributedCache.DistributedCacheType"] = "Distributed cache type",
            ["Admin.Configuration.AppSettings.DistributedCache.DistributedCacheType.Hint"] = "Specify type of distributed cache",
            ["Admin.Configuration.AppSettings.DistributedCache.Enabled"] = "Use distributed cache",
            ["Admin.Configuration.AppSettings.DistributedCache.Enabled.Hint"] = "Enable this setting to use distributed cache instead of a single instance cache",
            ["Admin.Configuration.AppSettings.DistributedCache.SchemaName"] = "Schema name",
            ["Admin.Configuration.AppSettings.DistributedCache.SchemaName.Hint"] = "Specify the schema name (by default it is dbo)",
            ["Admin.Configuration.AppSettings.DistributedCache.TableName"] = "Table name",
            ["Admin.Configuration.AppSettings.DistributedCache.TableName.Hint"] = "Specify the table name",
            ["Admin.Configuration.AppSettings.DistributedCache.InstanceName"] = "Instance name",
            ["Admin.Configuration.AppSettings.DistributedCache.InstanceName.Hint"] = "Specify the instance name (by default \"SiteGeek\")",
            ["Admin.Configuration.Settings.GeneralCommon.LoadAllLocaleRecordsOnStartup.Warning"] = "It seems that you use distributed cache, keep in mind that enabling this setting creates a lot of traffic between the distributed cache server and the application because of the large number of locales",

            //configuration steps tour
            ["Admin.ConfigurationSteps"] = "Start accepting orders",
            ["Admin.ConfigurationSteps.Welcome.Title"] = "Welcome to your store!",
            ["Admin.ConfigurationSteps.Welcome.Text"] = "Can’t wait to start accepting orders? Let us show you how to set up your store fast and easy. The steps below describe the most important settings for the online shop. With our tips on each page you will see how clear this process is. You will be ready to start selling immediately after you go through these steps. So good luck!",
            ["Admin.ConfigurationSteps.PersonalizeStore.Title"] = "Personalize your store",
            ["Admin.ConfigurationSteps.PersonalizeStore.Description"] = "Choose a beautiful theme for your store and add your logo",
            ["Admin.ConfigurationSteps.AddStoreInfo.Title"] = "Add your store info",
            ["Admin.ConfigurationSteps.AddStoreInfo.Description"] = "Enter your store details and protect your customers using SSL",
            ["Admin.ConfigurationSteps.SetUpShipping.Title"] = "Set up shipping",
            ["Admin.ConfigurationSteps.SetUpShipping.Description"] = "Set up shipping methods to deliver orders to customers",
            ["Admin.ConfigurationSteps.SetUpPayments.Title"] = "Set up payments",
            ["Admin.ConfigurationSteps.SetUpPayments.Description"] = "Choose how your customers will pay for their orders",
            ["Admin.ConfigurationSteps.SetUpTaxes.Title"] = "Set up taxes",
            ["Admin.ConfigurationSteps.SetUpTaxes.Description"] = "Configure rates manually or choose a tax service to automate all tax things",
            ["Admin.ConfigurationSteps.CreateProducts.Title"] = "Create products",
            ["Admin.ConfigurationSteps.CreateProducts.Description"] = "Build a catalog with attractive product descriptions and pictures",
            ["Admin.ConfigurationSteps.CreateEmailAccounts.Title"] = "Set up email accounts",
            ["Admin.ConfigurationSteps.CreateEmailAccounts.Description"] = "It allows you to send notifications to your customers",
            ["Admin.ConfigurationSteps.EditServicesInfo.Title"] = "Edit services info",
            ["Admin.ConfigurationSteps.EditServicesInfo.Description"] = "Add info pages describing shipping, return policy and more",
            ["Admin.ConfigurationSteps.PoweredBy.Title"] = "“Powered by” link",
            ["Admin.ConfigurationSteps.PoweredBy.Description"] = "Remove the “Powered by SiteGeek” link from the footer",
            ["Admin.ConfigurationSteps.Back"] = "Back",
            ["Admin.ConfigurationSteps.NextStep"] = "Next",
            ["Admin.ConfigurationSteps.NextPage"] = "Next page",
            ["Admin.ConfigurationSteps.Done"] = "Done",
            ["Admin.ConfigurationSteps.PersonalizeStore.Intro.Title"] = "Configuration tour",
            ["Admin.ConfigurationSteps.PersonalizeStore.Intro.Text"] = "Let us help you to configure your store! We will share a few tips, describing the most important fields for the initial configuration.",
            ["Admin.ConfigurationSteps.PersonalizeStore.BasicAdvanced.Title"] = "“Basic/Advanced” modes",
            ["Admin.ConfigurationSteps.PersonalizeStore.BasicAdvanced.Text"] = "This two-position <b>Basic/Advanced</b> switch allows you to switch between the page display modes. For convenience of use, the most frequent settings are shown in the Basic mode. If you cannot find a required setting on a page, switch to the Advanced mode to see all the available settings.",
            ["Admin.ConfigurationSteps.PersonalizeStore.Theme.Title"] = "Choose a theme",
            ["Admin.ConfigurationSteps.PersonalizeStore.Theme.Text"] = "On this page, you can set up your store theme. After you choose a theme on our <a href=\"{0}\" target=\"_blank\">marketplace</a>, upload it on your site following <a href=\"{1}\" target=\"_blank\">these instructions</a>. Then refresh this page, and you will see all the available themes. Choose one and click the <b>Save</b> button in the top right.",
            ["Admin.ConfigurationSteps.PersonalizeStore.Logo.Title"] = "Upload your logo",
            ["Admin.ConfigurationSteps.PersonalizeStore.Logo.Text"] = "In this field, click the <b>Upload a file</b> button, then choose your logo file.",
            ["Admin.ConfigurationSteps.EmailAccount.EmailAddress.Title"] = "Email address",
            ["Admin.ConfigurationSteps.EmailAccount.EmailAddress.Text"] = "Enter the “from” email address for all outgoing emails of your store. Example: sales@yourstore.com.",
            ["Admin.ConfigurationSteps.EmailAccount.DisplayName.Title"] = "Email display name",
            ["Admin.ConfigurationSteps.EmailAccount.DisplayName.Text"] = "Enter the displayed name for outgoing emails of your store. For example, “Your store sales department”.",
            ["Admin.ConfigurationSteps.EmailAccount.Host.Title"] = "Host",
            ["Admin.ConfigurationSteps.EmailAccount.Host.Text"] = "This is the host name or IP address of your mail server. You can normally find this out from your ISP or web host.",
            ["Admin.ConfigurationSteps.EmailAccount.Port.Title"] = "Port",
            ["Admin.ConfigurationSteps.EmailAccount.Port.Text"] = "Enter the SMTP port of your email server. This is usually port 25.",
            ["Admin.ConfigurationSteps.EmailAccount.Username.Title"] = "Username",
            ["Admin.ConfigurationSteps.EmailAccount.Username.Text"] = "Enter the user name which is used to authenticate to your email server.",
            ["Admin.ConfigurationSteps.EmailAccount.Password.Title"] = "Password",
            ["Admin.ConfigurationSteps.EmailAccount.Password.Text"] = "This is the password you use to authenticate to your mail server.",
            ["Admin.ConfigurationSteps.EmailAccount.UseSsl.Title"] = "Use SSL",
            ["Admin.ConfigurationSteps.EmailAccount.UseSsl.Text"] = "Check to use Secure Sockets Layer (SSL) to encrypt the SMTP connection.",
            ["Admin.ConfigurationSteps.EmailAccount.DefaultCredentials.Title"] = "Use default credentials",
            ["Admin.ConfigurationSteps.EmailAccount.DefaultCredentials.Text"] = "Check to use default credentials for the connection.",
            ["Admin.ConfigurationSteps.EmailAccount.TestEmail.Title"] = "Send test email",
            ["Admin.ConfigurationSteps.EmailAccount.TestEmail.Text"] = "Enter your email address and send a test email to make sure you set the email account right.",
            ["Admin.ConfigurationSteps.EmailAccountList.EmailAccounts1.Title"] = "Email accounts",
            ["Admin.ConfigurationSteps.EmailAccountList.EmailAccounts1.Text"] = "You can see all the existing email accounts on this page. Only one email account is created automatically during the installation process. You can also create a general contact email, a sales representative email, a customer support email, and more to contact your customers.",
            ["Admin.ConfigurationSteps.EmailAccountList.EmailAccounts2.Title"] = "Email accounts",
            ["Admin.ConfigurationSteps.EmailAccountList.EmailAccounts2.Text"] = "Then, these email accounts will be used to send order notifications, registration emails, and newsletters to your customers. But you may as well use only one email account for all these purposes.",
            ["Admin.ConfigurationSteps.EmailAccountList.DefaultEmailAccount.Title"] = "Default email account",
            ["Admin.ConfigurationSteps.EmailAccountList.DefaultEmailAccount.Text"] = "Don’t forget to mark one of the existing email accounts as the default one.",
            ["Admin.ConfigurationSteps.EmailAccountList.Edit.Title"] = "Edit an email account",
            ["Admin.ConfigurationSteps.EmailAccountList.Edit.Text"] = "To edit an email account click the <b>Edit</b> button.",
            ["Admin.ConfigurationSteps.PaymentMethods.PaymentMethods.Title"] = "Payment methods",
            ["Admin.ConfigurationSteps.PaymentMethods.PaymentMethods.Text"] = "You can see all the payment methods (plugins) allowed to use in your store on this page. However, you can always find much more in our marketplace.",
            ["Admin.ConfigurationSteps.PaymentMethods.CheckMoney.Title"] = "Check/money order",
            ["Admin.ConfigurationSteps.PaymentMethods.CheckMoney.Text"] = "Check/money orders are often used by government agencies or large businesses. Rather than paying directly through your site, shoppers will request that you send them a Purchase order (PO), and they will send the payment back. Most of the order processing is handled outside of the software. This method is already enabled.",
            ["Admin.ConfigurationSteps.PaymentMethods.Manual.Title"] = "Credit card (manual)",
            ["Admin.ConfigurationSteps.PaymentMethods.Manual.Text"] = "This is a special payment plugin that allows all orders to be successfully entered on the website, but it does NOT really charge a customer or make any calls to any live payment gateway. This payment method is recommended if you want to perform one of the following: <ul><li>Process all orders offline</li><li>Process them manually via another back-office system</li><li>Test the site end-to-end before going live</li></ul>",
            ["Admin.ConfigurationSteps.PaymentMethods.PayPal.Title"] = "PayPal Smart Payment Buttons",
            ["Admin.ConfigurationSteps.PaymentMethods.PayPal.Text"] = "If you want to process payments online, we’d recommend you to set up the PayPal Smart Payment Buttons payment method. PayPal Checkout with Smart Payment Buttons gives your buyers a simplified and secure checkout experience. Read more about how to set this plugin <a href=\"{0}\" target=\"_blank\">here</a>.",
            ["Admin.ConfigurationSteps.PaymentMethods.Configure.Title"] = "Configure a payment method",
            ["Admin.ConfigurationSteps.PaymentMethods.Configure.Text"] = "You can configure each payment method by clicking the appropriate <b>Configure</b> button.",
            ["Admin.ConfigurationSteps.Product.SettingsButton.Title"] = "“Settings” button",
            ["Admin.ConfigurationSteps.Product.SettingsButton.Text"] = "This “Settings” button allows you to set up the basic mode to choose which fields you want to be shown exactly on the product edit page.",
            ["Admin.ConfigurationSteps.Product.Details.Title"] = "Product details",
            ["Admin.ConfigurationSteps.Product.Details.Text"] = "Enter the relevant product details in these fields. The screenshot below shows how they will be displayed on the product page with the default SiteGeek theme: <div><img src=\"js/admintour/images/product-page.jpg\"/></div>",
            ["Admin.ConfigurationSteps.Product.Price.Title"] = "Product price",
            ["Admin.ConfigurationSteps.Product.Price.Text"] = "Enter the product price in a predefined currency here. Read more on how to manage currencies <a href=\"{0}\" target=\"_blank\">here</a>.",
            ["Admin.ConfigurationSteps.Product.Tax.Title"] = "Product tax category",
            ["Admin.ConfigurationSteps.Product.Tax.Text"] = "Select the product tax category or tick the <b>Tax exempt</b> if needed.",
            ["Admin.ConfigurationSteps.Product.Shipping.Title"] = "Product shipping info",
            ["Admin.ConfigurationSteps.Product.Shipping.Text"] = "Define product-specific shipping details in this panel.",
            ["Admin.ConfigurationSteps.Product.Inventory.Title"] = "Product inventory",
            ["Admin.ConfigurationSteps.Product.Inventory.Text"] = "Enter the product inventory info here. <br> <ul><li>The <b>Don’t track inventory</b> option allows you to opt for no tracking</li><li>The <b>Track inventory</b> option is for those who don’t have product variants and need to know just how many items are left</li><li>The <b>Track inventory by product attributes</b> option is best for you if you have different product attributes combinations and need to track their stock quantities</li></ul>",
            ["Admin.ConfigurationSteps.Product.Pictures.Title"] = "Product pictures",
            ["Admin.ConfigurationSteps.Product.Pictures.Text"] = "You can add pictures to your product after you save it for the first time. Click the <b>Save</b> button in the top right and then proceed to the pictures panel.",
            ["Admin.ConfigurationSteps.ConfigureManual.Switch.Title"] = "“Fixed rate/By weight” switch",
            ["Admin.ConfigurationSteps.ConfigureManual.Switch.Text"] = "The “Fixed rate/By weight” switch allows you to choose the type of shipping rates you’d like to use in your store.",
            ["Admin.ConfigurationSteps.ConfigureManual.FixedRate.Title"] = "“Fixed rate” option",
            ["Admin.ConfigurationSteps.ConfigureManual.FixedRate.Text"] = "The fixed shipping rate option allows you to set shipping cost depending on the shipping method.",
            ["Admin.ConfigurationSteps.ConfigureManual.ByWeight.Title"] = "“By weight” option",
            ["Admin.ConfigurationSteps.ConfigureManual.ByWeight.Text"] = "The shipping by weight and by total options allow setting different shipping fees based on shipment weight and total.",
            ["Admin.ConfigurationSteps.ConfigureManual.Methods.Title"] = "Shipping methods",
            ["Admin.ConfigurationSteps.ConfigureManual.Methods.Text"] = "This table contains shipping methods used by offline shipping providers. A few shipping methods are created automatically during the installation process.",
            ["Admin.ConfigurationSteps.ConfigureManual.Edit.Title"] = "Edit rate",
            ["Admin.ConfigurationSteps.ConfigureManual.Edit.Text"] = "Click the <b>Edit</b> button to edit a rate for a specific shipping method.",
            ["Admin.ConfigurationSteps.ConfigureManual.Manage.Title"] = "Manage shipping methods",
            ["Admin.ConfigurationSteps.ConfigureManual.Manage.Text"] = "Using this button, you can add new shipping methods or delete the existing ones.",
            ["Admin.ConfigurationSteps.ShippingProviders.Providers.Title"] = "Shipping providers",
            ["Admin.ConfigurationSteps.ShippingProviders.Providers.Text"] = "You can see all the shipping providers (plugins) allowed to use in your store on this page. However, you can always find much more in our <a href=\"{0}\" target=\"_blank\">marketplace</a>.",
            ["Admin.ConfigurationSteps.ShippingProviders.Manual.Title"] = "Manual shipping provider",
            ["Admin.ConfigurationSteps.ShippingProviders.Manual.Text"] = "The only active shipping plugin by default is <b>Manual</b>. This provider allows you to configure shipping methods and rates manually.",
            ["Admin.ConfigurationSteps.ShippingProviders.ShipStation.Title"] = "ShipStation",
            ["Admin.ConfigurationSteps.ShippingProviders.ShipStation.Text"] = "If you want to provide more accurate shipping rates, we recommend using shipping services such as ShipStation. Read how to configure it in <a href=\"{0}\" target=\"_blank\">this article</a>.",
            ["Admin.ConfigurationSteps.ShippingProviders.Configure.Title"] = "Configure Manual",
            ["Admin.ConfigurationSteps.ShippingProviders.Configure.Text"] = "Now we’ll configure the Manual shipping provider. Click this button to proceed to the plugin configuration page.",
            ["Admin.ConfigurationSteps.Store.Name.Title"] = "Your store name",
            ["Admin.ConfigurationSteps.Store.Name.Text"] = "Enter your store name in this field. It will be displayed, for instance, in the newsletter and notification emails sent to your customers.",
            ["Admin.ConfigurationSteps.Store.Url.Title"] = "Your store URL",
            ["Admin.ConfigurationSteps.Store.Url.Text"] = "Enter your store URL in this field. For example, it could be http://www.yourstore.com/ or https://www.yourstore.com/mystore/ if you installed your store in a subdirectory.",
            ["Admin.ConfigurationSteps.Store.Ssl.Title"] = "Enable SSL",
            ["Admin.ConfigurationSteps.Store.Ssl.Text"] = "If you already have an SSL certificate installed on the server, enable SSL to protect your customers’ data. <b>Do not enable it if you don’t have an SSL certificate installed yet!</b> SSL Certificates provide customer trust and improve site rankings. Note that some online payment methods require an SSL certificate installed for correct working. Read how to install and configure SSL certificates <a href=\"{0}\" target=\"_blank\">here</a>.",
            ["Admin.ConfigurationSteps.TaxManual.Switch.Title"] = "“Fixed rate/By country” switch",
            ["Admin.ConfigurationSteps.TaxManual.Switch.Text"] = "The “Fixed rate/By country” switch allows you to choose the type of tax rates you’d like to use in your store.",
            ["Admin.ConfigurationSteps.TaxManual.Fixed.Title"] = "“Fixed rate” option",
            ["Admin.ConfigurationSteps.TaxManual.Fixed.Text"] = "The “Fixed tax rate” option allows you to set tax rates depending on the tax category.",
            ["Admin.ConfigurationSteps.TaxManual.ByCountry.Title"] = "“By country” option",
            ["Admin.ConfigurationSteps.TaxManual.ByCountry.Text"] = "The tax rates “By country/state/zip” option allows setting different tax rates based on a country, state, or zip.",
            ["Admin.ConfigurationSteps.TaxManual.Categories.Title"] = "Tax categories",
            ["Admin.ConfigurationSteps.TaxManual.Categories.Text"] = "This table contains tax categories used by offline tax providers. A few tax categories are created automatically during the installation process.",
            ["Admin.ConfigurationSteps.TaxManual.Edit.Title"] = "Edit tax rate",
            ["Admin.ConfigurationSteps.TaxManual.Edit.Text"] = "Click the <b>Edit</b> button to edit a tax rate for the specific tax category.",
            ["Admin.ConfigurationSteps.TaxProviders.TaxProviders.Title"] = "Tax providers",
            ["Admin.ConfigurationSteps.TaxProviders.TaxProviders.Text"] = "You can see all the tax providers (plugins) allowed to use in your store on this page. However, you can always find much more in our <a href=\"{0}\" target=\"_blank\">marketplace</a>.",
            ["Admin.ConfigurationSteps.TaxProviders.Avalara.Title"] = "Avalara tax provider",
            ["Admin.ConfigurationSteps.TaxProviders.Avalara.Text"] = "You can automate the tax compliance in your store. Set up the Avalara tax provider, and you won’t need to worry about taxes anymore. Avalara is an automated tax compliance software. Read how to configure it in <a href=\"{0}\" target=\"_blank\">this article</a>.",
            ["Admin.ConfigurationSteps.TaxProviders.Manual.Title"] = "Manual tax provider",
            ["Admin.ConfigurationSteps.TaxProviders.Manual.Text"] = "Manual tax provider allows you to set up fixed tax rates depending on the country/state/zip.",
            ["Admin.ConfigurationSteps.TaxProviders.PrimaryProvider.Title"] = "Mark as a primary provider",
            ["Admin.ConfigurationSteps.TaxProviders.PrimaryProvider.Text"] = "You can mark the desired tax provider as a primary one using the <b>Mark as primary provider</b> button.",
            ["Admin.ConfigurationSteps.TaxProviders.Configure.Title"] = "Configure Manual",
            ["Admin.ConfigurationSteps.TaxProviders.Configure.Text"] = "Now we’ll configure the Manual tax provider. Click the <b>Edit</b> button to proceed to the plugin configuration page.",
            ["Admin.ConfigurationSteps.Topic.TitleContent.Title"] = "Title and content",
            ["Admin.ConfigurationSteps.Topic.TitleContent.Text"] = "Enter a topic (page) title and its content in this field. This is what customers will see in the public store.",
            ["Admin.ConfigurationSteps.Topic.Preview.Title"] = "Preview the page",
            ["Admin.ConfigurationSteps.Topic.Preview.Text"] = "To find out how your customers will see the page, click the <b>Preview</b> button.",
            ["Admin.ConfigurationSteps.TopicList.Topics1.Title"] = "Topics (pages)",
            ["Admin.ConfigurationSteps.TopicList.Topics1.Text"] = "Topics (pages) are free-form content blocks that can be displayed on your site, either embedded within other pages or on their own pages. They are often used for FAQ pages, policy pages, special instructions, and more.",
            ["Admin.ConfigurationSteps.TopicList.Topics2.Title"] = "Topics (pages)",
            ["Admin.ConfigurationSteps.TopicList.Topics2.Text"] = "In this table, you can see a list of the topics created by default.",
            ["Admin.ConfigurationSteps.TopicList.Shipping.Title"] = "Shipping info",
            ["Admin.ConfigurationSteps.TopicList.Shipping.Text"] = "For example, this is a shipping info topic. It contains shipping information that customers can access by clicking the appropriate link in your store.",
            ["Admin.ConfigurationSteps.TopicList.Location.Title"] = "Page link location",
            ["Admin.ConfigurationSteps.TopicList.Location.Text"] = "As you can see, this topic is included in the first column of the footer.",
            ["Admin.ConfigurationSteps.TopicList.Edit.Title"] = "Edit the page",
            ["Admin.ConfigurationSteps.TopicList.Edit.Text"] = "To edit this page, click the <b>Edit</b> button. You can also create a new topic by clicking the <b>Add new</b> button at the top of the page.",
            ["Admin.ConfigurationSteps.ShippingProviders.Activate.Text"] = "To activate a shipping provider click the <b>Edit</b> button, then tick the <b>Is active</b> checkbox and save the changes.",
            ["Admin.ConfigurationSteps.ShippingProviders.Activate.Title"] = "Activate a provider",
            ["Admin.ConfigurationSteps.PaymentMethods.Activate.Text"] = "To activate a payment method click the <b>Edit</b> button, then tick the <b>Is active</b> checkbox and save the changes.",
            ["Admin.ConfigurationSteps.PaymentMethods.Activate.Title"] = "Activate a payment method",

            //#5216
            ["Admin.Reports.SalesSummary"] = "Sales summary",
            ["Admin.Reports.SalesSummary.BillingCountry"] = "Billing country",
            ["Admin.Reports.SalesSummary.BillingCountry.Hint"] = "Filter by order billing country.",
            ["Admin.Reports.SalesSummary.Category"] = "Category",
            ["Admin.Reports.SalesSummary.Category.Hint"] = "Search in a specific category.",
            ["Admin.Reports.SalesSummary.EndDate"] = "End date",
            ["Admin.Reports.SalesSummary.EndDate.Hint"] = "The end date for the search.",
            ["Admin.Reports.SalesSummary.Manufacturer"] = "Manufacturer",
            ["Admin.Reports.SalesSummary.Manufacturer.Hint"] = "Search in a specific manufacturer.",
            ["Admin.Reports.SalesSummary.OrderStatus"] = "Order status",
            ["Admin.Reports.SalesSummary.OrderStatus.Hint"] = "Search by a specific order status e.g. Complete.",
            ["Admin.Reports.SalesSummary.PaymentStatus"] = "Payment status",
            ["Admin.Reports.SalesSummary.PaymentStatus.Hint"] = "Search by a specific payment status e.g. Paid.",
            ["Admin.Reports.SalesSummary.RunReport"] = "Run report",
            ["Admin.Reports.SalesSummary.StartDate"] = "Start date",
            ["Admin.Reports.SalesSummary.StartDate.Hint"] = "The start date for the search.",
            ["Admin.Reports.SalesSummary.Store"] = "Store",
            ["Admin.Reports.SalesSummary.Store.Hint"] = "Filter report by orders placed in a specific store.",
            ["Admin.Reports.SalesSummary.Product"] = "Product",
            ["Admin.Reports.SalesSummary.Product.Hint"] = "Search by a specific product.",
            ["Admin.Reports.SalesSummary.GroupBy"] = "Group by",
            ["Admin.Reports.SalesSummary.GroupBy.Hint"] = "Grouping by time periods.",
            ["Enums.SiteGeek.Services.Orders.GroupByOptions.Day"] = "Day",
            ["Enums.SiteGeek.Services.Orders.GroupByOptions.Week"] = "Week",
            ["Enums.SiteGeek.Services.Orders.GroupByOptions.Month"] = "Month",
            ["Admin.Reports.SalesSummary.Fields.Summary"] = "Summary",
            ["Admin.Reports.SalesSummary.Fields.NumberOfOrders"] = "Number of orders",
            ["Admin.Reports.SalesSummary.Fields.Profit"] = "Profit",
            ["Admin.Reports.SalesSummary.Fields.Shipping"] = "Shipping",
            ["Admin.Reports.SalesSummary.Fields.Tax"] = "Tax",
            ["Admin.Reports.SalesSummary.Fields.OrderTotal"] = "OrderTotal",

            //#4196
            ["Admin.Configuration.AppSettings.Common.PluginStaticFileExtensionsBlacklist"] = "Plugin static file extensions blacklist",
            ["Admin.Configuration.AppSettings.Common.PluginStaticFileExtensionsBlacklist.Hint"] = "Specify the blacklist of static file extension for plugin directories.",
            ["Admin.Configuration.AppSettings.Common.ScheduleTaskRunTimeout"] = "Schedule task run timeout",
            ["Admin.Configuration.AppSettings.Common.ScheduleTaskRunTimeout.Hint"] = "The length of time, in milliseconds, a running schedule task timeouts. Set null to use a default value.",
            ["Admin.Configuration.AppSettings.Common.StaticFilesCacheControl"] = "Static files cache control",
            ["Admin.Configuration.AppSettings.Common.StaticFilesCacheControl.Hint"] = "Specify a value of 'Cache - Control' header value for static content (in seconds).",
            ["Admin.Configuration.AppSettings.Common.SupportPreviousSiteGeekVersions"] = "Support previous SiteGeek versions",
            ["Admin.Configuration.AppSettings.Common.SupportPreviousSiteGeekVersions.Hint"] = "Specify a value indicating whether we should support previous SiteGeek versions (it can slightly improve performance). In this case, old URLs (from previous SiteGeek versions) will redirect to new ones. Enable it only if you upgraded from one of the previous SiteGeek versions.",
            ["Admin.Configuration.AppSettings.Description"] = "Configuration in ASP.NET Core is performed using a configuration provider from the external appsettings.json configuration file. These settings are used when the application is launched, so after editing them, the application will be restarted. You can find a detailed description of all configuration parameters in <a href=\"{0}\" target=\"_blank\">our documentation.</a>",

            //#3015
            ["Admin.Configuration.Settings.GeneralCommon.HomepageTitle"] = "Home page title",
            ["Admin.Configuration.Settings.GeneralCommon.HomepageTitle.Hint"] = "The title for the home page in your store.",
            ["Admin.Configuration.Settings.GeneralCommon.HomepageDescription"] = "Home page meta description",
            ["Admin.Configuration.Settings.GeneralCommon.HomepageDescription.Hint"] = "The description for the home page in your store.",

            //#5210
            ["Admin.Documentation.Reference.Products"] = "Learn more about <a target=\"_blank\" href=\"{0}\">products</a>",
            ["Admin.Documentation.Reference.Categories"] = "Learn more about <a target=\"_blank\" href=\"{0}\">categories</a>",
            ["Admin.Documentation.Reference.Manufacturers"] = "Learn more about <a target=\"_blank\" href=\"{0}\">manufacturers</a>",
            ["Admin.Documentation.Reference.ProductReviews"] = "Learn more about <a target=\"_blank\" href=\"{0}\">product reviews</a>",
            ["Admin.Documentation.Reference.ProductTags"] = "Learn more about <a target=\"_blank\" href=\"{0}\">product tags</a>",
            ["Admin.Documentation.Reference.ProductAttributes"] = "Learn more about <a target=\"_blank\" href=\"{0}\">product attributes</a>",
            ["Admin.Documentation.Reference.SpecificationAttributes"] = "Learn more about <a target=\"_blank\" href=\"{0}\">specification attributes</a>",
            ["Admin.Documentation.Reference.CheckoutAttributes"] = "Learn more about <a target=\"_blank\" href=\"{0}\">checkout attributes</a>",
            ["Admin.Documentation.Reference.Orders"] = "Learn more about <a target=\"_blank\" href=\"{0}\">orders</a>",
            ["Admin.Documentation.Reference.ShippingManagement"] = "Learn more about <a target=\"_blank\" href=\"{0}\">shipping management</a>",
            ["Admin.Documentation.Reference.ReturnRequests"] = "Learn more about <a target=\"_blank\" href=\"{0}\">return requests</a>",
            ["Admin.Documentation.Reference.RecurringPayments"] = "Learn more about <a target=\"_blank\" href=\"{0}\">recurring products</a>",
            ["Admin.Documentation.Reference.ShoppingCartsAndWishlists"] = "Learn more about <a target=\"_blank\" href=\"{0}\">shopping carts and wishlists</a>",
            ["Admin.Documentation.Reference.GiftCards"] = "Learn more about <a target=\"_blank\" href=\"{0}\">gift cards</a>",
            ["Admin.Documentation.Reference.Customers"] = "Learn more about <a target=\"_blank\" href=\"{0}\">customers</a>",
            ["Admin.Documentation.Reference.CustomerRoles"] = "Learn more about <a target=\"_blank\" href=\"{0}\">customer roles</a>",
            ["Admin.Documentation.Reference.OnlineCustomers"] = "Learn more about <a target=\"_blank\" href=\"{0}\">online customers</a>",
            ["Admin.Documentation.Reference.VendorManagement"] = "Learn more about <a target=\"_blank\" href=\"{0}\">vendor management</a>",
            ["Admin.Documentation.Reference.ActivityLog"] = "Learn more about <a target=\"_blank\" href=\"{0}\">activity log</a>",
            ["Admin.Documentation.Reference.Gdpr"] = "Learn more about <a target=\"_blank\" href=\"{0}\">GDPR in SiteGeek</a>",
            ["Admin.Documentation.Reference.Discounts"] = "Learn more about <a target=\"_blank\" href=\"{0}\">discounts</a>",
            ["Admin.Documentation.Reference.Affiliates"] = "Learn more about <a target=\"_blank\" href=\"{0}\">affiliates</a>",
            ["Admin.Documentation.Reference.EmailCampaigns"] = "Learn more about <a target=\"_blank\" href=\"{0}\">email campaigns</a>",
            ["Admin.Documentation.Reference.TopicsPages"] = "Learn more about <a target=\"_blank\" href=\"{0}\">topics (pages)</a>",
            ["Admin.Documentation.Reference.MessageTemplates"] = "Learn more about <a target=\"_blank\" href=\"{0}\">message templates</a>",
            ["Admin.Documentation.Reference.News"] = "Learn more about <a target=\"_blank\" href=\"{0}\">news</a>",
            ["Admin.Documentation.Reference.Blog"] = "Learn more about <a target=\"_blank\" href=\"{0}\">blog</a>",
            ["Admin.Documentation.Reference.Polls"] = "Learn more about <a target=\"_blank\" href=\"{0}\">polls</a>",
            ["Admin.Documentation.Reference.Forums"] = "Learn more about <a target=\"_blank\" href=\"{0}\">forums</a>",
            ["Admin.Documentation.Reference.EmailAccounts"] = "Learn more about <a target=\"_blank\" href=\"{0}\">email accounts</a>",
            ["Admin.Documentation.Reference.MultiStore"] = "Learn more about <a target=\"_blank\" href=\"{0}\">multi-store</a>",
            ["Admin.Documentation.Reference.CountriesStates"] = "Learn more about <a target=\"_blank\" href=\"{0}\">countries and states</a>",
            ["Admin.Documentation.Reference.Localization"] = "Learn more about <a target=\"_blank\" href=\"{0}\">localization</a>",
            ["Admin.Documentation.Reference.Currencies"] = "Learn more about <a target=\"_blank\" href=\"{0}\">currencies</a>",
            ["Admin.Documentation.Reference.PaymentMethods"] = "Learn more about <a target=\"_blank\" href=\"{0}\">payment methods</a>.",
            ["Admin.Documentation.Reference.PaymentMethodRestrictions"] = "Learn more about <a target=\"_blank\" href=\"{0}\">payment method restrictions</a>",
            ["Admin.Documentation.Reference.TaxProviders"] = "Learn more about <a target=\"_blank\" href=\"{0}\">tax providers</a>.",
            ["Admin.Documentation.Reference.ShippingProviders"] = "Learn more about <a target=\"_blank\" href=\"{0}\">shipping providers</a>.",
            ["Admin.Documentation.Reference.Warehouses"] = "Learn more about <a target=\"_blank\" href=\"{0}\">warehouses</a>",
            ["Admin.Documentation.Reference.PickupPoints"] = "Learn more about <a target=\"_blank\" href=\"{0}\">pickup points</a>",
            ["Admin.Documentation.Reference.DatesAndRanges"] = "Learn more about <a target=\"_blank\" href=\"{0}\">dates and ranges</a>",
            ["Admin.Documentation.Reference.Measures"] = "Learn more about <a target=\"_blank\" href=\"{0}\">measures</a>",
            ["Admin.Documentation.Reference.Acl"] = "Learn more about <a target=\"_blank\" href=\"{0}\">access control list</a>",
            ["Admin.Documentation.Reference.ExternalAuthentication"] = "Learn more about <a target=\"_blank\" href=\"{0}\">external authentication methods</a>",
            ["Admin.Documentation.Reference.Plugins"] = "Learn more about <a target=\"_blank\" href=\"{0}\">plugins in SiteGeek</a>",
            ["Admin.Documentation.Reference.Log"] = "Learn more about <a target=\"_blank\" href=\"{0}\">log</a>",
            ["Admin.Documentation.Reference.Maintenance"] = "Learn more about <a target=\"_blank\" href=\"{0}\">maintenance</a>",
            ["Admin.Documentation.Reference.MessageQueue"] = "Learn more about <a target=\"_blank\" href=\"{0}\">message queue</a>",
            ["Admin.Documentation.Reference.ScheduleTasks"] = "Learn more about <a target=\"_blank\" href=\"{0}\">scheduled tasks</a>",
            ["Admin.Documentation.Reference.SeoOptimization"] = "Learn more about <a target=\"_blank\" href=\"{0}\">search engine optimization</a>",
            ["Admin.Documentation.Reference.Templates"] = "Learn more about <a target=\"_blank\" href=\"{0}\">templates</a>",
            ["Admin.Documentation.Reference.Reports"] = "Learn more about <a target=\"_blank\" href=\"{0}\">reports</a>",
            ["Admin.Documentation.Reference.TaxManagement"] = "Learn more about <a target=\"_blank\" href=\"{0}\">tax management</a>",

            //#3950
            ["Admin.Catalog.Products.ProductAttributes.Attributes.AlreadyExistsInCombination"] = "This attribute already exists in combination: '{0}'.",

            //#4564
            ["Admin.Common.Validation.NotEmpty"] = "Please provide a {0}",

            //#3296
            ["Plugins.Payments.PayPalStandard.Instructions"] = @"
                    <p>
	                    <b>If you're using this gateway ensure that your primary store currency is supported by PayPal.</b>
	                    <br />
	                    <br />To use PDT, you must activate PDT and Auto Return in your PayPal account profile. You must also acquire a PDT identity token, which is used in all PDT communication you send to PayPal. Follow these steps to configure your account for PDT:<br />
	                    <br />1. Log in to your PayPal account (click <a href=""https://www.paypal.com/us/webapps/mpp/referral/paypal-business-account2?partner_id=9JJPJNNPQ7PZ8"" target=""_blank"">here</a> to create your account).
	                    <br />2. Click on the Profile button.
	                    <br />3. Click on the <b>Account Settings</b> link.
	                    <br />4. Select the <b>Website payments</b> item on left panel.
	                    <br />5. Find <b>Website Preferences</b> and click on the <b>Update</b> link.
	                    <br />6. Under <b>Auto Return</b> for <b>Website payments preferences</b>, select the <b>On</b> radio button.
	                    <br />7. For the <b>Return URL</b>, enter and save the URL on your site that will receive the transaction ID posted by PayPal after a customer payment (<em>{0}</em>).
                        <br />8. Under <b>Payment Data Transfer</b>, select the <b>On</b> radio button and get your <b>Identity token</b>.
	                    <br />9. Enter <b>Identity token</b> in the field below on the plugin configuration page.
                        <br />10. Click <b>Save</b> button on this page.
	                    <br />
                    </p>",

            ["Admin.Configuration.LanguagePackProgressMessage"] = "The localization pack downloaded when installing the store has been translated by {0}%. If you would like to contribute to localization, please visit our <a href=\"{1}\" target=\"_blank\">translations page.</a>",

            //#5144
            ["Admin.GiftCards.RecipientNotified"] = "The recipient has been successfully notified.",

            //#5319
            ["Plugins.Tax.FixedOrByCountryStateZip.TaxCategoriesCanNotLoaded"] = "No tax categories can be loaded. You may manage tax categories by <a href='{0}'>this link</a>",

            //#5245
            ["Plugins.Tax.FixedOrByCountryStateZip.Tax.Categories.Manage"] = "Manage tax categories",

            //#3353
            ["Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.MinStockQuantity"] = "Minimum stock qty",
            ["Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.MinStockQuantity.Hint"] = "If you have enabled 'Manage stock by attributes' you can perform a number of different actions when the current stock quantity falls below (reaches) your minimum stock quantity (e.g. Low stock report).",

            //#276
            ["Filtering.ManufacturerFilter"] = "Filter by manufacturer",
            ["Admin.Configuration.Settings.Catalog.UseAjaxCatalogProductsLoading"] = "Use AJAX products loading",
            ["Admin.Configuration.Settings.Catalog.UseAjaxCatalogProductsLoading.Hint"] = "Check to load products asynchronously (applicable to 'paging', 'filtering', 'view modes') on catalog pages.",
            ["Admin.Catalog.Categories.Fields.PriceRangeFiltering"] = "Price range filtering",
            ["Admin.Catalog.Categories.Fields.PriceRangeFiltering.Hint"] = "Check to enable the price range filtering.",
            ["Admin.Catalog.Manufacturers.Fields.PriceRangeFiltering"] = "Price range filtering",
            ["Admin.Catalog.Manufacturers.Fields.PriceRangeFiltering.Hint"] = "Check to enable the price range filtering.",
            ["Admin.Vendors.Fields.PriceRangeFiltering"] = "Price range filtering",
            ["Admin.Vendors.Fields.PriceRangeFiltering.Hint"] = "Check to enable the price range filtering.",
            ["Admin.Configuration.Settings.Catalog.SearchPagePriceRangeFiltering"] = "Search page. Price range filtering",
            ["Admin.Configuration.Settings.Catalog.SearchPagePriceRangeFiltering.Hint"] = "Check to enable the price range filtering on 'Search' page.",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagPriceRangeFiltering"] = "'Products by tag' page. Price range filtering",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagPriceRangeFiltering.Hint"] = "Check to enable the price range filtering on 'Products by tag' page.",
            ["Admin.Configuration.Settings.Catalog.EnableManufacturerFiltering"] = "Enable manufacturer filtering",
            ["Admin.Configuration.Settings.Catalog.EnableManufacturerFiltering.Hint"] = "Check to enable the manufacturer filtering on catalog pages.",
            ["Admin.Configuration.Settings.Catalog.EnablePriceRangeFiltering"] = "Enable price range filtering",
            ["Admin.Configuration.Settings.Catalog.EnablePriceRangeFiltering.Hint"] = "Check to enable the price range filtering on catalog pages.",
            ["Admin.Catalog.Categories.Fields.PriceFrom"] = "Price 'from'",
            ["Admin.Catalog.Categories.Fields.PriceFrom.Hint"] = "Enter the price 'from'.",
            ["Admin.Catalog.Categories.Fields.PriceFrom.GreaterThanOrEqualZero"] = "The price 'from' should be greater than or equal '0'.",
            ["Admin.Catalog.Categories.Fields.PriceTo"] = "Price 'to'",
            ["Admin.Catalog.Categories.Fields.PriceTo.Hint"] = "Enter the price 'to'.",
            ["Admin.Catalog.Categories.Fields.PriceTo.GreaterThanZeroOrPriceFrom"] = "The price 'to' should be greater than '{0}'.",
            ["Admin.Catalog.Manufacturers.Fields.PriceFrom"] = "Price 'from'",
            ["Admin.Catalog.Manufacturers.Fields.PriceFrom.Hint"] = "Enter the price 'from'.",
            ["Admin.Catalog.Manufacturers.Fields.PriceFrom.GreaterThanOrEqualZero"] = "The price 'from' should be greater than or equal '0'.",
            ["Admin.Catalog.Manufacturers.Fields.PriceTo"] = "Price 'to'",
            ["Admin.Catalog.Manufacturers.Fields.PriceTo.Hint"] = "Enter the price 'to'.",
            ["Admin.Catalog.Manufacturers.Fields.PriceTo.GreaterThanZeroOrPriceFrom"] = "The price 'to' should be greater than '{0}'.",
            ["Admin.Configuration.Settings.Catalog.SearchPagePriceFrom"] = "Search page. Price 'from'",
            ["Admin.Configuration.Settings.Catalog.SearchPagePriceFrom.Hint"] = "Enter the price 'from' on 'Search' page.",
            ["Admin.Configuration.Settings.Catalog.SearchPagePriceFrom.GreaterThanOrEqualZero"] = "The price 'from' should be greater than or equal '0'.",
            ["Admin.Configuration.Settings.Catalog.SearchPagePriceTo"] = "Search page. Price 'to'",
            ["Admin.Configuration.Settings.Catalog.SearchPagePriceTo.Hint"] = "Enter the price 'to' on 'Search' page.",
            ["Admin.Configuration.Settings.Catalog.SearchPagePriceTo.GreaterThanZeroOrPriceFrom"] = "The price 'to' should be greater than '{0}'.",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagPriceFrom"] = "'Products by tag' page. Price 'from'",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagPriceFrom.Hint"] = "Enter the price 'from' on 'Products by tag' page.",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagPriceFrom.GreaterThanOrEqualZero"] = "The price 'from' should be greater than or equal '0'.",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagPriceTo"] = "'Products by tag' page. Price 'to'",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagPriceTo.Hint"] = "Enter the price 'to' on 'Products by tag' page.",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagPriceTo.GreaterThanZeroOrPriceFrom"] = "The price 'to' should be greater than '{0}'.",
            ["Admin.Vendors.Fields.PriceFrom"] = "Price 'from'",
            ["Admin.Vendors.Fields.PriceFrom.Hint"] = "Enter the price 'from'.",
            ["Admin.Vendors.Fields.PriceFrom.GreaterThanOrEqualZero"] = "The price 'from' should be greater than or equal '0'.",
            ["Admin.Vendors.Fields.PriceTo"] = "Price 'to'",
            ["Admin.Vendors.Fields.PriceTo.Hint"] = "Enter the price 'to'.",
            ["Admin.Vendors.Fields.PriceTo.GreaterThanZeroOrPriceFrom"] = "The price 'to' should be greater than '{0}'.",

            //#5209
            ["Admin.ShoppingCartType.StartDate.Hint"] = "The start date for the search (when a product was added to the cart).",
            ["Admin.ShoppingCartType.EndDate.Hint"] = "The end date for the search (when a product was added to the cart).",

            //#5206
            ["Admin.GiftCards.Fields.IsRecipientNotified.Hint"] = "Indicates whether the gift card recipient is notified by email. Click the \"Notify recipient\" button to send an email notification.",

            //#4939
            ["Admin.Configuration.Settings.GeneralCommon.Captcha.Instructions"] = "CAPTCHA is a program that can tell whether it is a human or a computer is trying to access your web site. SiteGeek uses <a href=\"http://www.google.com/recaptcha\" target=\"_blank\">reCAPTCHA</a> by Google. reCAPTCHA is a free service that protects your website from spam and abuse. reCAPTCHA uses an advanced risk analysis engine and adaptive challenges to keep automated software from engaging in abusive activities on your site. It does this while letting your valid users pass through with ease.",
            ["Admin.Configuration.AppSettings.EnvironmentVariablesWarning"] = "Warning! The current setting value is overridden in environment variables",

            //#16 #2909
            ["Admin.Configuration.Settings.Catalog.AttributeValueOutOfStockDisplayType"] = "Display type for attribute value when out of stock",
            ["Admin.Configuration.Settings.Catalog.AttributeValueOutOfStockDisplayType.Hint"] = "Select the display type for attribute value when an attribute combination is out of stock. Please note that the 'Allow only existing attribute combinations'option should be enabled for a product.",
            ["Products.ProductAttributes.DropdownList.DefaultItem"] = "Please select",
            ["Products.ProductAttributes.NotAvailable"] = "Not available",
            ["Enums.SiteGeek.Core.Domain.Catalog.AttributeValueOutOfStockDisplayType.Disable"] = "Disable",
            ["Enums.SiteGeek.Core.Domain.Catalog.AttributeValueOutOfStockDisplayType.AlwaysDisplay"] = "Always display",

            ["Checkout.PickupPoints.NullName"] = "Pickup",

            //#5400
            ["Admin.ContentManagement.Forums.Forum.Fields.Name.Required"] = "Forum name is required.",

            //#5475
            ["Admin.Orders.Fields.ShippingMethod.Hint"] = "A chosen shipping method for this order. You can manage shipping methods from Configuration > Shipping > Shipping providers.",

            //#5482
            ["Plugins.Tax.Avalara.Fields.GetTaxRateByAddressOnly"] = "Tax rates by address only",
            ["Plugins.Tax.Avalara.Fields.GetTaxRateByAddressOnly.Hint"] = "Determine whether to get tax rates by the address only. This may lead to not entirely accurate results (for example, when a customer is exempt to tax, or the product belongs to a tax category that has a specific rate), but it will significantly reduce the number of GetTax API calls. This applies only to tax rates in the catalog, on the checkout full information is always used in requests.",

            //#5349
            ["Admin.Configuration.Settings.Shipping.EstimateShippingCityNameEnabled"] = "Use a city name for estimate shipping",
            ["Admin.Configuration.Settings.Shipping.EstimateShippingCityNameEnabled.Hint"] = "Check to allow customers to enter a city name instead of zip postal code.",
            ["Shipping.EstimateShippingPopUp.City"] = "City",
            ["Shipping.EstimateShipping.City.Required"] = "City is required",

            //#5496
            ["Admin.Catalog.Categories.Fields.ManuallyPriceRange"] = "Enter price range manually",
            ["Admin.Catalog.Categories.Fields.ManuallyPriceRange.Hint"] = "Check to enter price range manually, otherwise the automatic calculation of price range is enabled (based on prices of available products). Set price range manually if you have complex discount rules.",
            ["Admin.Catalog.Manufacturers.Fields.ManuallyPriceRange"] = "Enter price range manually",
            ["Admin.Catalog.Manufacturers.Fields.ManuallyPriceRange.Hint"] = "Check to enter price range manually, otherwise the automatic calculation of price range is enabled (based on prices of available products). Set price range manually if you have complex discount rules.",
            ["Admin.Vendors.Fields.ManuallyPriceRange"] = "Enter price range manually",
            ["Admin.Vendors.Fields.ManuallyPriceRange.Hint"] = "Check to enter price range manually, otherwise the automatic calculation of price range is enabled (based on prices of available products). Set price range manually if you have complex discount rules.",
            ["Admin.Configuration.Settings.Catalog.SearchPageManuallyPriceRange"] = "Search page. Enter price range manually",
            ["Admin.Configuration.Settings.Catalog.SearchPageManuallyPriceRange.Hint"] = "Check to enter price range manually, otherwise the automatic calculation of price range is enabled on the 'Search' page (based on prices of available products). Set price range manually if you have complex discount rules.",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagManuallyPriceRange"] = "'Products by tag' page. Enter price range manually",
            ["Admin.Configuration.Settings.Catalog.ProductsByTagManuallyPriceRange.Hint"] = "Check to enter price range manually, otherwise the automatic calculation of price range is enabled on the 'Products by tag' page (based on prices of available products). Set price range manually if you have complex discount rules.",

            //#5696
            ["Admin.ContentManagement.MessageTemplates.List.SearchKeywords"] = "Search keywords",
            ["Admin.ContentManagement.MessageTemplates.List.SearchKeywords.Hint"] = "Keywords to search by name, body, or subject.",

            //New configurations to forward proxied headers
            ["Admin.Configuration.AppSettings.Hosting.ForwardedForHeaderName"] = "The header used to retrieve the originating client IP",
            ["Admin.Configuration.AppSettings.Hosting.ForwardedForHeaderName.Hint"] = "Specify a custom HTTP header name to determine the originating IP address (e.g., CF-Connecting-IP, X-ProxyUser-Ip).",
            ["Admin.Configuration.AppSettings.Hosting.ForwardedProtoHeaderName"] = "The header used to retrieve the value for the originating scheme",
            ["Admin.Configuration.AppSettings.Hosting.ForwardedProtoHeaderName.Hint"] = "Specify a custom HTTP header name for identifying the protocol (HTTP or HTTPS) that a client used to connect to your proxy or load balancer.",
            ["Admin.Configuration.AppSettings.Hosting.UseProxy"] = "Use proxy servers",
            ["Admin.Configuration.AppSettings.Hosting.UseProxy.Hint"] = "Enable this setting to apply forwarded headers to their matching fields on the current HTTP-request.",
            ["Admin.Configuration.AppSettings.Hosting.KnownProxies"] = "Addresses of known proxies",
            ["Admin.Configuration.AppSettings.Hosting.KnownProxies.Hint"] = "Specify a list of IP addresses (comma separated) to accept forwarded headers.",

            //#5618
            ["Admin.Configuration.Settings.GeneralCommon.EnableCssBundling.Hint"] = "Enable to combine (bundle) multiple CSS files into a single file. Do not enable if you're running SiteGeek in IIS virtual directory. And please note it could take up to two minutes for changes to existing files to be applied (when enabled).",
            ["Admin.Configuration.Settings.GeneralCommon.EnableJsBundling.Hint"] = "Enable to combine (bundle) multiple JavaScript files into a single file. And please note it could take up to two minutes for changes to existing files to be applied (when enabled).",

            //#4880
            ["Admin.Configuration.AppSettings.Common.ServeUnknownFileTypes"] = "Serve unknown types of static files",
            ["Admin.Configuration.AppSettings.Common.ServeUnknownFileTypes.Hint"] = "Enable this setting to serve files that are in the .well-known directory without a recognized content-type",

            //#5532
            ["Admin.Configuration.Languages.CLDR.Warning"] = "Please make sure the appropriate CLDR package is installed for this culture. You can set CLDR for the specified culture on the <a href=\"{0}\" target=\"_blank\">General Settings page, Localization tab</a>.",

            //#4325
            ["Admin.Common.Alert.NothingSelected"] = "Please select at least one record.",

            //#5316
            ["Account.Login.AlreadyLogin"] = "You are already logged in as {0}. You may log in with another account.",

            //#5511
            ["Admin.Configuration.AppSettings.Data"] = "Data configuration",
            ["Admin.Configuration.AppSettings.Data.ConnectionString"] = "Connection string",
            ["Admin.Configuration.AppSettings.Data.ConnectionString.Hint"] = "Sets a connection string.",
            ["Admin.Configuration.AppSettings.Data.DataProvider"] = "Data provider",
            ["Admin.Configuration.AppSettings.Data.DataProvider.Hint"] = "Sets a data provider.",
            ["Admin.Configuration.AppSettings.Data.SQLCommandTimeout"] = "SQL command timeout",
            ["Admin.Configuration.AppSettings.Data.SQLCommandTimeout.Hint"] = "Gets or sets the wait time (in seconds) before terminating the attempt to execute a command and generating an error. By default, timeout isn't set and a default value for the current provider used. Set 0 to use infinite timeout.",
            ["Admin.Configuration.AppSettings.Description"] = "Configuration in ASP.NET Core is performed using a different configuration providers (e.g. external appsettings.json configuration file, environment variables, etc). These settings are used when the application is launched, so after editing them, the application will be restarted. You can find a detailed description of all configuration parameters in <a href=\"{0}\" target=\"_blank\">our documentation</a>. Please note that changing the values here will overwrite the external appsettings.json file, settings from other configuration providers will not be affected.",
            ["Enums.SiteGeek.Data.DataProviderType.Unknown"] = "Unknown",
            ["Enums.SiteGeek.Data.DataProviderType.SqlServer"] = "Microsoft SQL Server",
            ["Enums.SiteGeek.Data.DataProviderType.MySql"] = "MySQL",
            ["Enums.SiteGeek.Data.DataProviderType.PostgreSQL"] = "PostgreSQL",

            //#5838
            ["Admin.Configuration.Languages.NeedRestart"] = "Since language cultures are loaded only when the application is starting, you have to restart the application for it to work correctly once the language is changed.",

            //#5155
            ["Admin.System.Warnings.PluginNotInstalled"] = "You haven't installed the following plugin(s)",
            ["Admin.System.Warnings.PluginNotInstalled.HelpText"] = "You may delete the plugins you don't use in order to increase startup time",

            ["Admin.Catalog.Products.ProductAttributes.Attributes.Values.AlreadyExistsInCombination"] = "This attribute value cannot be removed because it is already used in this combination: {0}.",

            //#5162
            ["Admin.ContentManagement.MessageTemplates.Description.ShipmentDelivered.CustomerNotification"] = "This message template is used to notify a customer that the shipment of the certain order is delivered.",
            ["Admin.ContentManagement.MessageTemplates.Description.ShipmentReadyForPickup.CustomerNotification"] = "This message template is used to notify a customer that the shipment of the certain order is ready for pickup.",
            ["Admin.ContentManagement.MessageTemplates.Description.ShipmentSent.CustomerNotification"] = "This message template is used to notify a customer that the shipment of the certain order is sent.",
            ["Admin.Orders.Shipments.CanMarkAsReadyForPickup"] = "Ready for pickup",
            ["Admin.Orders.Shipments.CanMarkAsReadyForPickup.Hint"] = "Check to apply current date to shipment.",
            ["Admin.Orders.Shipments.DateNotAvailable"] = "-",
            ["Admin.Orders.Shipments.List.LoadNotReadyForPickup"] = "Load not ready for pickup",
            ["Admin.Orders.Shipments.List.LoadNotReadyForPickup.Hint"] = "Load only not ready for pickup shipments.",
            ["Admin.Orders.Shipments.PickupInStore"] = "Pickup from store",
            ["Admin.Orders.Shipments.ReadyForPickupDate"] = "Date ready for pickup",
            ["Admin.Orders.Shipments.ReadyForPickupDate.Button"] = "Set as ready for pickup",
            ["Admin.Orders.Shipments.ReadyForPickupDate.EnterUtc"] = "Date and time should be entered in Coordinated Universal Time (UTC)",
            ["Admin.Orders.Shipments.ReadyForPickupDate.Hint"] = "The date this shipment was ready for pickup.",
            ["Admin.Orders.Shipments.ReadyForPickupDate.NotYet"] = "Not yet",
            ["Admin.Orders.Shipments.ReadyForPickupSelected"] = "Set as ready for pickup (selected)",
            ["Order.Shipments.ReadyForPickupDate"] = "Date ready for pickup",
            ["Order.Shipments.ReadyForPickupDate.NotYet"] = "Not yet",
            ["Admin.Orders.Shipments.Products.QtyReadyForPickup"] = "Qty ready for pickup",
            ["Admin.Orders.Shipments.Products.QtyToPickup"] = "Qty to pickup",

            //#5042
            ["Admin.Help.Documentation"] = "Documentation",
            ["Admin.Help.SolutionPartners"] = "Solution partners",

            //#2061
            ["Admin.ReturnRequests.QuantityReturnedToStock"] = "{0} item(s) have been successfully returned to the stock.",
            ["Admin.ReturnRequests.Fields.ReturnedQuantity"] = "Quantity returned to stock",
            ["Admin.ReturnRequests.Fields.ReturnedQuantity.Hint"] = "The quantity already returned to stock.",
            ["Admin.ReturnRequests.Fields.ReturnedQuantity.CannotBeLessThanQuantityAlreadyReturned"] = "The quantity to be returned to stock cannot be less than quantity already returned: {0}.",
            ["Admin.ReturnRequests.Fields.ReturnedQuantity.MustBeEqualOrGreaterThanZero"] = "The quantity to be returned to stock must be equal or greater than zero.",
            ["Admin.ReturnRequests.Fields.ReturnedQuantity.MustBeLessOrEqualQuantityField"] = "The quantity to be returned to stock must be less or equal the quantity field: {0}.",
            ["Admin.ReturnRequests.Fields.Quantity.MustBeEqualOrGreaterThanReturnedQuantityField"] = "The quantity must be equal or greater than the quantity to be returned to stock: {0}.",
            ["Admin.ReturnRequests.Fields.Quantity.Required"] = "The quantity is required.",

            //#5551
            ["Admin.Configuration.Settings.Catalog.EnableSpecificationAttributeFiltering"] = "Enable specification attribute filtering",
            ["Admin.Configuration.Settings.Catalog.EnableSpecificationAttributeFiltering.Hint"] = "Check to enable the specification attribute filtering on catalog pages.",

            //#5952
            ["Admin.Catalog.Products.Fields.ShortDescription.Hint"] = "Short description is the text that is displayed in product list i.e. category / manufacturer pages.",

            //#5654
            ["Admin.Configuration.Settings.GeneralCommon.SeoFriendlyUrlsForLanguagesEnabled.Warning"] = "Attention! The changes will take effect only after the application is restarted.",

            //#5204
            ["Admin.Configuration.Settings.Shipping.ShippingSorting"] = "Sort shipping methods by",
            ["Admin.Configuration.Settings.Shipping.ShippingSorting.Hint"] = "Select the field to sort shipping methods by.",
            ["Enums.SiteGeek.Core.Domain.Shipping.ShippingSortingEnum.Position"] = "Position",
            ["Enums.SiteGeek.Core.Domain.Shipping.ShippingSortingEnum.ShippingCost"] = "Shipping Cost",
            //#5138
            ["PDFInvoice.FileName"] = "order",

            //#5834
            ["Admin.Configuration.AppSettings.WebOptimizer"] = "Bundling & minimization",
            ["Admin.Configuration.AppSettings.WebOptimizer.EnableDiskCache"] = "Enable disk cache",
            ["Admin.Configuration.AppSettings.WebOptimizer.EnableDiskCache.Hint"] = "Check to store assets on disk.",
            ["Admin.Configuration.AppSettings.WebOptimizer.CacheDirectory"] = "Cache directory",
            ["Admin.Configuration.AppSettings.WebOptimizer.CacheDirectory.Hint"] = "Path of the directory where assets will be stored if disk cache is enabled.",
            ["Admin.Configuration.AppSettings.WebOptimizer.JavaScriptBundleSuffix"] = "Suffix of JavaScript bundle files",
            ["Admin.Configuration.AppSettings.WebOptimizer.JavaScriptBundleSuffix.Hint"] = "Enter the key that will be put to the end of the bundle name.",
            ["Admin.Configuration.AppSettings.WebOptimizer.CssBundleSuffix"] = "Suffix of style bundle files",
            ["Admin.Configuration.AppSettings.WebOptimizer.CssBundleSuffix.Hint"] = "Enter the key that will be put to the end of the bundle name.",

            //#4905
            ["Admin.Configuration.Settings.RewardPoints.MaximumRedeemedRate"] = "Maximum redeemed rate",
            ["Admin.Configuration.Settings.RewardPoints.MaximumRedeemedRate.Hint"] = "Limit the maximum order total that could be paid by reward points (in percent). For example, if set to 0.6, then only 60% of order total could be paid using reward points, but not more than the 'Maximum reward points to use per order'. Set to 0 if you do not want to use this setting.",
            ["Checkout.UseRewardPoints"] = "Use my reward points, {0} of {1} reward points ({2}) available for this order",

            //#6007
            ["Admin.System.Templates.NotDeleteOnlyOne"] = "It's not allowed to delete the only one template.",

            //#6034
            ["Checkout.EditAddress"] = "Edit address",

            //#6052
            ["Account.Login.NewCustomerText"] = "By creating an account on our website, you will be able to shop faster, be up to date on an order's status, and keep track of the orders you have previously made.",

            ["Permission.SalesSummaryReport"] = "Admin area. Access sales summary report",
            ["Permission.ManageAppSettings"] = "Admin area. Manage App Setting",
            ["Permission.ManageExternalAuthenticationMethods"] = "Admin area. Manage External Authentication Methods",
            ["Permission.ManageMultifactorAuthenticationMethods"] = "Admin area. Manage Multifactor Authentication Methods",
            ["Permission.AccessProfiling"] = "Public store. Access MiniProfiler results",

            //#3075
            ["Admin.Configuration.Settings.Catalog.AllowCustomersToSearchWithCategoryName"] = "Allow customers to search with category name",
            ["Admin.Configuration.Settings.Catalog.AllowCustomersToSearchWithCategoryName.Hint"] = "Check to allow customers to search with category name.",
            ["Admin.Configuration.Settings.Catalog.AllowCustomersToSearchWithManufacturerName"] = "Allow customers to search with manufacturer name",
            ["Admin.Configuration.Settings.Catalog.AllowCustomersToSearchWithManufacturerName.Hint"] = "Check to allow customers to search with manufacturer name.",

            //#3997
            ["Admin.Configuration.Settings.GeneralCommon.InstagramLink"] = "Instagram URL",
            ["Admin.Configuration.Settings.GeneralCommon.InstagramLink.Hint"] = "Specify your Instagram page URL. Leave empty if you have no such page.",

            ["Footer.FollowUs.Instagram"] = "Instagram",

            //#5802
            ["Admin.Configuration.Settings.GeneralCommon.BlockTitle.CustomHtml"] = "Custom HTML",
            ["Admin.Configuration.Settings.GeneralCommon.FooterCustomHtml"] = "Footer custom HTML",
            ["Admin.Configuration.Settings.GeneralCommon.FooterCustomHtml.Hint"] = "Enter custom HTML here for footer section.",
            ["Admin.Configuration.Settings.GeneralCommon.HeaderCustomHtml"] = "Header custom HTML",
            ["Admin.Configuration.Settings.GeneralCommon.HeaderCustomHtml.Hint"] = "Enter custom HTML here for header section.",

            //#5604
            ["Admin.Configuration.Settings.Order.ShowProductThumbnailInOrderDetailsPage"] = "Show product thumbnail in order details page",
            ["Admin.Configuration.Settings.Order.ShowProductThumbnailInOrderDetailsPage.Hint"] = "Check to show product thumbnail in order details page.",
            ["Admin.Configuration.Settings.Media.OrderThumbPictureSize"] = "Order thumbnail image size",
            ["Admin.Configuration.Settings.Media.OrderThumbPictureSize.Hint"] = "The default size (pixels) for product thumbnail images on the order details page.",
            ["Order.Product(s).Image"] = "Image",

            //#3777
            ["ActivityLog.ExportCategories"] = "{0} categories were exported",
            ["ActivityLog.ExportCustomers"] = "{0} customers were exported",
            ["ActivityLog.ExportManufacturers"] = "{0} manufacturers were exported",
            ["ActivityLog.ExportOrders"] = "{0} orders were exported",
            ["ActivityLog.ExportProducts"] = "{0} products were exported",
            ["ActivityLog.ExportStates"] = "{0} states and provinces were exported",
            ["ActivityLog.ExportNewsLetterSubscriptions"] = "{0} newsletter subscriptions were exported",
            ["ActivityLog.ImportNewsLetterSubscriptions"] = "{0} newsletter subscriptions were imported",

            //#5947
            ["Admin.Customers.Customers.List.SearchLastActivityFrom"] = "Last activity from",
            ["Admin.Customers.Customers.List.SearchLastActivityFrom.Hint"] = "The last activity from date for the search.",
            ["Admin.Customers.Customers.List.SearchLastActivityTo"] = "Last activity to",
            ["Admin.Customers.Customers.List.SearchLastActivityTo.Hint"] = "The last activity to date for the search.",
            ["Admin.Customers.Customers.List.SearchRegistrationDateFrom"] = "Registration date from",
            ["Admin.Customers.Customers.List.SearchRegistrationDateFrom.Hint"] = "The registration from date for the search.",
            ["Admin.Customers.Customers.List.SearchRegistrationDateTo"] = "Registration date to",
            ["Admin.Customers.Customers.List.SearchRegistrationDateTo.Hint"] = "The registration to date for the search.",

            //#5313
            ["ActivityLog.ImportOrders"] = "{0} orders were imported",
            ["Admin.Orders.Import.CustomersDontExist"] = "Customers with the following GUIDs don't exist: {0}",
            ["Admin.Orders.Import.ProductsDontExist"] = "Products with the following SKUs don't exist: {0}",
            ["Admin.Orders.Imported"] = "Orders have been imported successfully.",
            ["Admin.Orders.List.ImportFromExcelTip"] = "Imported orders are distinguished by order GUID. If the order GUID already exists, then its details will be updated.",

            //#1933
            ["Admin.Configuration.Settings.Catalog.DisplayAllPicturesOnCatalogPages"] = "Display all pictures on catalog pages",
            ["Admin.Configuration.Settings.Catalog.DisplayAllPicturesOnCatalogPages.Hint"] = "Check to display all pictures on catalog pages.",

            //#3511
            ["Admin.Configuration.Settings.Catalog.NewProductsAllowCustomersToSelectPageSize"] = "'New products' page. Allow customers to select page size",
            ["Admin.Configuration.Settings.Catalog.NewProductsAllowCustomersToSelectPageSize.Hint"] = "'New products' page. Check to allow customers to select the page size from a predefined list of options.",
            ["Admin.Configuration.Settings.Catalog.NewProductsPageSizeOptions"] = "'New products' page. Page size options",
            ["Admin.Configuration.Settings.Catalog.NewProductsPageSizeOptions.Hint"] = "'New products' page. Comma separated list of page size options (e.g. 10, 5, 15, 20). First option is the default page size if none are selected.",

            //#5123
            ["Admin.Catalog.Products.Pictures.Fields.Picture.Hint"] = "You can choose multiple images to upload at once. If the picture size exceeds your stores max image size setting, it will be automatically resized.",
            ["Common.FileUploader.Upload.Files"] = "Upload files",

            //#5809
            ["Admin.Configuration.Settings.Gdpr.DeleteInactiveCustomersAfterMonths"] = "Delete inactive customers after months",
            ["Admin.Configuration.Settings.Gdpr.DeleteInactiveCustomersAfterMonths.Hint"] = "Enter the number of months after which the customers and their personal data will be deleted.",

            //#29
            ["Admin.Configuration.Settings.Catalog.DisplayFromPrices"] = "Display 'From' prices",
            ["Admin.Configuration.Settings.Catalog.DisplayFromPrices.Hint"] = "Check to display 'From' prices on catalog pages. This will display the minimum possible price of a product based on price adjustments of attributes and combinations instead of the fixed base price. If enabled, it is also recommended to enable setting 'Cache product prices'. But please note that it can affect performance if you use some complex discounts, discount requirement rules, etc.",

            //#5089
            ["Products.Availability.LowStock"] = "Low stock",
            ["Products.Availability.LowStockWithQuantity"] = "{0} low stock",
            ["Admin.Catalog.Products.Fields.LowStockActivity.Hint"] = "Action to be taken when your current stock quantity falls below (reaches) the 'Minimum stock quantity'. Activation of the action will occur only after an order is placed. If the value is 'Nothing', the product detail page will display a low-stock message in public store.",

            //#6101
            ["Admin.System.Warnings.PluginNotInstalled.HelpText"] = "You may delete the plugins you don't use in order to decrease startup time",

            //#6182
            ["Admin.Configuration.Settings.GeneralCommon.CaptchaShowOnCheckoutPageForGuests"] = "Show on checkout page for guests",
            ["Admin.Configuration.Settings.GeneralCommon.CaptchaShowOnCheckoutPageForGuests.Hint"] = "Check to show CAPTCHA on checkout page for guests.",

            //#6111
            ["Admin.ReturnRequests.Fields.ReturnedQuantity.Hint"] = "The quantity to be returned to the stock.",

            //#7
            ["Admin.Catalog.Products.Multimedia"] = "Multimedia",
            ["Admin.Catalog.Products.Multimedia.Videos"] = "Videos",
            ["Admin.Catalog.Products.Multimedia.Videos.SaveBeforeEdit"] = "You need to save the product before you can upload videos for this product page.",
            ["Admin.Catalog.Products.Multimedia.Videos.AddNew"] = "Add a new video",
            ["Admin.Catalog.Products.Multimedia.Videos.Alert.VideoAdd"] = "Failed to add product video.",
            ["Admin.Catalog.Products.Multimedia.Videos.Alert.VideoUpdate"] = "Failed to update product video.",
            ["Admin.Catalog.Products.Multimedia.Videos.Fields.DisplayOrder"] = "Display order",
            ["Admin.Catalog.Products.Multimedia.Videos.Fields.DisplayOrder.Hint"] = "Display order of the video. 1 represents the top of the list.",
            ["Admin.Catalog.Products.Multimedia.Videos.Fields.Preview"] = "Preview",
            ["Admin.Catalog.Products.Multimedia.Videos.Fields.VideoUrl"] = "Embed video URL",
            ["Admin.Catalog.Products.Multimedia.Videos.Fields.VideoUrl.Hint"] = "Specify the URL path to the video.",
            ["Admin.Catalog.Products.Multimedia.Videos.AddButton"] = "Add product video",
            ["Admin.Catalog.Products.Copy.CopyMultimedia"] = "Copy multimedia",
            ["Admin.Catalog.Products.Copy.CopyMultimedia.Hint"] = "Check to copy the images and videos.",

            //#6115
            ["Admin.Configuration.Settings.Catalog.ShowShortDescriptionOnCatalogPages"] = "Show short description on catalog pages",
            ["Admin.Configuration.Settings.Catalog.ShowShortDescriptionOnCatalogPages.Hint"] = "Check to show product short description on catalog pages.",

            //#5905
            ["Admin.ContentManagement.MessageTemplates.List.IsActive"] = "Is active",
            ["Admin.ContentManagement.MessageTemplates.List.IsActive.ActiveOnly"] = "Active only",
            ["Admin.ContentManagement.MessageTemplates.List.IsActive.All"] = "All",
            ["Admin.ContentManagement.MessageTemplates.List.IsActive.Hint"] = "Search by a \"IsActive\" property.",
            ["Admin.ContentManagement.MessageTemplates.List.IsActive.InactiveOnly"] = "Inactive only",

            //#6062
            ["Account.CustomerAddresses.Added"] = "The new address has been added successfully.",
            ["Account.CustomerAddresses.Updated"] = "The address has been updated successfully.",
            ["Account.CustomerInfo.Updated"] = "The customer info has been updated successfully.",

            //#385
            ["Admin.Configuration.Settings.Catalog.ProductUrlStructureType"] = "Product URL structure type",
            ["Admin.Configuration.Settings.Catalog.ProductUrlStructureType.Hint"] = "Select the product URL structure type (e.g. '/product-seo-name' or '/category-seo-name/product-seo-name' or '/manufacturer-seo-name/product-seo-name').",
            ["Enums.SiteGeek.Core.Domain.Catalog.ProductUrlStructureType.CategoryProduct"] = "/Category/Product",
            ["Enums.SiteGeek.Core.Domain.Catalog.ProductUrlStructureType.ManufacturerProduct"] = "/Manufacturer/Product",
            ["Enums.SiteGeek.Core.Domain.Catalog.ProductUrlStructureType.Product"] = "/Product",

            //#5261
            ["Admin.Configuration.Settings.GeneralCommon.BlockTitle.RobotsTxt"] = "robots.txt",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsAdditionsInstruction"] = "You also may extend the robots.txt data by adding the {0} file to the wwwroot directory of your site.",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsAdditionsRules"] = "Additions rules",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsAdditionsRules.Hint"] = "Enter additional rules for the robots.txt file.",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsAllowSitemapXml"] = "Allow sitemap.xml",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsAllowSitemapXml.Hint"] = "Check to allow robots to access the sitemap.xml file.",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsCustomFileExists"] = "robots.txt file data overridden by {0} file in site root.",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsDisallowLanguages"] = "Disallow languages",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsDisallowLanguages.Hint"] = "The list of languages to disallow.",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsDisallowPaths"] = "Disallow paths",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsDisallowPaths.Hint"] = "The list of paths to disallow.",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsLocalizableDisallowPaths"] = "Localizable disallow paths",
            ["Admin.Configuration.Settings.GeneralCommon.RobotsLocalizableDisallowPaths.Hint"] = "The list of localizable paths to disallow.",

            //#5753
            ["Admin.Configuration.Settings.Media.ProductDefaultImage"] = "Default image",
            ["Admin.Configuration.Settings.Media.ProductDefaultImage.Hint"] = "Upload a picture to be used as the default image. If nothing is uploaded, {0} will be used.",

            ["Admin.Help.Training"] = "Training",

            //5607
            ["Admin.Configuration.Settings.CustomerUser.ForceMultifactorAuthentication.Hint"] = "Force activation of multi-factor authentication for customer roles specified in Access control list (at least one MFA provider must be active).",
            ["Permission.Authentication.EnableMultiFactorAuthentication"] = "Security. Enable Multi-factor authentication",

            //#3651
            ["Admin.ContentManagement.MessageTemplates.Description.OrderProcessing.CustomerNotification"] = "This message template is used to notify a customer that the certain order is processing. Orders can be viewed by a customer on the account page.",
            ["Admin.Configuration.Settings.Order.AttachPdfInvoiceToOrderProcessingEmail"] = "Attach PDF invoice (\"order processing\" email)",
            ["Admin.Configuration.Settings.Order.AttachPdfInvoiceToOrderProcessingEmail.Hint"] = "Check to attach PDF invoice to the \"order processing\" email sent to a customer.",

            //5705
            ["Admin.Promotions.Discounts.Fields.IsActive"] = "Is active",
            ["Admin.Promotions.Discounts.Fields.IsActive.Hint"] = "Indicating whether the discount is active.",
            ["Admin.Promotions.Discounts.List.IsActive"] = "Is Active",
            ["Admin.Promotions.Discounts.List.IsActive.ActiveOnly"] = "Active only",
            ["Admin.Promotions.Discounts.List.IsActive.All"] = "All",
            ["Admin.Promotions.Discounts.List.IsActive.Hint"] = "Search by \"IsActive\" property.",
            ["Admin.Promotions.Discounts.List.IsActive.InactiveOnly"] = "Inactive only",

            //#1961
            ["Admin.Configuration.Settings.Tax.EuVatEnabledForGuests"] = "EU VAT enabled for guests",
            ["Admin.Configuration.Settings.Tax.EuVatEnabledForGuests.Hint"] = "Check to enable EU VAT (the European Union Value Added Tax) for guest customers. They will have to enter it during the checkout at the billing address step.",
            ["Checkout.VatNumber"] = "VAT number",
            ["Checkout.VatNumber.Disabled"] = "VAT number can be entered (on the <a href=\"{0}\">customer info page</a>) and used only after registration",
            ["Checkout.VatNumber.Warning"] = "VAT number is {0}",

            //#4591
            ["Admin.Configuration.Stores.Fields.SslEnabled"] = "SSL",
            ["Admin.Configuration.Stores.Fields.SslEnabled.Hint"] = "SSL (Secure Socket Layer) is the standard security technology for establishing an encrypted connection between a web server and the browser. This ensures that all data exchanged between web server and browser arrives unchanged.",
            ["Admin.Configuration.Stores.Ssl.Enable"] = "Enable SSL",
            ["Admin.Configuration.Stores.Ssl.Disable"] = "Disable SSL",
            ["Admin.Configuration.Stores.Ssl.Updated"] = "The SSL setting has been successfully changed. Do not forget to synchronize the store URL with the current HTTP protocol.",

            ["Admin.Reports.SalesSummary.Vendor"] = "Vendor",
            ["Admin.Reports.SalesSummary.Vendor.Hint"] = "Search by a specific vendor.",

            //#6353
            ["Admin.Promotions.Discounts.Fields.CouponCode.Reserved"] = "The entered coupon code is already reserved for the discount '{0}'",

            //#6378
            ["Admin.Configuration.Settings.Media.AllowSVGUploads"] = "Allow SVG uploads in admin area",
            ["Admin.Configuration.Settings.Media.AllowSVGUploads.Hint"] = "Check to allow uploading of SVG files in admin area.",

            //#6396
            ["Admin.Catalog.Products.Fields.MinStockQuantity.Hint"] = "If you track inventory, you can perform a number of different actions when the current stock quantity falls below (reaches) your minimum stock quantity.",
            ["Admin.Catalog.Products.ProductAttributes.AttributeCombinations.Fields.MinStockQuantity.Hint"] = "If you track inventory by product attributes, you can perform a number of different actions when the current stock quantity falls below (reaches) your minimum stock quantity (e.g. Low stock report).",
            //#6213
            ["Admin.System.Maintenance.DeleteMinificationFiles"] = "Delete minification files",
            ["Admin.System.Maintenance.DeleteMinificationFiles.Text"] = "Clear the bundles directory.",
            ["Admin.System.Maintenance.DeleteMinificationFiles.TotalDeleted"] = "{0} files were deleted",

            //#6336
            ["Admin.Customers.Customers.RewardPoints.Fields.AddNegativePointsValidity"] = "Points validity is not allowed for point reduction.",

            //#6411
            ["Admin.StockQuantityHistory.Messages.ReadyForPickupByCustomer"] = "The stock quantity has been reduced when an order item of the order #{0} became a ready for pickup by customer",

            //4622
            ["Pdf.OrderDate"] = "Date",
            ["Pdf.Address.Company"] = "Company",
            ["Pdf.Address.Name"] = "Name",
            ["Pdf.Address.Phone"] = "Phone",
            ["Pdf.Address.Fax"] = "Fax",
            ["Pdf.Address"] = "Address",
            ["Pdf.Address2"] = "Address 2",
            ["Pdf.Address.VATNumber"] = "VAT number",
            ["Pdf.BillingInformation"] = "Billing Information",
            ["Pdf.ShippingInformation"] = "Shipping Information",
            ["Pdf.OrderNotes"] = "Order notes",
            ["Pdf.Address.PaymentMethod"] = "Payment method",
            ["Pdf.Address.ShippingMethod"] = "Shipping method",
            ["Pdf.Shipment"] = "Shipment",
            ["Pdf.Order"] = "Order",
            ["Pdf.Shipping"] = "Shipping",
            ["Pdf.SubTotal"] = "Sub-total",
            ["Pdf.Discount"] = "Discount",
            ["Pdf.OrderTotal"] = "Order total",
            ["Pdf.PaymentMethodAdditionalFee"] = "Payment Method Additional Fee",
            ["Pdf.PickupPoint"] = "Pickup point",
            ["Pdf.Tax"] = "Tax",

            //#43
            ["Admin.Configuration.Stores.Info"] = "Info",

            //5701
            ["Admin.Configuration.AppSettings.Common.UseAutofac"] = "Use Autofac IoC",
            ["Admin.Configuration.AppSettings.Common.UseAutofac.Hint"] = "The value indicating whether to use Autofac IoC container. If disabled, then the default .Net IoC container will be used.",

            //6669
            ["Admin.Catalog.Products.SpecificationAttributes.NameFormat"] = "{0} >> {1}",

            //#6676
            ["RewardPoints.Expired"] = "Unused reward points from {0} have expired",

            ["Shipping.FixedByWeightByTotal.AddRecord"] = "Add record",
            ["Shipping.FixedByWeightByTotal.Fields.AdditionalFixedCost"] = "Additional fixed cost",
            ["Shipping.FixedByWeightByTotal.Fields.AdditionalFixedCost.Hint"] = "Specify an additional fixed cost per shopping cart for this option. Set to 0 if you don't want an additional fixed cost to be applied.",
            ["Shipping.FixedByWeightByTotal.Fields.StateProvince"] = "StateProvince",
            ["Shipping.FixedByWeightByTotal.Fields.StateProvince.Hint"] = "If an asterisk is selected, then this shipping rate will apply to all customers, regardless of the stateProvince.",
            ["Shipping.FixedByWeightByTotal.Fields.DataHtml"] = "Data",
            ["Shipping.FixedByWeightByTotal.Fields.LimitMethodsToCreated"] = "Limit shipping methods to configured ones",
            ["Shipping.FixedByWeightByTotal.Fields.LimitMethodsToCreated.Hint"] = "If you check this option, then your customers will be limited to shipping options configured here. Otherwise, they'll be able to choose any existing shipping options even they are not configured here (zero shipping fee in this case).",
            ["Shipping.FixedByWeightByTotal.Fields.LowerWeightLimit"] = "Lower weight limit",
            ["Shipping.FixedByWeightByTotal.Fields.LowerWeightLimit.Hint"] = "Lower weight limit. This field can be used for \"per extra weight unit\" scenarios.",
            ["Shipping.FixedByWeightByTotal.Fields.OrderSubtotalFrom"] = "Order subtotal from",
            ["Shipping.FixedByWeightByTotal.Fields.OrderSubtotalFrom.Hint"] = "Order subtotal from.",
            ["Shipping.FixedByWeightByTotal.Fields.OrderSubtotalTo"] = "Order subtotal to",
            ["Shipping.FixedByWeightByTotal.Fields.OrderSubtotalTo.Hint"] = "Order subtotal to.",
            ["Shipping.FixedByWeightByTotal.Fields.PercentageRateOfSubtotal"] = "Charge percentage (of subtotal)",
            ["Shipping.FixedByWeightByTotal.Fields.PercentageRateOfSubtotal.Hint"] = "Charge percentage (of subtotal).",
            ["Shipping.FixedByWeightByTotal.Fields.Rate"] = "Rate",
            ["Shipping.FixedByWeightByTotal.Fields.RatePerWeightUnit"] = "Rate per weight unit",
            ["Shipping.FixedByWeightByTotal.Fields.RatePerWeightUnit.Hint"] = "Rate per weight unit.",
            ["Shipping.FixedByWeightByTotal.Fields.ShippingMethod"] = "Shipping method",
            ["Shipping.FixedByWeightByTotal.Fields.ShippingMethod.Hint"] = "Choose shipping method.",
            ["Shipping.FixedByWeightByTotal.Fields.City"] = "State / province",
            ["Shipping.FixedByWeightByTotal.Fields.City.Hint"] = "If an asterisk is selected, then this shipping rate will apply to all customers from the given stateProvince, regardless of the state.",
            ["Shipping.FixedByWeightByTotal.Fields.Store"] = "Store",
            ["Shipping.FixedByWeightByTotal.Fields.Store.Hint"] = "If an asterisk is selected, then this shipping rate will apply to all stores.",
            ["Shipping.FixedByWeightByTotal.Fields.TransitDays"] = "Transit days",
            ["Shipping.FixedByWeightByTotal.Fields.TransitDays.Hint"] = "The number of days of delivery of the goods.",
            ["Shipping.FixedByWeightByTotal.Fields.Warehouse"] = "Warehouse",
            ["Shipping.FixedByWeightByTotal.Fields.Warehouse.Hint"] = "If an asterisk is selected, then this shipping rate will apply to all warehouses.",
            ["Shipping.FixedByWeightByTotal.Fields.WeightFrom"] = "Order weight from",
            ["Shipping.FixedByWeightByTotal.Fields.WeightFrom.Hint"] = "Order weight from.",
            ["Shipping.FixedByWeightByTotal.Fields.WeightTo"] = "Order weight to",
            ["Shipping.FixedByWeightByTotal.Fields.WeightTo.Hint"] = "Order weight to.",
            ["Shipping.FixedByWeightByTotal.Fields.Zip"] = "Zip",
            ["Shipping.FixedByWeightByTotal.Fields.Zip.Hint"] = "Zip / postal code. If zip is empty, then this shipping rate will apply to all customers from the given stateProvince or state, regardless of the zip code.",
            ["Shipping.FixedByWeightByTotal.Fixed"] = "Fixed Rate",
            ["Shipping.FixedByWeightByTotal.Formula"] = "Formula to calculate rates",
            ["Shipping.FixedByWeightByTotal.Formula.Value"] = "[additional fixed cost] + ([order total weight] - [lower weight limit]) * [rate per weight unit] + [order subtotal] * [charge percentage]",
            ["Shipping.FixedByWeightByTotal.ShippingByWeight"] = "By Weight"

        }, languageId);

        #endregion

        #region Rename locales

        this.RenameLocales(new Dictionary<string, string>
        {
            ["Admin.Catalog.Attributes.SpecificationAttributes.Added"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Added",
            ["Admin.Catalog.Attributes.SpecificationAttributes.AddNew"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.AddNew",
            ["Admin.Catalog.Attributes.SpecificationAttributes.BackToList"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.BackToList",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Deleted"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Deleted",
            ["Admin.Catalog.Attributes.SpecificationAttributes.EditAttributeDetails"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.EditAttributeDetails",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Fields.DisplayOrder"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.DisplayOrder",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Fields.DisplayOrder.Hint"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.DisplayOrder.Hint",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Fields.Name"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.Name",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Fields.Name.Hint"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.Name.Hint",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Fields.Name.Required"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Fields.Name.Required",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Info"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Info",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.AddNew"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.AddNew",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.EditOptionDetails"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.EditOptionDetails",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.ColorSquaresRgb"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.ColorSquaresRgb",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.ColorSquaresRgb.Hint"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.ColorSquaresRgb.Hint",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.DisplayOrder"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.DisplayOrder",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.DisplayOrder.Hint"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.DisplayOrder.Hint",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.EnableColorSquaresRgb"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.EnableColorSquaresRgb",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.EnableColorSquaresRgb.Hint"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.EnableColorSquaresRgb.Hint",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.Name"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.Name",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.Name.Hint"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.Name.Hint",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.Name.Required"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.Name.Required",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.Fields.NumberOfAssociatedProducts"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.NumberOfAssociatedProducts",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Options.SaveBeforeEdit"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.SaveBeforeEdit",
            ["Admin.Catalog.Attributes.SpecificationAttributes.Updated"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Updated",
            ["Admin.Catalog.Attributes.SpecificationAttributes.UsedByProducts"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.UsedByProducts",
            ["Admin.Catalog.Attributes.SpecificationAttributes.UsedByProducts.Product"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.UsedByProducts.Product",
            ["Admin.Catalog.Attributes.SpecificationAttributes.UsedByProducts.Published"] = "Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.UsedByProducts.Published",

            //#475
            ["Admin.Configuration.ExternalAuthenticationMethods.Fields.DisplayOrder"] = "Admin.Configuration.Authentication.ExternalMethods.Fields.DisplayOrder",
            ["Admin.Configuration.ExternalAuthenticationMethods.Fields.FriendlyName"] = "Admin.Configuration.Authentication.ExternalMethods.Fields.FriendlyName",
            ["Admin.Configuration.ExternalAuthenticationMethods.Fields.IsActive"] = "Admin.Configuration.Authentication.ExternalMethods.Fields.IsActive",
            ["Admin.Configuration.ExternalAuthenticationMethods.Fields.SystemName"] = "Admin.Configuration.Authentication.ExternalMethods.Fields.SystemName",
            ["Admin.Configuration.ExternalAuthenticationMethods.BackToList"] = "Admin.Configuration.Authentication.ExternalMethods.BackToList",
            ["Admin.Configuration.ExternalAuthenticationMethods.Configure"] = "Admin.Configuration.Authentication.ExternalMethods.Configure",
            ["Admin.Configuration.ExternalAuthenticationMethods"] = "Admin.Configuration.Authentication.ExternalMethods",
            ["Permission.ManageExternalAuthenticationMethods"] = "Permission.Authentication.ManageExternalMethods",

            //#4564
            ["SiteGeek.Web.Framework.Validators.MaxDecimal"] = "Admin.Common.Validation.Decimal.Max",

            //#5321
            ["Common.Wait..."] = "Common.Wait",

            //#5429
            ["Search.NoResultsText"] = "Catalog.Products.NoResult",

            //#5834
            ["Admin.Configuration.Settings.GeneralCommon.EnableJsBundling"] = "Admin.Configuration.AppSettings.WebOptimizer.EnableJavaScriptBundling",
            ["Admin.Configuration.Settings.GeneralCommon.EnableJsBundling.Hint"] = "Admin.Configuration.AppSettings.WebOptimizer.EnableJavaScriptBundling.Hint",
            ["Admin.Configuration.Settings.GeneralCommon.EnableCssBundling"] = "Admin.Configuration.AppSettings.WebOptimizer.EnableCssBundling",
            ["Admin.Configuration.Settings.GeneralCommon.EnableCssBundling.Hint"] = "Admin.Configuration.AppSettings.WebOptimizer.EnableCssBundling.Hint",

            //#6255
            ["Forum.BreadCrumb.HomeTitle"] = "Forum.Breadcrumb.HomeTitle",
            ["Forum.BreadCrumb.ForumHomeTitle"] = "Forum.Breadcrumb.ForumHomeTitle",
            ["Forum.BreadCrumb.ForumGroupTitle"] = "Forum.Breadcrumb.ForumGroupTitle",
            ["Forum.BreadCrumb.ForumTitle"] = "Forum.Breadcrumb.ForumTitle",
            ["Forum.BreadCrumb.TopicTitle"] = "Forum.Breadcrumb.TopicTitle",

            //#3511
            ["Admin.Configuration.Settings.Catalog.NewProductsNumber"] = "Admin.Configuration.Settings.Catalog.NewProductsPageSize",
            ["Admin.Configuration.Settings.Catalog.NewProductsNumber.Hint"] = "Admin.Configuration.Settings.Catalog.NewProductsPageSize.Hint",

            //#7
            ["Admin.Catalog.Products.Pictures"] = "Admin.Catalog.Products.Multimedia.Pictures",
            ["Admin.Catalog.Products.Pictures.AddNew"] = "Admin.Catalog.Products.Multimedia.Pictures.AddNew",
            ["Admin.Catalog.Products.Pictures.Alert.PictureAdd"] = "Admin.Catalog.Products.Multimedia.Pictures.Alert.PictureAdd",
            ["Admin.Catalog.Products.Pictures.Fields.DisplayOrder"] = "Admin.Catalog.Products.Multimedia.Pictures.Fields.DisplayOrder",
            ["Admin.Catalog.Products.Pictures.Fields.DisplayOrder.Hint"] = "Admin.Catalog.Products.Multimedia.Pictures.Fields.DisplayOrder.Hint",
            ["Admin.Catalog.Products.Pictures.Fields.OverrideAltAttribute"] = "Admin.Catalog.Products.Multimedia.Pictures.Fields.OverrideAltAttribute",
            ["Admin.Catalog.Products.Pictures.Fields.OverrideAltAttribute.Hint"] = "Admin.Catalog.Products.Multimedia.Pictures.Fields.OverrideAltAttribute.Hint",
            ["Admin.Catalog.Products.Pictures.Fields.OverrideTitleAttribute"] = "Admin.Catalog.Products.Multimedia.Pictures.Fields.OverrideTitleAttribute",
            ["Admin.Catalog.Products.Pictures.Fields.OverrideTitleAttribute.Hint"] = "Admin.Catalog.Products.Multimedia.Pictures.Fields.OverrideTitleAttribute.Hint",
            ["Admin.Catalog.Products.Pictures.Fields.Picture"] = "Admin.Catalog.Products.Multimedia.Pictures.Fields.Picture",
            ["Admin.Catalog.Products.Pictures.Fields.Picture.Hint"] = "Admin.Catalog.Products.Multimedia.Pictures.Fields.Picture.Hint",
            ["Admin.Catalog.Products.Copy.CopyImages"] = "Admin.Catalog.Products.Copy.CopyMultimedia",
            ["Admin.Catalog.Products.Copy.CopyImages.Hint"] = "Admin.Catalog.Products.Copy.CopyMultimedia.Hint",

            //#43
            ["Admin.Configuration.Settings.GeneralCommon.DefaultMetaDescription"] = "Admin.Configuration.Stores.Fields.DefaultMetaDescription",
            ["Admin.Configuration.Settings.GeneralCommon.DefaultMetaDescription.Hint"] = "Admin.Configuration.Stores.Fields.DefaultMetaDescription.Hint",
            ["Admin.Configuration.Settings.GeneralCommon.DefaultMetaKeywords"] = "Admin.Configuration.Stores.Fields.DefaultMetaKeywords",
            ["Admin.Configuration.Settings.GeneralCommon.DefaultMetaKeywords.Hint"] = "Admin.Configuration.Stores.Fields.DefaultMetaKeywords.Hint",
            ["Admin.Configuration.Settings.GeneralCommon.DefaultTitle"] = "Admin.Configuration.Stores.Fields.DefaultTitle",
            ["Admin.Configuration.Settings.GeneralCommon.DefaultTitle.Hint"] = "Admin.Configuration.Stores.Fields.DefaultTitle.Hint",
            ["Admin.Configuration.Settings.GeneralCommon.HomepageDescription"] = "Admin.Configuration.Stores.Fields.HomepageDescription",
            ["Admin.Configuration.Settings.GeneralCommon.HomepageDescription.Hint"] = "Admin.Configuration.Stores.Fields.HomepageDescription.Hint",
            ["Admin.Configuration.Settings.GeneralCommon.HomepageTitle"] = "Admin.Configuration.Stores.Fields.HomepageTitle",
            ["Admin.Configuration.Settings.GeneralCommon.HomepageTitle.Hint"] = "Admin.Configuration.Stores.Fields.HomepageTitle.Hint",

            //4622
            ["PDFInvoice.ProductName"] = "Pdf.Product.Name",
            ["PDFInvoice.SKU"] = "Pdf.Product.Sku",
            ["PDFInvoice.VendorName"] = "Pdf.Product.VendorName",
            ["PDFProductCatalog.Weight"] = "Pdf.Product.Weight",
            ["PDFInvoice.ProductPrice"] = "Pdf.Product.Price",
            ["PDFInvoice.ProductQuantity"] = "Pdf.Product.Quantity",
            ["PDFProductCatalog.StockQuantity"] = "Pdf.Product.StockQuantity",
            ["PDFInvoice.ProductTotal"] = "Pdf.Product.Total",
            ["PDFInvoice.RewardPoints"] = "Pdf.RewardPoints",
            ["PDFInvoice.TaxRate"] = "Pdf.TaxRate",
            ["PDFInvoice.GiftCardInfo"] = "Pdf.GiftCardInfo"


        }, languages, localizationService);

        #endregion
    }

    /// <summary>Collects the DOWN migration expressions</summary>
    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}