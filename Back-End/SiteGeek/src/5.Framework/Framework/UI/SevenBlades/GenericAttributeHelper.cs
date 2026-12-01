

// using SiteGeek.Services.Common;
// using SiteGeek.Services.Configuration;
// using SiteGeek.Services.Stores;
// using Application.7Blades; // For IPresetsHelper, etc.

using Application.Common.Interfaces;
using Application.Configuration;
using Application.Stores;
using Domain.Entities.Themes;
using Framework.UI.SevenBlades.Interfaces;
using SharedKernel.Settings.SevenBlades;
using System.Linq.Expressions;

namespace Framework.UI.SevenBlades;

public class GenericAttributeHelper : IGenericAttributeHelper
{
    private const string KeyPattern = "{0}-{1}";

    private readonly IGenericAttributeService _genericAttributeService;

    private readonly IPresetsHelper _presetsHelper;

    private readonly ISettingService _settingsService;

    private readonly IStoreService _storeService;

    public GenericAttributeHelper(IGenericAttributeService genericAttributeService, ISettingService settingsService,
        IStoreService storeService, IPresetsHelper presetsHelper)
    {
        _genericAttributeService = genericAttributeService;
        _settingsService = settingsService;
        _storeService = storeService;
        _presetsHelper = presetsHelper;
    }

    public async Task AddThemeAttributeAsync<T>(SiteGeekTemplatesThemeConfiguration themeConfiguration,
        Expression<Func<T>> property, string pluginSystemName, int storeId)
    {
        var memberExpression = (MemberExpression)property.Body;
        var key = $"{memberExpression.Member.Name}-{pluginSystemName}";
        var value =
            themeConfiguration.GetType().GetProperty(memberExpression.Member.Name)!.GetValue(themeConfiguration,
                null);
        if (value != null)
            await _genericAttributeService.SaveAttributeAsync(themeConfiguration, key, value, storeId);
    }

    public async Task<string> GetThemeAttributeAsync<T>(SiteGeekTemplatesThemeConfiguration themeConfiguration,
        Expression<Func<T>> property, string pluginSystemName, int storeId = 0,
        bool loadSharedValueIfNotFound = true)
    {
        var memberExpression = (MemberExpression)property.Body;
        var key = $"{memberExpression.Member.Name}-{pluginSystemName}";
        var text = await _genericAttributeService.GetAttributeAsync<string>(themeConfiguration, key, storeId);
        if (string.IsNullOrWhiteSpace(text) && storeId > 0 && loadSharedValueIfNotFound)
            text = await _genericAttributeService.GetAttributeAsync<string>(themeConfiguration, key);
        return text;
    }

    public async Task RemoveThemeAttributeAsync<T>(Expression<Func<T>> property, string pluginSystemName,
        int storeId = 0)
    {
        var source =
            await _genericAttributeService.GetAttributesForEntityAsync(0,
                typeof(SiteGeekTemplatesThemeConfiguration).Name);
        var memberExpression = (MemberExpression)property.Body;
        var key = $"{memberExpression.Member.Name}-{pluginSystemName}";
        var genericAttribute = source.FirstOrDefault(x => x.StoreId == storeId && x.Key == key);
        if (genericAttribute != null) await _genericAttributeService.DeleteAttributeAsync(genericAttribute);
    }

    async Task IGenericAttributeHelper.MoveCustomHeadStylesFromSettingsToGenericAttributeAsync<T>(string settingKey,
        string pluginSystemName, T themeSettings)
    {
        var list = await _storeService.GetAllStoresAsync();
        if (list.Count < 2)
        {
            await MoveCustomHeadStylesFromSettingsToGenericAttributeForStoreAsync(settingKey, pluginSystemName,
                themeSettings, 0);
            return;
        }

        foreach (var item in list)
        {
            var id = item.Id;
            await MoveCustomHeadStylesFromSettingsToGenericAttributeForStoreAsync(settingKey, pluginSystemName,
                themeSettings, id);
        }
    }

    async Task IGenericAttributeHelper.MovePresetFromSettingsToGenericAttributeAsync(string settingKey,
        string pluginSystemName)
    {
        await MovePresetFromSettingsToGenericAttributeForStoreAsync(settingKey, pluginSystemName, 0);
        foreach (var item in await _storeService.GetAllStoresAsync())
        {
            var id = item.Id;
            await MovePresetFromSettingsToGenericAttributeForStoreAsync(settingKey, pluginSystemName, id);
        }
    }

    public async Task SaveCustomMapStylesAsync(string customMapStyles, string pluginSystemName, int storeId)
    {
        var googleMapsStylesConfiguration = new GoogleMapsStylesConfiguration
        {
            Id = 0,
            CustomMapStyles = customMapStyles ?? string.Empty
        };
        var key = string.Format("{0}-{1}", "CustomMapStyles", pluginSystemName);
        if (googleMapsStylesConfiguration.CustomMapStyles != null)
            await _genericAttributeService.SaveAttributeAsync(googleMapsStylesConfiguration, key,
                googleMapsStylesConfiguration.CustomMapStyles, storeId);
    }

    public async Task<string> GetCustomMapStylesAsync(string pluginSystemName, int storeId,
        bool loadSharedValue = true)
    {
        var mapStylesConfiguration = new GoogleMapsStylesConfiguration { Id = 0 };
        var key = string.Format("{0}-{1}", "CustomMapStyles", pluginSystemName);
        var text = await _genericAttributeService.GetAttributeAsync<string>(mapStylesConfiguration, key, storeId);
        if (string.IsNullOrWhiteSpace(text) && storeId > 0 && loadSharedValue)
            text = await _genericAttributeService.GetAttributeAsync<string>(mapStylesConfiguration, key);
        return text;
    }

    private async Task MoveCustomHeadStylesFromSettingsToGenericAttributeForStoreAsync<T>(string settingKey,
        string pluginSystemName, T themeSettings, int storeId) where T : Base7BladesThemeSettings, new()
    {
        var text = await _settingsService.GetSettingByKeyAsync<string>(settingKey, null, storeId);
        if (!string.IsNullOrEmpty(text))
        {
            var themeConfiguration = new SiteGeekTemplatesThemeConfiguration { Id = 0, CustomHeadStyles = text };
            await AddThemeAttributeAsync(themeConfiguration, () => themeConfiguration.CustomHeadStyles,
                pluginSystemName, storeId);
            await _settingsService.DeleteSettingAsync(themeSettings, x => x.CustomHeadStyles, storeId);
        }
    }

    private async Task MovePresetFromSettingsToGenericAttributeForStoreAsync(string settingKey,
        string pluginSystemName, int storeId)
    {
        var preset = await _settingsService.GetSettingByKeyAsync<string>(settingKey, null, storeId);
        if (string.IsNullOrEmpty(preset)) return;
        var themeConfiguration = new SiteGeekTemplatesThemeConfiguration();
        if (string.IsNullOrEmpty(await GetThemeAttributeAsync(themeConfiguration,
            () => themeConfiguration.PresetCss, pluginSystemName, storeId, false)))
        {
            var presetCss = _presetsHelper.GeneratePresetCss(preset, pluginSystemName);
            themeConfiguration.PresetCss = presetCss;
            await AddThemeAttributeAsync(themeConfiguration, () => themeConfiguration.PresetCss, pluginSystemName,
                storeId);
        }
    }
}
