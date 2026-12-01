using Application.Localization.Interfaces;
using Domain.Entities.Orders;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Orders;

namespace Presentation.Areas.Admin.Validators.Orders
{
    public partial class ReturnRequestReasonValidator : BaseSiteGeekValidator<ReturnRequestReasonModel>
    {
        public ReturnRequestReasonValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Settings.Order.ReturnRequestReasons.Name.Required"));

            SetDatabaseValidationRules<ReturnRequestReason>(dataProvider);
        }
    }
}