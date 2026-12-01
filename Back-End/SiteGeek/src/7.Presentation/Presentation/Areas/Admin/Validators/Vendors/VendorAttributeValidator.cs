using Application.Localization.Interfaces;
using Domain.Entities.Vendors;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Vendors;

namespace Presentation.Areas.Admin.Validators.Vendors
{
    public partial class VendorAttributeValidator : BaseSiteGeekValidator<VendorAttributeModel>
    {
        public VendorAttributeValidator(ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.Name).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Admin.Vendors.VendorAttributes.Fields.Name.Required"));

            SetDatabaseValidationRules<VendorAttribute>(dataProvider);
        }
    }
}