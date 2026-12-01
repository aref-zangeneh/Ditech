using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a stateProvince report model
    /// </summary>
    public partial record StateProvinceReportModel : BaseSiteGeekModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.StateProvince.Fields.StateProvinceName")]
        public string StateProvinceName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.StateProvince.Fields.TotalOrders")]
        public int TotalOrders { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.StateProvince.Fields.SumOrders")]
        public string SumOrders { get; set; }

        #endregion
    }
}