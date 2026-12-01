using Application.Localization.Interfaces;
using Domain.Entities.Discounts;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Discounts;

namespace Presentation.Areas.Admin.Validators.Discounts
{
    public partial class DiscountValidator : BaseSiteGeekValidator<DiscountModel>
    {
        public DiscountValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Promotions.Discounts.Fields.Name.Required"));

            SetDatabaseValidationRules<Discount>(dataProvider);
        }
    }
}