using Application.Localization.Interfaces;
using Domain.Entities.Localization;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Localization;
using SiteGeekValidationDefaults = Domain.Defaults.SiteGeekValidationDefaults;

namespace Presentation.Areas.Admin.Validators.Localization
{
    public partial class LanguageResourceValidator : BaseSiteGeekValidator<LocaleResourceModel>
    {
        public LanguageResourceValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            //if validation without this set rule is applied, in this case nothing will be validated
            //it's used to prevent auto-validation of child models
            RuleSet(SiteGeekValidationDefaults.ValidationRuleSet, () =>
            {
                RuleFor(model => model.ResourceName)
                    .NotEmpty()
                    .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Languages.Resources.Fields.Name.Required"));

                RuleFor(model => model.ResourceValue)
                    .NotEmpty()
                    .WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Languages.Resources.Fields.Value.Required"));

                SetDatabaseValidationRules<LocaleStringResource>(dataProvider);
            });
        }
    }
}