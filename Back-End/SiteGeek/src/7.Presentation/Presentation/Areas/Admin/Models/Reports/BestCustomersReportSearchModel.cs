using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using SharedKernel.Enums;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a best customers report search model
    /// </summary>
    public partial record BestCustomersReportSearchModel : BaseSearchModel
    {
        #region Ctor

        public BestCustomersReportSearchModel()
        {
            AvailableOrderStatuses = new List<SelectListItem>();
            AvailablePaymentStatuses = new List<SelectListItem>();
            AvailableShippingStatuses = new List<SelectListItem>();
            AvailableBillingCities = new List<SelectListItem>();
            AvailableBillingProvinces = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        public OrderByEnum OrderBy { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.StartDate")]
        [UIHint("DateNullable")]
        public DateTime? StartDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.EndDate")]
        [UIHint("DateNullable")]
        public DateTime? EndDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.OrderStatus")]
        public int OrderStatusId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.PaymentStatus")]
        public int PaymentStatusId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.ShippingStatus")]
        public int ShippingStatusId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.BillingCityId")]
        public int BillingCityId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.BillingProvinceId")]
        public int BillingProvinceId { get; set; }

        public IList<SelectListItem> AvailableOrderStatuses { get; set; }

        public IList<SelectListItem> AvailablePaymentStatuses { get; set; }

        public IList<SelectListItem> AvailableShippingStatuses { get; set; }

        public IList<SelectListItem> AvailableBillingCities { get; set; }

        public IList<SelectListItem> AvailableBillingProvinces { get; set; }

        #endregion
    }
}