using Application.Widgets.Models;
using SharedKernel.Settings.Widgets;

namespace Application.Widgets.Interfaces
{
    public interface INivoSliderWidgetService
    {
        Task<NivoSliderConfigurationModel> GetConfigurationModelAsync(int storeScope);
        Task SaveConfigurationAsync(NivoSliderConfigurationModel model, int storeScope);
        Task<NivoSliderPublicInfoModel> GetPublicInfoModelAsync(int storeId);
        Task<NivoSliderSettings> GetSettingsAsync(int storeId);
    }
}