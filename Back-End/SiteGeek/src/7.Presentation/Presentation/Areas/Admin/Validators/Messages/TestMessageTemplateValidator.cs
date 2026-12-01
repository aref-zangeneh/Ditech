using Application.Localization.Interfaces;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Messages;

namespace Presentation.Areas.Admin.Validators.Messages
{
    public partial class TestMessageTemplateValidator : BaseSiteGeekValidator<TestMessageTemplateModel>
    {
        public TestMessageTemplateValidator(ILocalizationService localizationService)
        {
            RuleFor(x => x.SendTo).NotEmpty();
            RuleFor(x => x.SendTo).EmailAddress().WithMessageAwait(localizationService.GetResourceAsync("Admin.Common.WrongEmail"));
        }
    }
}