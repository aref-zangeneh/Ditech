using Domain.Primitives;

namespace Domain.Entities.Customers;

/// <summary>
/// Represents a customer
/// </summary>
public partial class Customer : BaseEntity, ISoftDeletedEntity
{
    /// <summary>
    /// Gets or sets the customer GUID
    /// </summary>
    public Guid CustomerGuid { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the username
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the street address
    /// </summary>
    public string StreetAddress { get; set; }

    /// <summary>
    /// Gets or sets the date of birth
    /// </summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>
    /// Gets or sets the language id
    /// </summary>
    public int? LanguageId { get; set; }

    /// <summary>
    /// Gets or sets the zip
    /// </summary>
    public string ZipPostalCode { get; set; }

    /// <summary>
    /// Gets or sets the state province id
    /// </summary>
    public int StateProvinceId { get; set; }

    /// <summary>
    /// Gets or sets the street address 2
    /// </summary>
    public string StreetAddress2 { get; set; }

    /// <summary>
    /// Gets or sets the currency id
    /// </summary>
    public int? CurrencyId { get; set; }

    /// <summary>
    /// Gets or sets the city
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// Gets or sets the email
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the phone number
    /// </summary>
    public string Phone { get; set; }

    /// <summary>
    /// Gets or sets the national code
    /// </summary>
    public string NationalCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the fax
    /// </summary>
    public string Fax { get; set; }

    /// <summary>
    /// Gets or sets the national id
    /// </summary>
    public string NationalId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the citizen code
    /// </summary>
    public string CitizenCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or stes the economic code
    /// </summary>
    public string EconomicCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or set the firstname
    /// </summary>
    public string Firstname { get; set; } = string.Empty;

    /// <summary>
    /// Gets or set the lastname
    /// </summary>
    public string Lastname { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the international bank account number
    /// </summary>
    public string IBANNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or set a value indicating whether we should use legal info by default for this user or not
    /// </summary>
    public bool? UseLegalInfo { get; set; }

    /// <summary>
    /// Gets or sets the registration number
    /// </summary>
    public string RegistrationNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the job name
    /// </summary>
    public string JobName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Company
    /// </summary>
    public string Company { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the email that should be re-validated. Used in scenarios when a customer is already registered and wants to change an email address.
    /// </summary>
    public string EmailToRevalidate { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the admin comment
    /// </summary>
    public string AdminComment { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the customer is tax exempt
    /// </summary>
    public bool IsTaxExempt { get; set; }

    /// <summary>
    /// Gets or sets the affiliate identifier
    /// </summary>
    public int AffiliateId { get; set; }

    /// <summary>
    /// Gets or sets the vendor identifier with which this customer is associated (maganer)
    /// </summary>
    public int VendorId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this customer has some products in the shopping cart
    /// <remarks>The same as if we run ShoppingCartItems.Count > 0
    /// We use this property for performance optimization:
    /// if this property is set to false, then we do not need to load "ShoppingCartItems" navigation property for each page load
    /// It's used only in a couple of places in the presenation layer
    /// </remarks>
    /// </summary>
    public bool HasShoppingCartItems { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the customer is required to re-login
    /// </summary>
    public bool RequireReLogin { get; set; }

    /// <summary>
    /// Gets or sets a value indicating number of failed login attempts (wrong password)
    /// </summary>
    public int FailedLoginAttempts { get; set; }

    /// <summary>
    /// Gets or sets the date and time until which a customer cannot login (locked out)
    /// </summary>
    public DateTime? CannotLoginUntilDateUtc { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the customer is active
    /// </summary>
    public bool Active { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the customer has been deleted
    /// </summary>
    public bool Deleted { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the customer account is system
    /// </summary>
    public bool IsSystemAccount { get; set; }

    /// <summary>
    /// Gets or sets the customer system name
    /// </summary>
    public string SystemName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the last IP address
    /// </summary>
    public string LastIpAddress { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time of last login
    /// </summary>
    public DateTime? LastLoginDateUtc { get; set; }

    /// <summary>
    /// Gets or sets the date and time of last activity
    /// </summary>
    public DateTime LastActivityDateUtc { get; set; }

    /// <summary>
    ///  Gets or sets the store identifier in which customer registered
    /// </summary>
    public int RegisteredInStoreId { get; set; }

    /// <summary>
    /// Gets or sets the billing address identifier
    /// </summary>
    public int? BillingAddressId { get; set; }

    /// <summary>
    /// Gets or sets the shipping address identifier
    /// </summary>
    public int? ShippingAddressId { get; set; }

    /// <summary>
    /// Gets or sets the customer birthday datetime 
    /// </summary>
    public DateTime? BirthdayDateTimeUtc { get; set; }

    /// <summary>
    /// Gets or sets the sex
    /// </summary>
    public bool? Sex { get; set; }

    /// <summary>
    /// Gets or sets the gender
    /// </summary>
    public string Gender { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the customer is required to change password
    /// </summary>
    public bool MustChangePassword { get; set; }

    /// <summary>
    /// Gets or sets the vat number
    /// </summary>
    public string VatNumber { get; set; }

    /// <summary>
    /// Gets or sets the vat number status id
    /// </summary>
    public int VatNumberStatusId { get; set; }

    /// <summary>
    /// Gets or sets the custom attributes
    /// </summary>
    public string CustomCustomerAttributesXML { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether multi-factor authentication is enabled for this customer
    /// </summary>
    public bool? IsMultiFactorAuthenticationEnabled { get; set; }
}