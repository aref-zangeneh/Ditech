using Application.Localization.Interfaces;
using Domain.Entities.Common;
using Domain.Interfaces.Persistence;
using FluentValidation;
using Framework.Validators;
using Presentation.Areas.Admin.Models.Common;
using SharedKernel.Settings.Common;

namespace Presentation.Areas.Admin.Validators.Common
{
    public partial class AddressValidator : BaseSiteGeekValidator<AddressModel>
    {
        public AddressValidator(AddressSettings addressSettings, ILocalizationService localizationService, ISiteGeekDataProvider dataProvider)
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.FirstName.Required"))
                .When(x => x.FirstNameRequired);
            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.LastName.Required"))
                .When(x => x.LastNameRequired);
            //RuleFor(x => x.NationalCode)
            //    .NotEmpty()
            //    .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.NationalCode.Required"))
            //    .When(x => x.NationalCodeRequired);
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.Email.Required"))
                .When(x => x.EmailRequired);
            RuleFor(x => x.Email)
                .EmailAddress()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Common.WrongEmail"))
                .When(x => x.EmailRequired);
            RuleFor(x => x.Company)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.Company.Required"))
                .When(x => addressSettings.CompanyEnabled && x.CompanyRequired);
            RuleFor(x => x.StateProvinceId)
                .NotNull()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.StateProvince.Required"))
                .When(x => addressSettings.StateProvinceEnabled && x.StateProvinceRequired);
            RuleFor(x => x.StateProvinceId)
                .NotEqual(0)
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.StateProvince.Required"))
                .When(x => addressSettings.StateProvinceEnabled && x.StateProvinceRequired);
            //RuleFor(x => x.ZoneName)
            //  .NotEmpty()
            //  .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.Zone.Required"))
            //  .When(x => x.);
            RuleFor(x => x.County)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.County.Required"))
                .When(x => addressSettings.CountyEnabled && x.CountyRequired);
            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.City.Required"))
                .When(x => addressSettings.CityEnabled && x.CityRequired);
            RuleFor(x => x.Address1)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.Address1.Required"))
                .When(x => addressSettings.StreetAddressEnabled && x.StreetAddressRequired);
            RuleFor(x => x.Address2)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.Address2.Required"))
                .When(x => addressSettings.StreetAddress2Enabled && x.StreetAddress2Required);
            RuleFor(x => x.ZipPostalCode)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.ZipPostalCode.Required"))
                .When(x => addressSettings.ZipPostalCodeEnabled && x.ZipPostalCodeRequired);
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.PhoneNumber.Required"))
                .When(x => addressSettings.PhoneEnabled && x.PhoneRequired);
            RuleFor(x => x.FaxNumber)
                .NotEmpty()
                .WithMessageAwait(localizationService.GetResourceAsync("Admin.Address.Fields.FaxNumber.Required"))
                .When(x => addressSettings.FaxEnabled && x.FaxRequired);

            SetDatabaseValidationRules<Address>(dataProvider);
        }
    }
}