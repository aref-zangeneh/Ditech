using Application.Localization.Interfaces;
using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Catalog;
using SharedKernel.Defaults;

namespace Presentation.Areas.Admin.Validators.Catalog
{
    public partial class ProductValidator : BaseSiteGeekValidator<ProductModel>
    {
        public ProductValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Products.Fields.Name.Required"));

            RuleFor(x => x.SeName)
                .Length(0, SiteGeekSeoDefaults.SearchEngineNameLength)
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.SEO.SeName.MaxLengthValidation"), SiteGeekSeoDefaults.SearchEngineNameLength);

            RuleFor(x => x.RentalPriceLength)
                .GreaterThan(0)
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Products.Fields.RentalPriceLength.ShouldBeGreaterThanZero"))
                .When(x => x.IsRental);

            SetDatabaseValidationRules<Product>(dataProvider);
        }
    }
}