using Application.Localization.Interfaces;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Discounts;

namespace Presentation.Areas.Admin.Validators.Discounts
{
    public class CustomerRolesRequirementModelValidator : BaseSiteGeekValidator<CustomerRolesRequirementModel>
    {
        public CustomerRolesRequirementModelValidator(ILocalizationService localizationService)
        {
            RuleFor(model => model.DiscountId)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.DiscountRules.CustomerRoles.Fields.DiscountId.Required"));
            RuleFor(model => model.CustomerRoleId)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.DiscountRules.CustomerRoles.Fields.CustomerRoleId.Required"));
        }
    }
}