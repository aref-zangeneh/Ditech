using Application.Localization.Interfaces;
using Domain.Entities.Topics;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Topics;
using SharedKernel.Defaults;

namespace Presentation.Areas.Admin.Validators.Topics
{
    public partial class TopicValidator : BaseSiteGeekValidator<TopicModel>
    {
        public TopicValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.SeName)
                .Length(0, SiteGeekSeoDefaults.ForumTopicLength)
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.SEO.SeName.MaxLengthValidation"), SiteGeekSeoDefaults.ForumTopicLength);

            RuleFor(x => x.Password)
                .NotEmpty()
                .When(x => x.IsPasswordProtected)
                .WithMessageAwait(localizationService.GetResourceAsync("Validation.Password.IsNotEmpty"));

            SetDatabaseValidationRules<Topic>(dataProvider);
        }
    }
}
