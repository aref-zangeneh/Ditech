using Application.Localization.Interfaces;
using Domain.Entities.Catalog;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Validators.Catalog
{
    /// <summary>
    /// Represents a validator for <see cref="SpecificationAttributeGroupModel"/>
    /// </summary>
    public partial class SpecificationAttributeGroupValidator : BaseSiteGeekValidator<SpecificationAttributeGroupModel>
    {
        public SpecificationAttributeGroupValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Catalog.Attributes.SpecificationAttributes.SpecificationAttributeGroup.Fields.Name.Required"));

            SetDatabaseValidationRules<SpecificationAttributeGroup>(dataProvider);
        }
    }
}
