using Application.Localization.Interfaces;
using Domain.Entities.Directory;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Directory;

namespace Presentation.Areas.Admin.Validators.Directory
{
    public partial class CityValidator : BaseSiteGeekValidator<CityModel>
    {
        public CityValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("admin.configuration.citys.Fields.Name.Required"));

            SetDatabaseValidationRules<City>(dataProvider);
        }
    }
}