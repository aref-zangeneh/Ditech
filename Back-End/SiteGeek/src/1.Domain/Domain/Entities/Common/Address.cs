using Domain.Primitives;

namespace Domain.Entities.Common;

/// <summary>
/// Address
/// </summary>
public partial class Address : BaseEntity
{
    /// <summary>
    /// Gets or sets the first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the email
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the land line phone
    /// </summary>
    public string LandlinePhone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the National Code
    /// </summary>
    public string NationalCode { get; set; } = string.Empty;

    /// <summary>
    /// gets or sets the Citizen Code
    /// </summary>
    public string CitizenCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the company
    /// </summary>
    public string Company { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the stateProvince identifier
    /// </summary>
    public int? StateProvinceId { get; set; }

    /// <summary>
    /// Gets or sets the state/province identifier
    /// </summary>
    public int? CityId { get; set; }

    /// <summary>
    /// Gets or sets the zone identifier
    /// </summary>
    public int? ZoneId { get; set; }

    /// <summary>
    /// Gets or sets the county
    /// </summary>
    public string County { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the city
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the zone
    /// </summary>
    public string Zone { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address 1
    /// </summary>
    public string Address1 { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address 2
    /// </summary>
    public string Address2 { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the zip/postal code
    /// </summary>
    public string ZipPostalCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the phone number
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the fax number
    /// </summary>
    public string FaxNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the custom attributes (see "AddressAttribute" entity for more info)
    /// </summary>
    public string CustomAttributes { get; set; } = string.Empty;
}