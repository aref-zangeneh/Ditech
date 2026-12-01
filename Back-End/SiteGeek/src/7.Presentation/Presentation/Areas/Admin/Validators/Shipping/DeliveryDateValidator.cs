using Application.Localization.Interfaces;
using Domain.Entities.Shipping;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Shipping;

namespace Presentation.Areas.Admin.Validators.Shipping
{
    public partial class DeliveryDateValidator : BaseSiteGeekValidator<DeliveryDateModel>
    {
        public DeliveryDateValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Shipping.DeliveryDates.Fields.Name.Required"));

            SetDatabaseValidationRules<DeliveryDate>(dataProvider);
        }
    }
}