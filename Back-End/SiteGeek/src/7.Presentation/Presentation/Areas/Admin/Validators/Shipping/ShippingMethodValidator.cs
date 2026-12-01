using Application.Localization.Interfaces;
using Domain.Entities.Shipping;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Shipping;

namespace Presentation.Areas.Admin.Validators.Shipping
{
    public partial class ShippingMethodValidator : BaseSiteGeekValidator<ShippingMethodModel>
    {
        public ShippingMethodValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Shipping.Methods.Fields.Name.Required"));

            SetDatabaseValidationRules<ShippingMethod>(dataProvider);
        }
    }
}