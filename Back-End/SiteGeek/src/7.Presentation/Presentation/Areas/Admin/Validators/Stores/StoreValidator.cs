using Application.Localization.Interfaces;
using Domain.Entities.Stores;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Stores;

namespace Presentation.Areas.Admin.Validators.Stores
{
    public partial class StoreValidator : BaseSiteGeekValidator<StoreModel>
    {
        public StoreValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Stores.Fields.Name.Required"));
            RuleFor(x => x.Url).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Stores.Fields.Url.Required"));

            SetDatabaseValidationRules<Store>(dataProvider);
        }
    }
}