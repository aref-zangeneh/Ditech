using Application.Localization.Interfaces;
using Domain.Entities.Seo;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Catalog;
using SiteGeekValidationDefaults = Domain.Defaults.SiteGeekValidationDefaults;

namespace Presentation.Areas.Admin.Validators.Common
{
    public partial class UrlRedirectValidator : BaseSiteGeekValidator<UrlRedirectModel>
    {
        public UrlRedirectValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            //if validation without this set rule is applied, in this case nothing will be validated
            //it's used to prevent auto-validation of child models
            RuleSet(SiteGeekValidationDefaults.ValidationRuleSet, () =>
            {
                RuleFor(model => model.OldUrl)
                    .NotEmpty()
                    .WithMessageAwait(localizationService.GetResourceAsync("Admin.UrlRedirect.Fields.OldUrl.Required"));

                RuleFor(model => model.NewUrl)
                    .NotEmpty()
                    .WithMessageAwait(localizationService.GetResourceAsync("Admin.UrlRedirect.Fields.NewUrl.Required"));

                RuleFor(model => model.NewUrl)
                    .NotEqual(x => x.OldUrl)
                    .WithMessageAwait(localizationService.GetResourceAsync("Admin.UrlRedirect.Fields.NewUrlAndOldUrl.NotEqual"));


                SetDatabaseValidationRules<UrlRedirect>(dataProvider);
            });
        }
    }
}