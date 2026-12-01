using Domain.Entities.Themes;
using SharedKernel.Settings.SevenBlades;
using System.Linq.Expressions;

namespace Framework.UI.SevenBlades.Interfaces;

public interface IGenericAttributeHelper
{
    Task MoveCustomHeadStylesFromSettingsToGenericAttributeAsync<T>(string settingKey, string pluginSystemName,
        T themeSettings) where T : Base7BladesThemeSettings, new();

    Task MovePresetFromSettingsToGenericAttributeAsync(string settingKey, string pluginSystemName);

    Task AddThemeAttributeAsync<T>(SiteGeekTemplatesThemeConfiguration themeConfiguration, Expression<Func<T>> property,
        string pluginSystemName, int storeId);

    Task<string> GetThemeAttributeAsync<T>(SiteGeekTemplatesThemeConfiguration themeConfiguration,
        Expression<Func<T>> property, string pluginSystemName, int storeId = 0,
        bool loadSharedValueIfNotFound = true);

    Task RemoveThemeAttributeAsync<T>(Expression<Func<T>> property, string pluginSystemName, int storeId = 0);

    Task SaveCustomMapStylesAsync(string customMapStyles, string pluginSystemName, int storeId);

    Task<string> GetCustomMapStylesAsync(string pluginSystemName, int storeId, bool loadSharedValue = true);
}
