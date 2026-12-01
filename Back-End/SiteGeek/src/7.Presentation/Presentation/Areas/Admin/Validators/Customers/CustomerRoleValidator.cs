using Application.Localization.Interfaces;
using Domain.Entities.Customers;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Customers;

namespace Presentation.Areas.Admin.Validators.Customers
{
    public partial class CustomerRoleValidator : BaseSiteGeekValidator<CustomerRoleModel>
    {
        public CustomerRoleValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Customers.CustomerRoles.Fields.Name.Required"));

            SetDatabaseValidationRules<CustomerRole>(dataProvider);
        }
    }
}