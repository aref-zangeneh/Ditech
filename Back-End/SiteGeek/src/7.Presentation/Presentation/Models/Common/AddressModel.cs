using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Presentation.Models.Customer;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Models.Common
{
    public partial record AddressModel : BaseSiteGeekEntityModel
    {
        public AddressModel()
        {
            AvailableStateProvinces = new List<SelectListItem>();
            AvailableCitys = new List<SelectListItem>();
            AvailableZones = new List<SelectListItem>();
            CustomAddressAttributes = new List<AddressAttributeModel>();
        }

        [SiteGeekResourceDisplayName("Address.Fields.FirstName")]
        public string FirstName { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.LastName")]
        public string LastName { get; set; }

        [SiteGeekResourceDisplayName("Address.Fields.NationalCode")]
        public string NationalCode { get; set; }

        [SiteGeekResourceDisplayName("Address.Fields.NationalId")]
        public string NationalId { get; set; }

        [SiteGeekResourceDisplayName("Address.Fields.CitizenCode")]
        public string CitizenCode { get; set; }

        [SiteGeekResourceDisplayName("Address.Fields.IBANNumber")]
        public string IBANNumber { get; set; }

        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Address.Fields.Email")]
        public string Email { get; set; }


        public bool CompanyEnabled { get; set; }
        public bool CompanyRequired { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.Company")]
        public string Company { get; set; }

        public bool StateProvinceEnabled { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.StateProvince")]
        public int? StateProvinceId { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.StateProvince")]
        public string StateProvinceName { get; set; }

        public bool CityEnabled { get; set; }
        public bool ZoneEnabled { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.City")]
        public int? CityId { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.Zone")]
        public int? ZoneId { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.City")]
        public string CityName { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.Zone")]
        public string ZoneName { get; set; }

        public bool CountyEnabled { get; set; }
        public bool CountyRequired { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.County")]
        public string County { get; set; }

        //public bool CityEnabled { get; set; }
        public bool CityRequired { get; set; }
        public bool ZoneRequired { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.City")]
        public string City { get; set; }
        public string Zone { get; set; }

        public bool StreetAddressEnabled { get; set; }
        public bool StreetAddressRequired { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.Address1")]
        public string Address1 { get; set; }

        public bool StreetAddress2Enabled { get; set; }
        public bool StreetAddress2Required { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.Address2")]
        public string Address2 { get; set; }

        public bool ZipPostalCodeEnabled { get; set; }
        public bool ZipPostalCodeRequired { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.ZipPostalCode")]
        public string ZipPostalCode { get; set; }

        public bool PhoneEnabled { get; set; }
        public bool PhoneRequired { get; set; }

        [SiteGeekResourceDisplayName("Address.Fields.PhoneNumber")]
        public string PhoneNumber { get; set; }

        public bool FaxEnabled { get; set; }
        public bool FaxRequired { get; set; }
        [SiteGeekResourceDisplayName("Address.Fields.FaxNumber")]
        public string FaxNumber { get; set; }

        public IList<SelectListItem> AvailableStateProvinces { get; set; }
        public IList<SelectListItem> AvailableCitys { get; set; }
        public IList<SelectListItem> AvailableZones { get; set; }

        public string FormattedCustomAddressAttributes { get; set; }
        public IList<AddressAttributeModel> CustomAddressAttributes { get; set; }

        public static implicit operator AddressModel(CustomerAddressEditModel v)
        {
            throw new NotImplementedException();
        }
    }
}