using Application.Localization.Interfaces;
using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Validators.Catalog
{
    public partial class SpecificationAttributeOptionValidator : BaseSiteGeekValidator<SpecificationAttributeOptionModel>
    {
        public SpecificationAttributeOptionValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttribute.Options.Fields.Name.Required"));

            SetDatabaseValidationRules<SpecificationAttributeOption>(dataProvider);
        }
    }
}