using Domain.Entities.Catalog.Enums;
using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Common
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

        [SiteGeekResourceDisplayName("Admin.Address.Fields.FirstName")]
        public string FirstName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.LastName")]
        public string LastName { get; set; }

        [DataType(DataType.EmailAddress)]
        [SiteGeekResourceDisplayName("Admin.Address.Fields.Email")]
        public string Email { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.Company")]
        public string Company { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.StateProvince")]
        public int? StateProvinceId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.StateProvince")]
        public string StateProvinceName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.City")]
        public int? CityId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.City")]
        public string CityName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.Zone")]
        public int? ZoneId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.Zone")]
        public string ZoneName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.Address1")]
        public string Address1 { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.City")]
        public string City { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.County")]
        public string County { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.Address2")]
        public string Address2 { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.ZipPostalCode")]
        public string ZipPostalCode { get; set; }

        [DataType(DataType.PhoneNumber)]
        [SiteGeekResourceDisplayName("Admin.Address.Fields.PhoneNumber")]
        public string PhoneNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.LandlinePhone")]
        public string LandlinePhone { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.NationalCode")]
        public string NationalCode { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.CitizenCode")]
        public string CitizenCode { get; set; }

        [SiteGeekResourceDisplayName("Admin.Address.Fields.FaxNumber")]
        public string FaxNumber { get; set; }

        //address in HTML format (usually used in grids)
        [SiteGeekResourceDisplayName("Admin.Address")]
        public string AddressHtml { get; set; }

        //formatted custom address attributes
        public string FormattedCustomAddressAttributes { get; set; }
        public IList<AddressAttributeModel> CustomAddressAttributes { get; set; }

        public IList<SelectListItem> AvailableStateProvinces { get; set; }
        public IList<SelectListItem> AvailableCitys { get; set; }
        public IList<SelectListItem> AvailableZones { get; set; }

        public bool FirstNameRequired { get; set; }
        public bool LastNameRequired { get; set; }
        public bool EmailRequired { get; set; }
        public bool CompanyRequired { get; set; }
        public bool StateProvinceRequired { get; set; }
        public bool CityRequired { get; set; }
        public bool CountyRequired { get; set; }
        public bool StreetAddressRequired { get; set; }
        public bool StreetAddress2Required { get; set; }
        public bool ZipPostalCodeRequired { get; set; }
        public bool PhoneRequired { get; set; }
        public bool FaxRequired { get; set; }

        #region Nested classes

        public partial record AddressAttributeModel : BaseSiteGeekEntityModel
        {
            public AddressAttributeModel()
            {
                Values = new List<AddressAttributeValueModel>();
            }

            public string Name { get; set; }

            public bool IsRequired { get; set; }

            /// <summary>
            /// Selected value for textboxes
            /// </summary>
            public string DefaultValue { get; set; }

            public AttributeControlType AttributeControlType { get; set; }

            public IList<AddressAttributeValueModel> Values { get; set; }
        }

        public partial record AddressAttributeValueModel : BaseSiteGeekEntityModel
        {
            public string Name { get; set; }

            public bool IsPreSelected { get; set; }
        }

        #endregion
    }
}