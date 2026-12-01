using Application.Localization.Interfaces;
using Domain.Entities.Shipping;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Shipping;

namespace Presentation.Areas.Admin.Validators.Shipping
{
    public partial class WarehouseValidator : BaseSiteGeekValidator<WarehouseModel>
    {
        public WarehouseValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Configuration.Shipping.Warehouses.Fields.Name.Required"));

            SetDatabaseValidationRules<Warehouse>(dataProvider);
        }
    }
}