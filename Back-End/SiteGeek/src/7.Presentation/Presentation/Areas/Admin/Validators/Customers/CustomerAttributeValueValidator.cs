using Application.Localization.Interfaces;
using Domain.Entities.Customers;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Customers;

namespace Presentation.Areas.Admin.Validators.Customers
{
    public partial class CustomerAttributeValueValidator : BaseSiteGeekValidator<CustomerAttributeValueModel>
    {
        public CustomerAttributeValueValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Customers.CustomerAttributes.Values.Fields.Name.Required"));

            SetDatabaseValidationRules<CustomerAttributeValue>(dataProvider);
        }
    }
}