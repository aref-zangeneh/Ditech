using Application.Localization.Interfaces;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Discounts;

namespace Presentation.Areas.Admin.Validators.Discounts
{
    public class HadSpentAmountRequirementModelValidator : BaseSiteGeekValidator<HadSpentAmountRequirementModel>
    {
        public HadSpentAmountRequirementModelValidator(ILocalizationService localizationService)
        {
            RuleFor(model => model.DiscountId)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.DiscountRules.HadSpentAmount.Fields.DiscountId.Required"));
            RuleFor(model => model.SpentAmount)
                .GreaterThan(0)
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.DiscountRules.HadSpentAmount.Fields.SpentAmount.Required"));
        }
    }
}