using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer search model
    /// </summary>
    public partial record CustomerSearchModel : BaseSearchModel, IAclSupportedModel
    {
        #region Ctor

        public CustomerSearchModel()
        {
            SelectedCustomerRoleIds = new List<int>();
            AvailableCustomerRoles = new List<SelectListItem>();
            AvailableLegals = new List<SelectListItem>();
            AvailableCitys = new List<SelectListItem>();
            AvailableStateProvinces = new List<SelectListItem>();
            AvailableZones = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.CustomerRoles")]
        public IList<int> SelectedCustomerRoleIds { get; set; }

        public IList<SelectListItem> AvailableCustomerRoles { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchEmail")]
        public string SearchEmail { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchUsername")]
        public string SearchUsername { get; set; }

        public bool UsernamesEnabled { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchFirstName")]
        public string SearchFirstName { get; set; }
        public bool FirstNameEnabled { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchLastName")]
        public string SearchLastName { get; set; }
        public bool LastNameEnabled { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchDateOfBirth")]
        public string SearchDayOfBirth { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchDateOfBirth")]
        public string SearchMonthOfBirth { get; set; }

        public bool DateOfBirthEnabled { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchCompany")]
        public string SearchCompany { get; set; }

        public bool CompanyEnabled { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchPhone")]
        public string SearchPhone { get; set; }

        public bool PhoneEnabled { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchZipCode")]
        public string SearchZipPostalCode { get; set; }

        public bool ZipPostalCodeEnabled { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchIpAddress")]
        public string SearchIpAddress { get; set; }

        public bool AvatarEnabled { get; internal set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchStateProvince")]
        public int SearchStateProvince { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchCity")]
        public int SearchCity { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.Customers.List.SearchZone")]
        public int SearchZone { get; set; }

        [SiteGeekResourceDisplayName("Admin.Promotions.Discounts.List.SearchCreatedFromUtc")]
        [UIHint("DateNullable")]
        public DateTime? SearchCreatedFromUtc { get; set; }

        [SiteGeekResourceDisplayName("Admin.Promotions.Discounts.List.SearchCreatedToUtc")]
        [UIHint("DateNullable")]
        public DateTime? SearchCreatedToUtc { get; set; }

        [SiteGeekResourceDisplayName("Admin.Promotions.Discounts.List.Legal")]
        public bool? Legal { get; set; }

        public IList<SelectListItem> AvailableLegals { get; set; }

        public IList<SelectListItem> AvailableCitys { get; set; }

        public IList<SelectListItem> AvailableStateProvinces { get; set; }

        public IList<SelectListItem> AvailableZones { get; set; }

        #endregion
    }
}