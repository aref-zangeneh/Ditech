using Application.Localization.Interfaces;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Discounts;
using System.Text.RegularExpressions;

namespace Presentation.Areas.Admin.Validators.Discounts
{
    public class HasAllProductsRequirementModelValidator : BaseSiteGeekValidator<HasAllProductsRequirementModel>
    {
        public HasAllProductsRequirementModelValidator(ILocalizationService localizationService)
        {
            RuleFor(model => model.DiscountId)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.DiscountRules.HasAllProducts.Fields.DiscountId.Required"));
            RuleFor(model => model.ProductIds)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.DiscountRules.HasAllProducts.Fields.ProductIds.Required"));
            RuleFor(model => model.ProductIds)
                .Must(value => !Regex.IsMatch(value, @"(?!\d+)(?:[^ ,:-])"))
                .WithMessageAwait(localizationService.GetResourceAsync("Plugins.DiscountRules.HasAllProducts.Fields.ProductIds.InvalidFormat"))
                .When(model => !string.IsNullOrWhiteSpace(model.ProductIds));
        }
    }
}