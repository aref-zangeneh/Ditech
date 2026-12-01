using Application.Widgets.Models;
using SharedKernel.Settings.Widgets;

namespace Application.Widgets.Interfaces
{
    public interface IGoogleAnalyticsWidgetService
    {
        Task<GoogleAnalyticsConfigurationModel> GetConfigurationModelAsync(int storeScope);
        Task SaveConfigurationAsync(GoogleAnalyticsConfigurationModel model, int storeScope);
        Task<GoogleAnalyticsSettings> GetSettingsAsync(int storeId);
    }
}