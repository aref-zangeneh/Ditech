using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a sales summary model
    /// </summary>
    public partial record SalesSummaryModel : BaseSiteGeekModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Reports.SalesSummary.Fields.Summary")]
        public string Summary { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.SalesSummary.Fields.NumberOfOrders")]
        public int NumberOfOrders { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.SalesSummary.Fields.Profit")]
        public string ProfitStr { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.SalesSummary.Fields.Shipping")]
        public string Shipping { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.SalesSummary.Fields.Tax")]
        public string Tax { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.SalesSummary.Fields.OrderTotal")]
        public string OrderTotal { get; set; }

        #endregion
    }
}
