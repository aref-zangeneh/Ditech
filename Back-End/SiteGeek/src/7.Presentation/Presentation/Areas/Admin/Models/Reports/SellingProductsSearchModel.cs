using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a bestseller search model
    /// </summary>
    public partial record SellingProductSearchModel : BaseSearchModel
    {
        #region Ctor

        public SellingProductSearchModel()
        {
            AvailableStores = new List<SelectListItem>();
            AvailableOrderStatuses = new List<SelectListItem>();
            AvailablePaymentStatuses = new List<SelectListItem>();
            AvailableCategories = new List<SelectListItem>();
            AvailableManufacturers = new List<SelectListItem>();
            AvailableCountries = new List<SelectListItem>();
            AvailableVendors = new List<SelectListItem>();
            AvailableCustomerTypes = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.StartDate")]
        [UIHint("DateNullable")]
        public DateTime? StartDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.EndDate")]
        [UIHint("DateNullable")]
        public DateTime? EndDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.Store")]
        public int StoreId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.OrderStatus")]
        public int OrderStatusId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.PaymentStatus")]
        public int PaymentStatusId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.Category")]
        public int CategoryId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.Manufacturer")]
        public int ManufacturerId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.BillingStateProvince")]
        public int BillingStateProvinceId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.Vendor")]
        public int VendorId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.Bestsellers.CustomerTypeId")]
        public bool? CustomerTypeId { get; set; }

        public IList<SelectListItem> AvailableStores { get; set; }

        public IList<SelectListItem> AvailableOrderStatuses { get; set; }

        public IList<SelectListItem> AvailablePaymentStatuses { get; set; }

        public IList<SelectListItem> AvailableCategories { get; set; }

        public IList<SelectListItem> AvailableManufacturers { get; set; }

        public IList<SelectListItem> AvailableCountries { get; set; }

        public IList<SelectListItem> AvailableVendors { get; set; }

        public IList<SelectListItem> AvailableCustomerTypes { get; set; }

        public bool IsLoggedInAsVendor { get; set; }

        #endregion
    }
}