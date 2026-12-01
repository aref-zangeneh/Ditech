using Application.Localization.Interfaces;
using Domain.Entities.Messages;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Messages;

namespace Presentation.Areas.Admin.Validators.Messages
{
    public partial class EmailAccountValidator : BaseSiteGeekValidator<EmailAccountModel>
    {
        public EmailAccountValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Email).NotEmpty();
            RuleFor(x => x.Email).EmailAddress().WithMessageAwait(localizationService.GetResourceAsync("Admin.Common.WrongEmail"));

            RuleFor(x => x.DisplayName).NotEmpty();

            SetDatabaseValidationRules<EmailAccount>(dataProvider);
        }
    }
}