using Application.Common.Interfaces;
using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Domain;
using Domain.Entities.Catalog.Enums;
using Domain.Entities.Common;
using Domain.Entities.Customers;
using Domain.Entities.Directory;
using Domain.Extensions.Common;
using Framework.Models.Common;
using Framework.Models.Customer;
using Microsoft.AspNetCore.Mvc.Rendering;
using SharedKernel.Defaults;
using SharedKernel.Infrastructure;
using SharedKernel.Settings.Common;

namespace Presentation.Factories
{
    /// <summary>
    /// Represents the address model factory x
    /// </summary>
    public partial class AddressModelFactory : IAddressModelFactory
    {
        #region Fields

        private readonly AddressSettings _addressSettings;
        private readonly IAddressAttributeFormatter _addressAttributeFormatter;
        private readonly IAddressAttributeParser _addressAttributeParser;
        private readonly IAddressAttributeService _addressAttributeService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly ILocalizationService _localizationService;
        private readonly ICityService _cityService;
        private readonly IZoneService _zoneService;

        #endregion

        #region Ctor

        public AddressModelFactory(AddressSettings addressSettings,
            IAddressAttributeFormatter addressAttributeFormatter,
            IAddressAttributeParser addressAttributeParser,
            IAddressAttributeService addressAttributeService,
            IStateProvinceService stateProvinceService,
            IGenericAttributeService genericAttributeService,
            ILocalizationService localizationService,
            ICityService cityService, IZoneService zoneService)
        {
            _addressSettings = addressSettings;
            _addressAttributeFormatter = addressAttributeFormatter;
            _addressAttributeParser = addressAttributeParser;
            _addressAttributeService = addressAttributeService;
            _stateProvinceService = stateProvinceService;
            _genericAttributeService = genericAttributeService;
            _localizationService = localizationService;
            _cityService = cityService;
            _zoneService = zoneService;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Prepare address attributes
        /// </summary>
        /// <param name="model">Address model</param>
        /// <param name="address">Address entity</param>
        /// <param name="overrideAttributesXml">Overridden address attributes in XML format; pass null to use CustomAttributes of address entity</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task PrepareCustomAddressAttributesAsync(AddressModel model,
            Address address, string overrideAttributesXml = "")
        {
            var attributes = await _addressAttributeService.GetAllAddressAttributesAsync();
            foreach (var attribute in attributes)
            {
                var attributeModel = new AddressAttributeModel
                {
                    Id = attribute.Id,
                    Name = await _localizationService.GetLocalizedAsync(attribute, x => x.Name),
                    IsRequired = attribute.IsRequired,
                    AttributeControlType = attribute.AttributeControlType,
                };

                if (attribute.ShouldHaveValues())
                {
                    //values
                    var attributeValues = await _addressAttributeService.GetAddressAttributeValuesAsync(attribute.Id);
                    foreach (var attributeValue in attributeValues)
                    {
                        var attributeValueModel = new AddressAttributeValueModel
                        {
                            Id = attributeValue.Id,
                            Name = await _localizationService.GetLocalizedAsync(attributeValue, x => x.Name),
                            IsPreSelected = attributeValue.IsPreSelected
                        };
                        attributeModel.Values.Add(attributeValueModel);
                    }
                }

                //set already selected attributes
                var selectedAddressAttributes = !string.IsNullOrEmpty(overrideAttributesXml) ?
                    overrideAttributesXml :
                    address?.CustomAttributes;
                switch (attribute.AttributeControlType)
                {
                    case AttributeControlType.DropdownList:
                    case AttributeControlType.RadioList:
                    case AttributeControlType.Checkboxes:
                        {
                            if (!string.IsNullOrEmpty(selectedAddressAttributes))
                            {
                                //clear default selection
                                foreach (var item in attributeModel.Values)
                                    item.IsPreSelected = false;

                                //select new values
                                var selectedValues = await _addressAttributeParser.ParseAddressAttributeValuesAsync(selectedAddressAttributes);
                                foreach (var attributeValue in selectedValues)
                                    foreach (var item in attributeModel.Values)
                                        if (attributeValue.Id == item.Id)
                                            item.IsPreSelected = true;
                            }
                        }
                        break;
                    case AttributeControlType.ReadonlyCheckboxes:
                        {
                            //do nothing
                            //values are already pre-set
                        }
                        break;
                    case AttributeControlType.TextBox:
                    case AttributeControlType.MultilineTextbox:
                        {
                            if (!string.IsNullOrEmpty(selectedAddressAttributes))
                            {
                                var enteredText = _addressAttributeParser.ParseValues(selectedAddressAttributes, attribute.Id);
                                if (enteredText.Any())
                                    attributeModel.DefaultValue = enteredText[0];
                            }
                        }
                        break;
                    case AttributeControlType.ColorSquares:
                    case AttributeControlType.ImageSquares:
                    case AttributeControlType.Datepicker:
                    case AttributeControlType.FileUpload:
                    default:
                        //not supported attribute control types
                        break;
                }

                model.CustomAddressAttributes.Add(attributeModel);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare address model
        /// </summary>
        /// <param name="model">Address model</param>
        /// <param name="address">Address entity</param>
        /// <param name="excludeProperties">Whether to exclude populating of model properties from the entity</param>
        /// <param name="addressSettings">Address settings</param>
        /// <param name="loadCountries">Countries loading function; pass null if countries do not need to load</param>
        /// <param name="prePopulateWithCustomerFields">Whether to populate model properties with the customer fields (used with the customer entity)</param>
        /// <param name="customer">Customer entity; required if prePopulateWithCustomerFields is true</param>
        /// <param name="overrideAttributesXml">Overridden address attributes in XML format; pass null to use CustomAttributes of the address entity</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task PrepareAddressModelAsync(AddressModel model,
            Address address, bool excludeProperties,
            AddressSettings addressSettings,
            Func<Task<IList<StateProvince>>> loadCountries = null,
            bool prePopulateWithCustomerFields = false,
            Customer customer = null,
            string overrideAttributesXml = "")
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (addressSettings == null)
                throw new ArgumentNullException(nameof(addressSettings));

            if (!excludeProperties && address != null)
            {
                model.Id = address.Id;
                model.FirstName = address.FirstName;
                model.LastName = address.LastName;
                model.Email = address.Email;
                model.Company = address.Company;
                model.Zone = address.Zone;
                model.ZoneId = address.ZoneId;
                model.StateProvinceId = address.StateProvinceId;
                model.StateProvinceName = await _stateProvinceService.GetStateProvinceByAddressAsync(address) is StateProvince stateProvince ? await _localizationService.GetLocalizedAsync(stateProvince, x => x.Name) : null;
                model.CityId = address.CityId;
                model.CityName = await _cityService.GetCityByAddressAsync(address) is City city ? await _localizationService.GetLocalizedAsync(city, x => x.Name) : null;
                model.ZoneName = await _zoneService.GetZoneByAddressAsync(address) is Zone zone ? await _localizationService.GetLocalizedAsync(zone, x => x.Name) : null;
                model.County = address.County;
                model.City = address.City;
                model.Address1 = address.Address1;
                model.Address2 = address.Address2;
                model.ZipPostalCode = address.ZipPostalCode;
                model.PhoneNumber = address.PhoneNumber;
                model.FaxNumber = address.FaxNumber;
                model.NationalCode = address.NationalCode;
                model.CitizenCode = address.CitizenCode;
            }

            if (address == null && prePopulateWithCustomerFields)
            {
                if (customer == null)
                    throw new Exception("Customer cannot be null when prepopulating an address");
                model.Email = customer.Email;
                model.FirstName = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.FirstNameAttribute);
                model.LastName = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.LastNameAttribute);
                model.Company = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.CompanyAttribute);
                model.Address1 = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.StreetAddressAttribute);
                model.Address2 = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.StreetAddress2Attribute);
                model.ZipPostalCode = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.ZipPostalCodeAttribute);
                model.City = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.CityAttribute);
                model.County = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.CountyAttribute);
                model.PhoneNumber = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.PhoneAttribute);
                model.FaxNumber = await _genericAttributeService.GetAttributeAsync<string>(customer, SiteGeekCustomerDefaults.FaxAttribute);
                model.NationalCode = customer.NationalCode;
                model.CitizenCode = customer.CitizenCode;
            }

            //countries and states
            if (addressSettings.StateProvinceEnabled && loadCountries != null)
            {
                var countries = await loadCountries();

                if (_addressSettings.PreselectStateProvinceIfOnlyOne && countries.Count == 1)
                {
                    model.StateProvinceId = countries[0].Id;
                }
                else
                {
                    model.AvailableStateProvinces.Add(new SelectListItem { Text = await _localizationService.GetResourceAsync("Address.SelectStateProvince"), Value = "0" });
                    //model.StateProvinceId = countries[0].Id;
                }

                foreach (var c in countries)
                {
                    model.AvailableStateProvinces.Add(new SelectListItem
                    {
                        Text = await _localizationService.GetLocalizedAsync(c, x => x.Name),
                        Value = c.Id.ToString(),
                        Selected = c.Id == model.StateProvinceId
                    });
                }

                if (addressSettings.CityEnabled)
                {
                    var languageId = (await EngineContext.Current.Resolve<IWorkContext>().GetWorkingLanguageAsync()).Id;
                    var citys = (await _cityService
                        .GetCitysByStateProvinceIdAsync(model.StateProvinceId ?? 0, languageId))
                        .ToList();

                    var zones = (await _zoneService
                        .GetZonesByCityIdAsync(model.CityId ?? 0, languageId))
                        .ToList();

                    if (citys.Any())
                    {
                        model.AvailableCitys.Add(new SelectListItem { Text = await _localizationService.GetResourceAsync("Address.SelectState"), Value = "0" });

                        foreach (var s in citys)
                        {
                            model.AvailableCitys.Add(new SelectListItem
                            {
                                Text = await _localizationService.GetLocalizedAsync(s, x => x.Name),
                                Value = s.Id.ToString(),
                                Selected = (s.Id == model.CityId)
                            });
                        }

                        if (zones.Any())
                        {
                            model.AvailableZones.Add(new SelectListItem { Text = await _localizationService.GetResourceAsync("Address.SelectZone"), Value = "0" });

                            foreach (var s in zones)
                            {
                                model.AvailableZones.Add(new SelectListItem
                                {
                                    Text = await _localizationService.GetLocalizedAsync(s, x => x.Name),
                                    Value = s.Id.ToString(),
                                    Selected = (s.Id == model.ZoneId)
                                });
                            }
                        }
                    }
                    else
                    {
                        var anyStateProvinceSelected = model.AvailableStateProvinces.Any(x => x.Selected);
                        model.AvailableCitys.Add(new SelectListItem
                        {
                            Text = await _localizationService.GetResourceAsync(anyStateProvinceSelected ? "Address.Other" : "Address.SelectState"),
                            Value = "0"
                        });
                    }
                }
            }

            //form fields
            model.CompanyEnabled = addressSettings.CompanyEnabled;
            model.CompanyRequired = addressSettings.CompanyRequired;
            model.StreetAddressEnabled = addressSettings.StreetAddressEnabled;
            model.StreetAddressRequired = addressSettings.StreetAddressRequired;
            model.StreetAddress2Enabled = addressSettings.StreetAddress2Enabled;
            model.StreetAddress2Required = addressSettings.StreetAddress2Required;
            model.ZipPostalCodeEnabled = addressSettings.ZipPostalCodeEnabled;
            model.ZipPostalCodeRequired = addressSettings.ZipPostalCodeRequired;
            model.CityEnabled = addressSettings.CityEnabled;
            model.CityRequired = addressSettings.CityRequired;
            model.CountyEnabled = addressSettings.CountyEnabled;
            model.CountyRequired = addressSettings.CountyRequired;
            model.StateProvinceEnabled = addressSettings.StateProvinceEnabled;
            model.CityEnabled = addressSettings.CityEnabled;
            model.PhoneEnabled = addressSettings.PhoneEnabled;
            model.PhoneRequired = addressSettings.PhoneRequired;
            model.FaxEnabled = addressSettings.FaxEnabled;
            model.FaxRequired = addressSettings.FaxRequired;

            //customer attribute services
            if (_addressAttributeService != null && _addressAttributeParser != null)
            {
                await PrepareCustomAddressAttributesAsync(model, address, overrideAttributesXml);
            }
            if (_addressAttributeFormatter != null && address != null)
            {
                model.FormattedCustomAddressAttributes = await _addressAttributeFormatter.FormatAttributesAsync(address.CustomAttributes);
            }
        }


        public virtual async Task<CustomerInformationModel> PrepareCustomerInformation(Customer customer)
        {
            return new CustomerInformationModel()
            {
                Firstname = customer.Firstname,
                Lastname = customer.Lastname,
                Job = customer.JobName,
                NationalCode = customer.NationalCode,
                CitizenCode = customer.CitizenCode,
                Sheba = customer.IBANNumber
            };
        }

        public virtual async Task<CustomerLegalInformationModel> PrepareCustomerLegalInformation(Customer customer)
        {
            return new CustomerLegalInformationModel()
            {
                EconomicCode = customer.EconomicCode,
                Companyname = customer.Company,
                RegistrationNumber = customer.RegistrationNumber,
                NationalId = customer.NationalId
            };
        }
        #endregion
    }
}