using Application.Localization.Interfaces;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Settings;

namespace Presentation.Areas.Admin.Validators.Settings
{
    public partial class SettingValidator : BaseSiteGeekValidator<SettingModel>
    {
        public SettingValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Settings.AllSettings.Fields.Name.Required"));

            SetDatabaseValidationRules<Setting>(dataProvider);
        }
    }
}