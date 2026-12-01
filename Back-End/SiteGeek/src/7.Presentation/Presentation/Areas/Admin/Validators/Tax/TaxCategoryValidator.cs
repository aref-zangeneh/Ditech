using Application.Localization.Interfaces;
using Domain.Entities.Tax;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Tax;

namespace Presentation.Areas.Admin.Validators.Tax
{
    public partial class TaxCategoryValidator : BaseSiteGeekValidator<TaxCategoryModel>
    {
        public TaxCategoryValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Tax.Categories.Fields.Name.Required"));

            SetDatabaseValidationRules<TaxCategory>(dataProvider);
        }
    }
}