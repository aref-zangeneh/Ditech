using Application.Configuration;
using Application.Widgets.Interfaces;
using Application.Widgets.Models;
using SharedKernel.Settings.Widgets;

namespace Application.Widgets
{
    public class GoogleAnalyticsWidgetService : IGoogleAnalyticsWidgetService
    {
        private readonly ISettingService _settingService;

        public GoogleAnalyticsWidgetService(ISettingService settingService)
        {
            _settingService = settingService;
        }

        public async Task<GoogleAnalyticsConfigurationModel> GetConfigurationModelAsync(int storeScope)
        {
            var settings = await _settingService.LoadSettingAsync<GoogleAnalyticsSettings>(storeScope);
            return new GoogleAnalyticsConfigurationModel
            {
                ActiveStoreScopeConfiguration = storeScope,
                GoogleId = settings.GoogleId,
                EnableEcommerce = settings.EnableEcommerce,
                UseJsToSendEcommerceInfo = settings.UseJsToSendEcommerceInfo,
                TrackingScript = settings.TrackingScript,
                IncludingTax = settings.IncludingTax,
                IncludeCustomerId = settings.IncludeCustomerId
            };
        }

        public async Task SaveConfigurationAsync(GoogleAnalyticsConfigurationModel model, int storeScope)
        {
            var settings = new GoogleAnalyticsSettings
            {
                GoogleId = model.GoogleId,
                EnableEcommerce = model.EnableEcommerce,
                UseJsToSendEcommerceInfo = model.UseJsToSendEcommerceInfo,
                TrackingScript = model.TrackingScript,
                IncludingTax = model.IncludingTax,
                IncludeCustomerId = model.IncludeCustomerId
            };
            await _settingService.SaveSettingAsync(settings, storeScope);
        }

        public async Task<GoogleAnalyticsSettings> GetSettingsAsync(int storeId)
        {
            return await _settingService.LoadSettingAsync<GoogleAnalyticsSettings>(storeId);
        }
    }
}