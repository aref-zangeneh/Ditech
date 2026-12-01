using Application.Localization.Interfaces;
using Domain.Entities.Common;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Common;

namespace Presentation.Areas.Admin.Validators.Common
{
    public partial class AddressAttributeValidator : BaseSiteGeekValidator<AddressAttributeModel>
    {
        public AddressAttributeValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.AddressAttributes.Fields.Name.Required"));

            SetDatabaseValidationRules<AddressAttribute>(dataProvider);
        }
    }
}