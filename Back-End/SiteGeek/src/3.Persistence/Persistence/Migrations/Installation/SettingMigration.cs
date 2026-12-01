using Application.Configuration;
using Application.Stores;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using FluentMigrator;
using Persistence.Migrations.Enums;
using SharedKernel.Defaults;
using SharedKernel.Enums;
using SharedKernel.Infrastructure;
using SharedKernel.Settings;
using SharedKernel.Settings.Catalog;
using SharedKernel.Settings.Common;
using SharedKernel.Settings.Customers;
using SharedKernel.Settings.Gdpr;
using SharedKernel.Settings.Media;
using SharedKernel.Settings.Messages;
using SharedKernel.Settings.Orders;
using SharedKernel.Settings.Security;
using SharedKernel.Settings.Seo;
using SharedKernel.Settings.Shipping;
using SharedKernel.Settings.Tax;

namespace Persistence.Migrations.Installation;

[SiteGeekUpdateMigration("2025/09/21 21:07:00:2551771", "4.40", UpdateMigrationType.Settings)]
public class SettingMigration : MigrationBase
{
    /// <summary>Collect the UP migration expressions</summary>
    public override void Up()
    {
        if (!DataSettingsManager.IsDatabaseInstalled())
            return;

        //do not use DI, because it produces exception on the installation process
        var settingRepository = EngineContext.Current.Resolve<IRepository<Setting>>();
        var settingService = EngineContext.Current.Resolve<ISettingService>();
        var storeService = EngineContext.Current.Resolve<IStoreService>();

        //#4904 External authentication errors logging
        var externalAuthenticationSettings = settingService.LoadSetting<ExternalAuthenticationSettings>();
        if (!settingService.SettingExists(externalAuthenticationSettings, settings => settings.LogErrors))
        {
            externalAuthenticationSettings.LogErrors = false;
            settingService.SaveSetting(externalAuthenticationSettings, settings => settings.LogErrors);
        }

        var multiFactorAuthenticationSettings = settingService.LoadSetting<MultiFactorAuthenticationSettings>();
        if (!settingService.SettingExists(multiFactorAuthenticationSettings, settings => settings.ForceMultifactorAuthentication))
        {
            multiFactorAuthenticationSettings.ForceMultifactorAuthentication = false;

            settingService.SaveSetting(multiFactorAuthenticationSettings, settings => settings.ForceMultifactorAuthentication);
        }

        //#5102 Delete Full-text settings
        settingRepository
            .Delete(setting => setting.Name == "commonsettings.usefulltextsearch" || setting.Name == "commonsettings.fulltextmode");

        //#4196
        settingRepository
            .Delete(setting => setting.Name == "commonsettings.scheduletaskruntimeout" ||
                               setting.Name == "commonsettings.staticfilescachecontrol" ||
                               setting.Name == "commonsettings.supportprevioussitegeekversions" ||
                               setting.Name == "securitysettings.pluginstaticfileextensionsBlacklist");

        //#5384
        var seoSettings = settingService.LoadSetting<SeoSettings>();
        foreach (var slug in SiteGeekSeoDefaults.ReservedUrlRecordSlugs)
        {
            if (!seoSettings.ReservedUrlRecordSlugs.Contains(slug))
                seoSettings.ReservedUrlRecordSlugs.Add(slug);
        }
        settingService.SaveSetting(seoSettings, settings => seoSettings.ReservedUrlRecordSlugs);

        //#3015
        var homepageTitleKey = $"{nameof(SeoSettings)}.HomepageTitle".ToLower();
        if (settingService.GetSettingByKey<string>(homepageTitleKey) == null)
            settingService.SetSetting(homepageTitleKey, settingService.GetSettingByKey<string>($"{nameof(SeoSettings)}.DefaultTitle"));

        var homepageDescriptionKey = $"{nameof(SeoSettings)}.HomepageDescription".ToLower();
        if (settingService.GetSettingByKey<string>(homepageDescriptionKey) == null)
            settingService.SetSetting(homepageDescriptionKey, "Your home page description");

        //#5210
        var adminAreaSettings = settingService.LoadSetting<AdminAreaSettings>();
        if (!settingService.SettingExists(adminAreaSettings, settings => settings.ShowDocumentationReferenceLinks))
        {
            adminAreaSettings.ShowDocumentationReferenceLinks = true;
            settingService.SaveSetting(adminAreaSettings, settings => settings.ShowDocumentationReferenceLinks);
        }

        //#4944
        var shippingSettings = settingService.LoadSetting<ShippingSettings>();
        if (!settingService.SettingExists(shippingSettings, settings => settings.RequestDelay))
        {
            shippingSettings.RequestDelay = 300;
            settingService.SaveSetting(shippingSettings, settings => settings.RequestDelay);
        }

        //#276 AJAX filters
        var catalogSettings = settingService.LoadSetting<CatalogSettings>();
        if (!settingService.SettingExists(catalogSettings, settings => settings.UseAjaxCatalogProductsLoading))
        {
            catalogSettings.UseAjaxCatalogProductsLoading = true;
            settingService.SaveSetting(catalogSettings, settings => settings.UseAjaxCatalogProductsLoading);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.EnableManufacturerFiltering))
        {
            catalogSettings.EnableManufacturerFiltering = true;
            settingService.SaveSetting(catalogSettings, settings => settings.EnableManufacturerFiltering);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.EnablePriceRangeFiltering))
        {
            catalogSettings.EnablePriceRangeFiltering = true;
            settingService.SaveSetting(catalogSettings, settings => settings.EnablePriceRangeFiltering);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.SearchPagePriceRangeFiltering))
        {
            catalogSettings.SearchPagePriceRangeFiltering = true;
            settingService.SaveSetting(catalogSettings, settings => settings.SearchPagePriceRangeFiltering);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.SearchPagePriceFrom))
        {
            catalogSettings.SearchPagePriceFrom = SiteGeekCatalogDefaults.DefaultPriceRangeFrom;
            settingService.SaveSetting(catalogSettings, settings => settings.SearchPagePriceFrom);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.SearchPagePriceTo))
        {
            catalogSettings.SearchPagePriceTo = SiteGeekCatalogDefaults.DefaultPriceRangeTo;
            settingService.SaveSetting(catalogSettings, settings => settings.SearchPagePriceTo);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.SearchPageManuallyPriceRange))
        {
            catalogSettings.SearchPageManuallyPriceRange = false;
            settingService.SaveSetting(catalogSettings, settings => settings.SearchPageManuallyPriceRange);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.ProductsByTagPriceRangeFiltering))
        {
            catalogSettings.ProductsByTagPriceRangeFiltering = true;
            settingService.SaveSetting(catalogSettings, settings => settings.ProductsByTagPriceRangeFiltering);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.ProductsByTagPriceFrom))
        {
            catalogSettings.ProductsByTagPriceFrom = SiteGeekCatalogDefaults.DefaultPriceRangeFrom;
            settingService.SaveSetting(catalogSettings, settings => settings.ProductsByTagPriceFrom);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.ProductsByTagPriceTo))
        {
            catalogSettings.ProductsByTagPriceTo = SiteGeekCatalogDefaults.DefaultPriceRangeTo;
            settingService.SaveSetting(catalogSettings, settings => settings.ProductsByTagPriceTo);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.ProductsByTagManuallyPriceRange))
        {
            catalogSettings.ProductsByTagManuallyPriceRange = false;
            settingService.SaveSetting(catalogSettings, settings => settings.ProductsByTagManuallyPriceRange);
        }

        //#4303
        var orderSettings = settingService.LoadSetting<OrderSettings>();
        if (!settingService.SettingExists(orderSettings, settings => settings.DisplayCustomerCurrencyOnOrders))
        {
            orderSettings.DisplayCustomerCurrencyOnOrders = false;
            settingService.SaveSetting(orderSettings, settings => settings.DisplayCustomerCurrencyOnOrders);
        }

        //#16 #2909
        if (!settingService.SettingExists(catalogSettings, settings => settings.AttributeValueOutOfStockDisplayType))
        {
            catalogSettings.AttributeValueOutOfStockDisplayType = AttributeValueOutOfStockDisplayType.AlwaysDisplay;
            settingService.SaveSetting(catalogSettings, settings => settings.AttributeValueOutOfStockDisplayType);
        }

        //#5482
        settingService.SetSetting("avalarataxsettings.gettaxratebyaddressonly", true);
        settingService.SetSetting("avalarataxsettings.taxratebyaddresscachetime", 480);

        //#5349
        if (!settingService.SettingExists(shippingSettings, settings => settings.EstimateShippingCityNameEnabled))
        {
            shippingSettings.EstimateShippingCityNameEnabled = false;
            settingService.SaveSetting(shippingSettings, settings => settings.EstimateShippingCityNameEnabled);
        }

        //miniprofiler settings are moved to appSettings
        settingRepository
            .Delete(setting => setting.Name == "storeinformationsettings.displayminiprofilerforadminonly" ||
                               setting.Name == "storeinformationsettings.displayminiprofilerinpublicstore");

        //#4363
        var commonSettings = settingService.LoadSetting<CommonSettings>();

        if (!settingService.SettingExists(commonSettings, settings => settings.ClearLogOlderThanDays))
        {
            commonSettings.ClearLogOlderThanDays = 0;
            settingService.SaveSetting(commonSettings, settings => settings.ClearLogOlderThanDays);
        }

        //#5551
        if (!settingService.SettingExists(catalogSettings, settings => settings.EnableSpecificationAttributeFiltering))
        {
            catalogSettings.EnableSpecificationAttributeFiltering = true;
            settingService.SaveSetting(catalogSettings, settings => settings.EnableSpecificationAttributeFiltering);
        }

        //#5204
        if (!settingService.SettingExists(shippingSettings, settings => settings.ShippingSorting))
        {
            shippingSettings.ShippingSorting = ShippingSortingEnum.Position;
            settingService.SaveSetting(shippingSettings, settings => settings.ShippingSorting);
        }

        //#5698
        if (!settingService.SettingExists(orderSettings, settings => settings.DisplayOrderSummary))
        {
            orderSettings.DisplayOrderSummary = true;
            settingService.SaveSetting(orderSettings, settings => settings.DisplayOrderSummary);
        }

        //#3075
        if (!settingService.SettingExists(catalogSettings, settings => settings.AllowCustomersToSearchWithManufacturerName))
        {
            catalogSettings.AllowCustomersToSearchWithManufacturerName = true;
            settingService.SaveSetting(catalogSettings, settings => settings.AllowCustomersToSearchWithManufacturerName);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.AllowCustomersToSearchWithCategoryName))
        {
            catalogSettings.AllowCustomersToSearchWithCategoryName = true;
            settingService.SaveSetting(catalogSettings, settings => settings.AllowCustomersToSearchWithCategoryName);
        }

        //#1933
        if (!settingService.SettingExists(catalogSettings, settings => settings.DisplayAllPicturesOnCatalogPages))
        {
            catalogSettings.DisplayAllPicturesOnCatalogPages = false;
            settingService.SaveSetting(catalogSettings, settings => settings.DisplayAllPicturesOnCatalogPages);
        }

        //#3511
        var newProductsNumber = settingService.GetSetting("catalogsettings.newproductsnumber");
        if (newProductsNumber is not null && int.TryParse(newProductsNumber.Value, out var newProductsPageSize))
        {
            catalogSettings.NewProductsPageSize = newProductsPageSize;
            settingService.SaveSetting(catalogSettings, settings => settings.NewProductsPageSize);
            settingService.DeleteSetting(newProductsNumber);
        }
        else if (!settingService.SettingExists(catalogSettings, settings => settings.NewProductsPageSize))
        {
            catalogSettings.NewProductsPageSize = 6;
            settingService.SaveSetting(catalogSettings, settings => settings.NewProductsPageSize);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.NewProductsAllowCustomersToSelectPageSize))
        {
            catalogSettings.NewProductsAllowCustomersToSelectPageSize = false;
            settingService.SaveSetting(catalogSettings, settings => settings.NewProductsAllowCustomersToSelectPageSize);
        }

        if (!settingService.SettingExists(catalogSettings, settings => settings.NewProductsPageSizeOptions))
        {
            catalogSettings.NewProductsPageSizeOptions = "6, 3, 9";
            settingService.SaveSetting(catalogSettings, settings => settings.NewProductsPageSizeOptions);
        }

        //#29
        if (!settingService.SettingExists(catalogSettings, settings => settings.DisplayFromPrices))
        {
            catalogSettings.DisplayFromPrices = false;
            settingService.SaveSetting(catalogSettings, settings => settings.DisplayFromPrices);
        }

        //#6115
        if (!settingService.SettingExists(catalogSettings, settings => settings.ShowShortDescriptionOnCatalogPages))
        {
            catalogSettings.ShowShortDescriptionOnCatalogPages = false;
            settingService.SaveSetting(catalogSettings, settings => settings.ShowShortDescriptionOnCatalogPages);
        }

        var storeInformationSettings = settingService.LoadSetting<StoreInformationSettings>();

        //#3997
        if (!settingService.SettingExists(storeInformationSettings, settings => settings.InstagramLink))
        {
            storeInformationSettings.InstagramLink = "";
            settingService.SaveSetting(storeInformationSettings, settings => settings.InstagramLink);
        }

        //#5802
        if (!settingService.SettingExists(commonSettings, settings => settings.HeaderCustomHtml))
        {
            commonSettings.HeaderCustomHtml = "";
            settingService.SaveSetting(commonSettings, settings => settings.HeaderCustomHtml);
        }

        if (!settingService.SettingExists(commonSettings, settings => settings.FooterCustomHtml))
        {
            commonSettings.FooterCustomHtml = "";
            settingService.SaveSetting(commonSettings, settings => settings.FooterCustomHtml);
        }

        //#5604
        if (!settingService.SettingExists(orderSettings, settings => settings.ShowProductThumbnailInOrderDetailsPage))
        {
            orderSettings.ShowProductThumbnailInOrderDetailsPage = true;
            settingService.SaveSetting(orderSettings, settings => settings.ShowProductThumbnailInOrderDetailsPage);
        }

        var mediaSettings = settingService.LoadSetting<MediaSettings>();

        //#5604
        if (!settingService.SettingExists(mediaSettings, settings => settings.OrderThumbPictureSize))
        {
            mediaSettings.OrderThumbPictureSize = 80;
            settingService.SaveSetting(mediaSettings, settings => settings.OrderThumbPictureSize);
        }

        var gdprSettings = settingService.LoadSetting<GdprSettings>();

        //#5809
        if (!settingService.SettingExists(gdprSettings, settings => settings.DeleteInactiveCustomersAfterMonths))
        {
            gdprSettings.DeleteInactiveCustomersAfterMonths = 36;
            settingService.SaveSetting(gdprSettings, settings => settings.DeleteInactiveCustomersAfterMonths);
        }

        var captchaSettings = settingService.LoadSetting<CaptchaSettings>();

        //#6182
        if (!settingService.SettingExists(captchaSettings, settings => settings.ShowOnCheckoutPageForGuests))
        {
            captchaSettings.ShowOnCheckoutPageForGuests = false;
            settingService.SaveSetting(captchaSettings, settings => settings.ShowOnCheckoutPageForGuests);
        }

        //#7
        if (!settingService.SettingExists(mediaSettings, settings => settings.VideoIframeAllow))
        {
            mediaSettings.VideoIframeAllow = "fullscreen";
            settingService.SaveSetting(mediaSettings, settings => settings.VideoIframeAllow);
        }

        //#7
        if (!settingService.SettingExists(mediaSettings, settings => settings.VideoIframeWidth))
        {
            mediaSettings.VideoIframeWidth = 300;
            settingService.SaveSetting(mediaSettings, settings => settings.VideoIframeWidth);
        }

        //#7
        if (!settingService.SettingExists(mediaSettings, settings => settings.VideoIframeHeight))
        {
            mediaSettings.VideoIframeHeight = 150;
            settingService.SaveSetting(mediaSettings, settings => settings.VideoIframeHeight);
        }

        //#385
        if (!settingService.SettingExists(catalogSettings, settings => settings.ProductUrlStructureTypeId))
        {
            catalogSettings.ProductUrlStructureTypeId = (int)ProductUrlStructureType.Product;
            settingService.SaveSetting(catalogSettings, settings => settings.ProductUrlStructureTypeId);
        }

        //#5261
        var robotsTxtSettings = settingService.LoadSetting<RobotsTxtSettings>();

        if (!settingService.SettingExists(robotsTxtSettings, settings => settings.DisallowPaths))
        {
            robotsTxtSettings.DisallowPaths.AddRange(new[]
            {
                "/admin",
                "/bin/",
                "/files/",
                "/files/exportimport/",
                "/country/getstatesbycountryid",
                "/install",
                "/setproductreviewhelpfulness",
                "/*?*returnUrl="
            });

            settingService.SaveSetting(robotsTxtSettings, settings => settings.DisallowPaths);
        }

        if (!settingService.SettingExists(robotsTxtSettings, settings => settings.LocalizableDisallowPaths))
        {
            robotsTxtSettings.LocalizableDisallowPaths.AddRange(new[]
            {
                "/addproducttocart/catalog/",
                "/addproducttocart/details/",
                "/backinstocksubscriptions/manage",
                "/boards/forumsubscriptions",
                "/boards/forumwatch",
                "/boards/postedit",
                "/boards/postdelete",
                "/boards/postcreate",
                "/boards/topicedit",
                "/boards/topicdelete",
                "/boards/topiccreate",
                "/boards/topicmove",
                "/boards/topicwatch",
                "/cart$",
                "/changecurrency",
                "/changelanguage",
                "/changetaxtype",
                "/checkout",
                "/checkout/billingaddress",
                "/checkout/completed",
                "/checkout/confirm",
                "/checkout/shippingaddress",
                "/checkout/shippingmethod",
                "/checkout/paymentinfo",
                "/checkout/paymentmethod",
                "/clearcomparelist",
                "/compareproducts",
                "/compareproducts/add/*",
                "/customer/avatar",
                "/customer/activation",
                "/customer/addresses",
                "/customer/changepassword",
                "/customer/checkusernameavailability",
                "/customer/downloadableproducts",
                "/customer/info",
                "/customer/productreviews",
                "/deletepm",
                "/emailwishlist",
                "/eucookielawaccept",
                "/inboxupdate",
                "/newsletter/subscriptionactivation",
                "/onepagecheckout",
                "/order/history",
                "/orderdetails",
                "/passwordrecovery/confirm",
                "/poll/vote",
                "/privatemessages",
                "/recentlyviewedproducts",
                "/returnrequest",
                "/returnrequest/history",
                "/rewardpoints/history",
                "/search?",
                "/sendpm",
                "/sentupdate",
                "/shoppingcart/*",
                "/storeclosed",
                "/subscribenewsletter",
                "/topic/authenticate",
                "/viewpm",
                "/uploadfilecheckoutattribute",
                "/uploadfileproductattribute",
                "/uploadfilereturnrequest",
                "/wishlist"
            });

            settingService.SaveSetting(robotsTxtSettings, settings => settings.LocalizableDisallowPaths);
        }

        if (!settingService.SettingExists(robotsTxtSettings, settings => settings.DisallowLanguages))
            settingService.SaveSetting(robotsTxtSettings, settings => settings.DisallowLanguages);

        if (!settingService.SettingExists(robotsTxtSettings, settings => settings.AdditionsRules))
            settingService.SaveSetting(robotsTxtSettings, settings => settings.AdditionsRules);

        if (!settingService.SettingExists(robotsTxtSettings, settings => settings.AllowSitemapXml))
            settingService.SaveSetting(robotsTxtSettings, settings => settings.AllowSitemapXml);

        //#5753
        if (!settingService.SettingExists(mediaSettings, settings => settings.ProductDefaultImageId))
        {
            mediaSettings.ProductDefaultImageId = 0;
            settingService.SaveSetting(mediaSettings, settings => settings.ProductDefaultImageId);
        }

        //#3651
        if (!settingService.SettingExists(orderSettings, settings => settings.AttachPdfInvoiceToOrderProcessingEmail))
        {
            orderSettings.AttachPdfInvoiceToOrderProcessingEmail = false;
            settingService.SaveSetting(orderSettings, settings => settings.AttachPdfInvoiceToOrderProcessingEmail);
        }

        var taxSettings = settingService.LoadSetting<TaxSettings>();

        //#1961
        if (!settingService.SettingExists(taxSettings, settings => settings.EuVatEnabledForGuests))
        {
            taxSettings.EuVatEnabledForGuests = false;
            settingService.SaveSetting(taxSettings, settings => settings.EuVatEnabledForGuests);
        }

        //#5570
        var sitemapXmlSettings = settingService.LoadSetting<SitemapXmlSettings>();

        if (!settingService.SettingExists(sitemapXmlSettings, settings => settings.RebuildSitemapXmlAfterHours))
        {
            sitemapXmlSettings.RebuildSitemapXmlAfterHours = 2 * 24;
            settingService.SaveSetting(sitemapXmlSettings, settings => settings.RebuildSitemapXmlAfterHours);
        }

        if (!settingService.SettingExists(sitemapXmlSettings, settings => settings.SitemapBuildOperationDelay))
        {
            sitemapXmlSettings.SitemapBuildOperationDelay = 60;
            settingService.SaveSetting(sitemapXmlSettings, settings => settings.SitemapBuildOperationDelay);
        }

        //#6378
        if (!settingService.SettingExists(mediaSettings, settings => settings.AllowSVGUploads))
        {
            mediaSettings.AllowSVGUploads = false;
            settingService.SaveSetting(mediaSettings, settings => settings.AllowSVGUploads);
        }

        //#5599
        var messagesSettings = settingService.LoadSetting<MessagesSettings>();

        if (!settingService.SettingExists(messagesSettings, settings => settings.UseDefaultEmailAccountForSendStoreOwnerEmails))
        {
            messagesSettings.UseDefaultEmailAccountForSendStoreOwnerEmails = false;
            settingService.SaveSetting(messagesSettings, settings => settings.UseDefaultEmailAccountForSendStoreOwnerEmails);
        }

        //#228
        if (!settingService.SettingExists(catalogSettings, settings => settings.ActiveSearchProviderSystemName))
        {
            catalogSettings.ActiveSearchProviderSystemName = string.Empty;
            settingService.SaveSetting(catalogSettings, settings => settings.ActiveSearchProviderSystemName);
        }

        //#43
        var metaTitleKey = $"{nameof(SeoSettings)}.DefaultTitle".ToLower();
        var metaKeywordsKey = $"{nameof(SeoSettings)}.DefaultMetaKeywords".ToLower();
        var metaDescriptionKey = $"{nameof(SeoSettings)}.DefaultMetaDescription".ToLower();

        foreach (var store in storeService.GetAllStores())
        {
            var metaTitle = settingService.GetSettingByKey<string>(metaTitleKey, storeId: store.Id) ?? settingService.GetSettingByKey<string>(metaTitleKey);
            var metaKeywords = settingService.GetSettingByKey<string>(metaKeywordsKey, storeId: store.Id) ?? settingService.GetSettingByKey<string>(metaKeywordsKey);
            var metaDescription = settingService.GetSettingByKey<string>(metaDescriptionKey, storeId: store.Id) ?? settingService.GetSettingByKey<string>(metaDescriptionKey);
            var homepageTitle = settingService.GetSettingByKey<string>(homepageTitleKey, storeId: store.Id) ?? settingService.GetSettingByKey<string>(homepageTitleKey);
            var homepageDescription = settingService.GetSettingByKey<string>(homepageDescriptionKey, storeId: store.Id) ?? settingService.GetSettingByKey<string>(homepageDescriptionKey);

            if (metaTitle != null)
                store.DefaultTitle = metaTitle;

            if (metaKeywords != null)
                store.DefaultMetaKeywords = metaKeywords;

            if (metaDescription != null)
                store.DefaultMetaDescription = metaDescription;

            if (homepageTitle != null)
                store.HomepageTitle = homepageTitle;

            if (homepageDescription != null)
                store.HomepageDescription = homepageDescription;

            storeService.UpdateStore(store);
        }

        settingRepository.Delete(setting => setting.Name == metaTitleKey);
        settingRepository.Delete(setting => setting.Name == metaKeywordsKey);
        settingRepository.Delete(setting => setting.Name == metaDescriptionKey);
        settingRepository.Delete(setting => setting.Name == homepageTitleKey);
        settingRepository.Delete(setting => setting.Name == homepageDescriptionKey);

        //#6464
        var pdfSettings = settingService.LoadSetting<PdfSettings>();
        if (!settingService.SettingExists(pdfSettings, settings => settings.FontFamily))
        {
            pdfSettings.FontFamily = "FreeSerif";
            settingService.SaveSetting(pdfSettings, settings => settings.FontFamily);

            //delete old setting
            settingRepository.Delete(setting => setting.Name == $"{nameof(PdfSettings)}.FontFileName".ToLower());
        }
    }

    public override void Down()
    {
        //add the downgrade logic if necessary 
    }
}