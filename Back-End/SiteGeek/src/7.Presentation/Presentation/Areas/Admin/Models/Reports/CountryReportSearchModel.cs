using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a stateProvince report search model
    /// </summary>
    public partial record StateProvinceReportSearchModel : BaseSearchModel
    {
        #region Ctor

        public StateProvinceReportSearchModel()
        {
            AvailableOrderStatuses = new List<SelectListItem>();
            AvailablePaymentStatuses = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.StateProvince.StartDate")]
        [UIHint("DateNullable")]
        public DateTime? StartDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.StateProvince.EndDate")]
        [UIHint("DateNullable")]
        public DateTime? EndDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.StateProvince.OrderStatus")]
        public int OrderStatusId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.StateProvince.PaymentStatus")]
        public int PaymentStatusId { get; set; }

        public IList<SelectListItem> AvailableOrderStatuses { get; set; }

        public IList<SelectListItem> AvailablePaymentStatuses { get; set; }

        #endregion
    }
}