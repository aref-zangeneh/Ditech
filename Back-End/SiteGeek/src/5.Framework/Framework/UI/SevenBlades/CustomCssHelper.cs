using Application.Configuration;
using Application.Logging;
using Application.Media.Interfaces;
using Application.Stores;
using Domain.Entities.Themes;
using Framework.UI.SevenBlades.Interfaces;
using SharedKernel.Infrastructure;

namespace Framework.UI.SevenBlades;

public class CustomCssHelper : ICustomCssHelper
{
    private IGenericAttributeHelper _genericAttributeHelper;

    private ILogger _logger;

    private ISiteGeekFileProvider _sitegeekFileProvider;

    private IPictureService _pictureService;

    private ISettingService _settingService;

    private IStoreService _storeService;

    private IGenericAttributeHelper GenericAttributeHelper
    {
        get
        {
            if (_genericAttributeHelper == null)
                _genericAttributeHelper = EngineContext.Current.Resolve<IGenericAttributeHelper>();
            return _genericAttributeHelper;
        }
    }

    private IStoreService StoreService
    {
        get
        {
            if (_storeService == null) _storeService = EngineContext.Current.Resolve<IStoreService>();
            return _storeService;
        }
    }

    private ISettingService SettingService
    {
        get
        {
            if (_settingService == null) return _settingService = EngineContext.Current.Resolve<ISettingService>();
            return _settingService;
        }
    }

    private IPictureService PictureService
    {
        get
        {
            if (_pictureService == null) return _pictureService = EngineContext.Current.Resolve<IPictureService>();
            return _pictureService;
        }
    }

    private ILogger Logger
    {
        get
        {
            if (_logger == null) return _logger = EngineContext.Current.Resolve<ILogger>();
            return _logger;
        }
    }

    private ISiteGeekFileProvider SiteGeekFileProvider
    {
        get
        {
            if (_sitegeekFileProvider == null)
                return _sitegeekFileProvider = EngineContext.Current.Resolve<ISiteGeekFileProvider>();
            return _sitegeekFileProvider;
        }
    }

    public async Task WriteCustomThemeStylesToFilesAsync(string pluginSystemName)
    {
        var defaultThemeFolderName = pluginSystemName.Split('.').Last();
        var themeVariants =
            (await SettingService.GetSettingByKeyAsync($"{defaultThemeFolderName}themesettings.themeVariants",
                string.Empty)).Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        await CreateCustomStyleFilesAsync(pluginSystemName, defaultThemeFolderName);
        var array = themeVariants;
        foreach (var themeFolderName in array) await CreateCustomStyleFilesAsync(pluginSystemName, themeFolderName);
    }

    private async Task CreateCustomStyleFilesAsync(string pluginSystemName, string themeFolderName)
    {
        var list = (await StoreService.GetAllStoresAsync()).Select(s => s.Id).ToList();
        var themeConfiguration = new SiteGeekTemplatesThemeConfiguration { Id = 0 };
        foreach (var storeId in list)
        {
            var customThemeStylesFilePath =
                "~/Themes/" + themeFolderName + "/Content/css/theme.custom-" + storeId + ".css";
            var customHeadStyles = await GenericAttributeHelper.GetThemeAttributeAsync(themeConfiguration,
                () => themeConfiguration.CustomHeadStyles, pluginSystemName, storeId);
            var presetStyles = await GenericAttributeHelper.GetThemeAttributeAsync(themeConfiguration,
                () => themeConfiguration.PresetCss, pluginSystemName, storeId);
            var productImagesProportionStyles = await GenericAttributeHelper.GetThemeAttributeAsync(
                themeConfiguration, () => themeConfiguration.ProductImageProportionCss, pluginSystemName, storeId);
            var categoryImagesProportionStyles = await GenericAttributeHelper.GetThemeAttributeAsync(
                themeConfiguration, () => themeConfiguration.CategoryImageProportionCss, pluginSystemName, storeId);
            var defaultThemeFolderName = pluginSystemName.Split('.').Last();
            var num = await SettingService.GetSettingByKeyAsync(
                $"{defaultThemeFolderName}themesettings.pagetitleimageid", 0, storeId, true);
            var pageTitleImageStyle = string.Empty;
            if (num > 0)
                pageTitleImageStyle = "html .master-wrapper-page .page-title { background-image: url('" +
                                      await PictureService.GetPictureUrlAsync(num) + "'); }";
            var featuredCategoriesColors = await GetFeaturedCategoriesColorsAsync(themeFolderName, storeId);
            var num2 = await SettingService.GetSettingByKeyAsync(
                $"{defaultThemeFolderName}themesettings.saleofthedaybackgroundimageid", 0, storeId, true);
            var saleOfTheDayBackgroundImageImageStyle = string.Empty;
            if (num2 > 0)
                saleOfTheDayBackgroundImageImageStyle = ".sale-of-the-day-offer { background-image: url('" +
                                                        await PictureService.GetPictureUrlAsync(num2) + "'); }";
            var num3 = await SettingService.GetSettingByKeyAsync(
                $"{defaultThemeFolderName}themesettings.HomePageTextBackgroundImageId", 0, storeId, true);
            var text = string.Empty;
            if (num3 > 0)
                text = ".home-page-welcome-message { background-image: url(" +
                       await PictureService.GetPictureUrlAsync(num3) + "); }";
            var contents = presetStyles + productImagesProportionStyles + categoryImagesProportionStyles +
                           pageTitleImageStyle + featuredCategoriesColors + saleOfTheDayBackgroundImageImageStyle +
                           text + customHeadStyles;
            if (System.IO.Directory.Exists(SiteGeekFileProvider.MapPath("~/Themes/" + themeFolderName + "/Content/css/")))
                try
                {
                    File.WriteAllText(SiteGeekFileProvider.MapPath(customThemeStylesFilePath), contents);
                    var num4 = await SettingService.GetSettingByKeyAsync(
                        $"{themeFolderName}themesettings.themeCustomCSSFileVersion", 0, storeId);
                    await SettingService.SetSettingAsync(
                        $"{themeFolderName}themesettings.themeCustomCSSFileVersion", num4 + 1, storeId);
                }
                catch (Exception ex)
                {
                    await Logger.ErrorAsync(ex.Message, ex);
                }
        }
    }

    private async Task<string> GetFeaturedCategoriesColorsAsync(string themeName, int storeId)
    {
        var featuredCategoriesColorsStyle = string.Empty;
        for (var i = 1; i <= 3; i++)
        {
            var key = $"{themeName}ThemeSettings.FeaturedCategoriesColor{i}";
            var text = await SettingService.GetSettingByKeyAsync(key, "", storeId, true);
            if (!string.IsNullOrEmpty(text))
                featuredCategoriesColorsStyle +=
                    $".featured-categories.in-header .item-box:nth-child(3n+{i}) .picture:after {{background-color:{text}}}";
        }

        return featuredCategoriesColorsStyle;
    }
}