using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Customer
{
    public partial record CustomerInfoModel : BaseSiteGeekModel
    {
        public CustomerInfoModel()
        {
            AvailableTimeZones = new List<SelectListItem>();
            AvailableCountries = new List<SelectListItem>();
            AvailableStates = new List<SelectListItem>();
            AssociatedExternalAuthRecords = new List<AssociatedExternalAuthModel>();
            CustomerAttributes = new List<CustomerAttributeModel>();
            GdprConsents = new List<GdprConsentModel>();
            LegalAddress = new AddressModel();
            LegalInformation = new CustomerLegalInformationModel();
            Information = new CustomerInformationModel();
        }
        public CustomerInformationModel Information { get; set; }
        public CustomerLegalInformationModel LegalInformation { get; set; }
        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Account.Fields.Email")]
        public string Email { get; set; }
        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Account.Fields.EmailToRevalidate")]
        public string EmailToRevalidate { get; set; }

        public bool CheckUsernameAvailabilityEnabled { get; set; }
        public bool AllowUsersToChangeUsernames { get; set; }
        public bool UsernamesEnabled { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.Username")]
        public string Username { get; set; }

        //form fields & properties
        public bool GenderEnabled { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.Gender")]
        public bool? Gender { get; set; }

        public bool FirstNameEnabled { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.FirstName")]
        public string FirstName { get; set; }
        public bool FirstNameRequired { get; set; }
        public bool LastNameEnabled { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.LastName")]
        public string LastName { get; set; }
        public bool LastNameRequired { get; set; }

        public bool DateOfBirthEnabled { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.DateOfBirth")]
        public int? DateOfBirthDay { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.DateOfBirth")]
        public int? DateOfBirthMonth { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.DateOfBirth")]
        public int? DateOfBirthYear { get; set; }
        public bool DateOfBirthRequired { get; set; }
        public DateTime? ParseDateOfBirth()
        {
            if (!DateOfBirthYear.HasValue || !DateOfBirthMonth.HasValue || !DateOfBirthDay.HasValue)
                return null;

            DateTime? dateOfBirth = null;
            try
            {
                dateOfBirth = new DateTime(DateOfBirthYear.Value, DateOfBirthMonth.Value, DateOfBirthDay.Value);
            }
            catch { }
            return dateOfBirth;
        }

        public bool CompanyEnabled { get; set; }
        public bool CompanyRequired { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.Company")]
        public string Company { get; set; }

        public bool StreetAddressEnabled { get; set; }
        public bool StreetAddressRequired { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.StreetAddress")]
        public string StreetAddress { get; set; }

        public bool StreetAddress2Enabled { get; set; }
        public bool StreetAddress2Required { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.StreetAddress2")]
        public string StreetAddress2 { get; set; }

        public bool ZipPostalCodeEnabled { get; set; }
        public bool ZipPostalCodeRequired { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.ZipPostalCode")]
        public string ZipPostalCode { get; set; }

        public bool CityEnabled { get; set; }
        public bool CityRequired { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.City")]
        public string City { get; set; }

        public bool CountyEnabled { get; set; }
        public bool CountyRequired { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.County")]
        public string County { get; set; }

        public bool StateProvinceEnabled { get; set; }
        public bool StateProvinceRequired { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.StateProvince")]
        public int StateProvinceId { get; set; }
        public IList<SelectListItem> AvailableCountries { get; set; }

        //public bool CityEnabled { get; set; }
        //public bool CityRequired { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.City")]
        public int CityId { get; set; }
        public IList<SelectListItem> AvailableStates { get; set; }

        public bool PhoneEnabled { get; set; }
        public bool PhoneRequired { get; set; }
        [DataType(DataType.PhoneNumber)]
        [SiteGeekResourceDisplayName("Account.Fields.Phone")]
        public string Phone { get; set; }

        public bool FaxEnabled { get; set; }
        public bool FaxRequired { get; set; }
        [DataType(DataType.PhoneNumber)]
        [SiteGeekResourceDisplayName("Account.Fields.Fax")]
        public string Fax { get; set; }

        public bool NewsletterEnabled { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.Newsletter")]
        public bool Newsletter { get; set; }

        //preferences
        public bool SignatureEnabled { get; set; }
        [SiteGeekResourceDisplayName("Account.Fields.Signature")]
        public string Signature { get; set; }

        //time zone
        [SiteGeekResourceDisplayName("Account.Fields.TimeZone")]
        public string TimeZoneId { get; set; }
        public bool AllowCustomersToSetTimeZone { get; set; }
        public IList<SelectListItem> AvailableTimeZones { get; set; }

        public Guid CustomerGuid { get; set; }

        //EU VAT
        [SiteGeekResourceDisplayName("Account.Fields.VatNumber")]
        public string VatNumber { get; set; }
        public string VatNumberStatusNote { get; set; }
        public bool DisplayVatNumber { get; set; }

        //external authentication
        [SiteGeekResourceDisplayName("Account.AssociatedExternalAuth")]
        public IList<AssociatedExternalAuthModel> AssociatedExternalAuthRecords { get; set; }
        public int NumberOfExternalAuthenticationProviders { get; set; }
        public bool AllowCustomersToRemoveAssociations { get; set; }

        public IList<CustomerAttributeModel> CustomerAttributes { get; set; }

        public IList<GdprConsentModel> GdprConsents { get; set; }
        public int BillingAddressId { get; set; }
        public string Sheba { get; set; }
        public string NationalCode { get; set; }
        public string CitizenCode { get; set; }
        public string NationalId { get; set; }
        public string Job { get; set; }
        public int? PersonAddressId { get; set; }
        public int? LegalAddressId { get; set; }
        public AddressModel LegalAddress { get; set; }
        public bool IsPasswordExpired { get; set; }
        public bool HasUnpaidOrder { get; set; }
        public int CustomerClubLevelId { get; set; }
        public string CustomerClubLevelSystemName { get; set; }
        public string CustomerClubLevelName { get; set; }
        public int CustomerClubPoint { get; set; }
        public int TotalOrdersCount { get; set; }
        public decimal TotalOrdersValue { get; set; }
        public int TotalItems { get; set; }
        public int NextLevelRequiredPoints { get; set; }
        public int Id { get; set; }
        public DateTime? BirthdayDateTimeUtc { get; set; }




        #region Nested classes

        public partial record AssociatedExternalAuthModel : BaseSiteGeekEntityModel
        {
            public string Email { get; set; }

            public string ExternalIdentifier { get; set; }

            public string AuthMethodName { get; set; }
        }

        #endregion


    }
}