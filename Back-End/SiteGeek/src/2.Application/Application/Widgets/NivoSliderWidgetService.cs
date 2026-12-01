using Application.Configuration;
using Application.Media.Interfaces;
using Application.Widgets.Interfaces;
using Application.Widgets.Models;
using SharedKernel.Settings.Widgets;

namespace Application.Widgets
{
    public class NivoSliderWidgetService : INivoSliderWidgetService
    {
        private readonly ISettingService _settingService;
        private readonly IPictureService _pictureService;

        public NivoSliderWidgetService(ISettingService settingService, IPictureService pictureService)
        {
            _settingService = settingService;
            _pictureService = pictureService;
        }

        public async Task<NivoSliderConfigurationModel> GetConfigurationModelAsync(int storeScope)
        {
            var settings = await _settingService.LoadSettingAsync<NivoSliderSettings>(storeScope);
            return new NivoSliderConfigurationModel
            {
                ActiveStoreScopeConfiguration = storeScope,
                Picture1Id = settings.Picture1Id,
                Text1 = settings.Text1,
                Link1 = settings.Link1,
                AltText1 = settings.AltText1,
                Picture2Id = settings.Picture2Id,
                Text2 = settings.Text2,
                Link2 = settings.Link2,
                AltText2 = settings.AltText2,
                Picture3Id = settings.Picture3Id,
                Text3 = settings.Text3,
                Link3 = settings.Link3,
                AltText3 = settings.AltText3,
                Picture4Id = settings.Picture4Id,
                Text4 = settings.Text4,
                Link4 = settings.Link4,
                AltText4 = settings.AltText4,
                Picture5Id = settings.Picture5Id,
                Text5 = settings.Text5,
                Link5 = settings.Link5,
                AltText5 = settings.AltText5
            };
        }

        public async Task SaveConfigurationAsync(NivoSliderConfigurationModel model, int storeScope)
        {
            var settings = new NivoSliderSettings
            {
                Picture1Id = model.Picture1Id,
                Text1 = model.Text1,
                Link1 = model.Link1,
                AltText1 = model.AltText1,
                Picture2Id = model.Picture2Id,
                Text2 = model.Text2,
                Link2 = model.Link2,
                AltText2 = model.AltText2,
                Picture3Id = model.Picture3Id,
                Text3 = model.Text3,
                Link3 = model.Link3,
                AltText3 = model.AltText3,
                Picture4Id = model.Picture4Id,
                Text4 = model.Text4,
                Link4 = model.Link4,
                AltText4 = model.AltText4,
                Picture5Id = model.Picture5Id,
                Text5 = model.Text5,
                Link5 = model.Link5,
                AltText5 = model.AltText5
            };
            await _settingService.SaveSettingAsync(settings, storeScope);
        }

        public async Task<NivoSliderPublicInfoModel> GetPublicInfoModelAsync(int storeId)
        {
            var settings = await _settingService.LoadSettingAsync<NivoSliderSettings>(storeId);
            return new NivoSliderPublicInfoModel
            {
                Picture1Url = await GetPictureUrlAsync(settings.Picture1Id),
                Text1 = settings.Text1,
                Link1 = settings.Link1,
                AltText1 = settings.AltText1,
                Picture2Url = await GetPictureUrlAsync(settings.Picture2Id),
                Text2 = settings.Text2,
                Link2 = settings.Link2,
                AltText2 = settings.AltText2,
                Picture3Url = await GetPictureUrlAsync(settings.Picture3Id),
                Text3 = settings.Text3,
                Link3 = settings.Link3,
                AltText3 = settings.AltText3,
                Picture4Url = await GetPictureUrlAsync(settings.Picture4Id),
                Text4 = settings.Text4,
                Link4 = settings.Link4,
                AltText4 = settings.AltText4,
                Picture5Url = await GetPictureUrlAsync(settings.Picture5Id),
                Text5 = settings.Text5,
                Link5 = settings.Link5,
                AltText5 = settings.AltText5
            };
        }

        public async Task<NivoSliderSettings> GetSettingsAsync(int storeId)
        {
            return await _settingService.LoadSettingAsync<NivoSliderSettings>(storeId);
        }

        private async Task<string> GetPictureUrlAsync(int pictureId)
        {
            return await _pictureService.GetPictureUrlAsync(pictureId, showDefaultPicture: false) ?? string.Empty;
        }
    }
}