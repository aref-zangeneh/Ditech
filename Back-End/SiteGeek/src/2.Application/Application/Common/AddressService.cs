using Application.Common.Interfaces;
using Application.Directory.Interfaces;
using Domain.Defaults;
using Domain.Entities.Common;
using Domain.Interfaces.Persistence;
using SharedKernel.Extensions.Data;
using SharedKernel.Settings.Common;


namespace Application.Common;

public partial class AddressService : IAddressService
{
    #region Fields

    private readonly AddressSettings _addressSettings;
    private readonly IAddressAttributeParser _addressAttributeParser;
    private readonly IAddressAttributeService _addressAttributeService;
    private readonly IStateProvinceService _stateProvinceService;
    private readonly IRepository<Address> _addressRepository;
    private readonly ICityService _cityService;

    #endregion

    #region Ctor

    public AddressService(AddressSettings addressSettings,
        IAddressAttributeParser addressAttributeParser,
        IAddressAttributeService addressAttributeService,
        IStateProvinceService stateProvinceService,
        IRepository<Address> addressRepository,
        ICityService cityService)
    {
        _addressSettings = addressSettings;
        _addressAttributeParser = addressAttributeParser;
        _addressAttributeService = addressAttributeService;
        _stateProvinceService = stateProvinceService;
        _addressRepository = addressRepository;
        _cityService = cityService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Deletes an address
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteAddressAsync(Address address)
    {
        await _addressRepository.DeleteAsync(address);
    }

    /// <summary>
    /// Gets total number of addresses by stateProvince identifier
    /// </summary>
    /// <param name="stateProvinceId">StateProvince identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the number of addresses
    /// </returns>
    public virtual async Task<int> GetAddressTotalByStateProvinceIdAsync(int stateProvinceId)
    {
        if (stateProvinceId == 0)
            return 0;

        var query = from a in _addressRepository.Table
                    where a.CityId == stateProvinceId
                    select a;

        return await query.CountAsync();
    }

    /// <summary>
    /// Gets total number of addresses by City identifier
    /// </summary>
    /// <param name="cityId">State/province identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the number of addresses
    /// </returns>
    public virtual async Task<int> GetAddressTotalByCityIdAsync(int cityId)
    {
        if (cityId == 0)
            return 0;

        var query = from a in _addressRepository.Table
                    where a.CityId == cityId
                    select a;

        return await query.CountAsync();
    }

    /// <summary>
    /// Gets an address by address identifier
    /// </summary>
    /// <param name="addressId">Address identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the address
    /// </returns>
    public virtual async Task<Address> GetAddressByIdAsync(int addressId)
    {
        return await _addressRepository.GetByIdAsync(addressId,
            cache => cache.PrepareKeyForShortTermCache(SiteGeekEntityCacheDefaults<Address>.ByIdCacheKey, addressId));
    }

    /// <summary>
    /// Inserts an address
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertAddressAsync(Address address)
    {
        if (address == null)
            throw new ArgumentNullException(nameof(address));

        address.CreatedOnUtc = DateTime.UtcNow;

        //some validation
        if (address.CityId == 0)
            address.CityId = null;
        if (address.StateProvinceId == 0)
            address.StateProvinceId = null;
        if (address.ZoneId == 0)
            address.ZoneId = null;

        await _addressRepository.InsertAsync(address);
    }

    /// <summary>
    /// Updates the address
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateAddressAsync(Address address)
    {
        if (address == null)
            throw new ArgumentNullException(nameof(address));

        //some validation
        if (address.CityId == 0)
            address.CityId = null;

        if (address.ZoneId == 0)
            address.ZoneId = null;

        await _addressRepository.UpdateAsync(address);
    }

    /// <summary>
    /// Gets a value indicating whether address is valid (can be saved)
    /// </summary>
    /// <param name="address">Address to validate</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result
    /// </returns>
    public virtual async Task<bool> IsAddressValidAsync(Address address)
    {
        if (address == null)
            throw new ArgumentNullException(nameof(address));

        if (string.IsNullOrWhiteSpace(address.FirstName))
            return false;

        if (string.IsNullOrWhiteSpace(address.LastName))
            return false;

        //if (string.IsNullOrWhiteSpace(address.Email))
        //    return false;

        if (_addressSettings.CompanyEnabled &&
            _addressSettings.CompanyRequired &&
            string.IsNullOrWhiteSpace(address.Company))
            return false;

        if (_addressSettings.StreetAddressEnabled &&
            _addressSettings.StreetAddressRequired &&
            string.IsNullOrWhiteSpace(address.Address1))
            return false;

        if (_addressSettings.StreetAddress2Enabled &&
            _addressSettings.StreetAddress2Required &&
            string.IsNullOrWhiteSpace(address.Address2))
            return false;

        if (_addressSettings.ZipPostalCodeEnabled &&
            _addressSettings.ZipPostalCodeRequired &&
            string.IsNullOrWhiteSpace(address.ZipPostalCode))
            return false;

        if (_addressSettings.StateProvinceEnabled)
        {
            var stateProvince = await _cityService.GetCityByAddressAsync(address);
            if (stateProvince == null)
                return false;

            if (_addressSettings.CityEnabled)
            {
                var states = await _cityService.GetCitysByStateProvinceIdAsync(stateProvince.StateProvinceId);
                if (states.Any())
                {
                    if (address.CityId == null || address.CityId.Value == 0)
                        return false;

                    var state = states.FirstOrDefault(x => x.Id == address.CityId.Value);
                    if (state == null)
                        return false;
                }
            }
        }

        if (_addressSettings.CountyEnabled &&
            _addressSettings.CountyRequired &&
            string.IsNullOrWhiteSpace(address.County))
            return false;

        address.City = _cityService.GetCityByIdAsync(address.CityId.Value).Result.Name;
        if (_addressSettings.CityEnabled &&
            _addressSettings.CityRequired &&
            string.IsNullOrWhiteSpace(address.City))
            return false;

        if (_addressSettings.PhoneEnabled &&
            _addressSettings.PhoneRequired &&
            string.IsNullOrWhiteSpace(address.PhoneNumber))
            return false;

        if (_addressSettings.FaxEnabled &&
            _addressSettings.FaxRequired &&
            string.IsNullOrWhiteSpace(address.FaxNumber))
            return false;

        var requiredAttributes = (await _addressAttributeService.GetAllAddressAttributesAsync()).Where(x => x.IsRequired);

        foreach (var requiredAttribute in requiredAttributes)
        {
            var value = _addressAttributeParser.ParseValues(address.CustomAttributes, requiredAttribute.Id);

            if (!value.Any() || string.IsNullOrEmpty(value[0]))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Find an address
    /// </summary>
    /// <param name="source">Source</param>
    /// <param name="firstName">First name</param>
    /// <param name="lastName">Last name</param>
    /// <param name="phoneNumber">Phone number</param>
    /// <param name="email">Email</param>
    /// <param name="faxNumber">Fax number</param>
    /// <param name="company">Company</param>
    /// <param name="address1">Address 1</param>
    /// <param name="address2">Address 2</param>
    /// <param name="city">City</param>
    /// <param name="county">County</param>
    /// <param name="cityId">State/province identifier</param>
    /// <param name="zipPostalCode">Zip postal code</param>
    /// <param name="stateProvinceId">StateProvince identifier</param>
    /// <param name="customAttributes">Custom address attributes (XML format)</param>
    /// <returns>Address</returns>
    public virtual Address FindAddress(List<Address> source, string firstName, string lastName, string phoneNumber, string email,
        string faxNumber, string company, string address1, string address2, string city, string county, int? cityId,
        string zipPostalCode, int? stateProvinceId, string customAttributes)
    {
        return source.Find(a => (string.IsNullOrEmpty(a.FirstName) && string.IsNullOrEmpty(firstName) || a.FirstName == firstName) &&
        (string.IsNullOrEmpty(a.LastName) && string.IsNullOrEmpty(lastName) || a.LastName == lastName) &&
        (string.IsNullOrEmpty(a.PhoneNumber) && string.IsNullOrEmpty(phoneNumber) || a.PhoneNumber == phoneNumber) &&
        (string.IsNullOrEmpty(a.Email) && string.IsNullOrEmpty(email) || a.Email == email) &&
        (string.IsNullOrEmpty(a.FaxNumber) && string.IsNullOrEmpty(faxNumber) || a.FaxNumber == faxNumber) &&
        (string.IsNullOrEmpty(a.Company) && string.IsNullOrEmpty(company) || a.Company == company) &&
        (string.IsNullOrEmpty(a.Address1) && string.IsNullOrEmpty(address1) || a.Address1 == address1) &&
        (string.IsNullOrEmpty(a.Address2) && string.IsNullOrEmpty(address2) || a.Address2 == address2) &&
        (string.IsNullOrEmpty(a.City) && string.IsNullOrEmpty(city) || a.City == city) &&
        (string.IsNullOrEmpty(a.County) && string.IsNullOrEmpty(county) || a.County == county) &&
        (a.CityId == null && (cityId == null || cityId == 0) || a.CityId != null && a.CityId == cityId) &&
        (string.IsNullOrEmpty(a.ZipPostalCode) && string.IsNullOrEmpty(zipPostalCode) || a.ZipPostalCode == zipPostalCode) &&
        (a.StateProvinceId == null && (stateProvinceId == null || stateProvinceId == 0) || a.StateProvinceId != null && a.StateProvinceId == stateProvinceId) &&
        //actually we should parse custom address attribute (in case if "Display order" is changed) and then compare
        //bu we simplify this process and simply compare their values in XML
        (string.IsNullOrEmpty(a.CustomAttributes) && string.IsNullOrEmpty(customAttributes) || a.CustomAttributes == customAttributes));
    }

    /// <summary>
    /// Clone address
    /// </summary>
    /// <returns>A deep copy of address</returns>
    public virtual Address CloneAddress(Address address)
    {
        var addr = new Address
        {
            FirstName = address.FirstName,
            LastName = address.LastName,
            Email = address.Email,
            Company = address.Company,
            CityId = address.CityId,
            County = address.County,
            City = address.City,
            Address1 = address.Address1,
            Address2 = address.Address2,
            ZipPostalCode = address.ZipPostalCode,
            PhoneNumber = address.PhoneNumber,
            FaxNumber = address.FaxNumber,
            CustomAttributes = address.CustomAttributes,
            CreatedOnUtc = address.CreatedOnUtc,
            ZoneId = address.ZoneId,
            Id = address.Id,
            StateProvinceId = address.StateProvinceId,
            NationalCode = address.NationalCode,
            CitizenCode = address.CitizenCode
        };

        return addr;
    }

    #endregion
}
