using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a best customers report model
    /// </summary>
    public partial record BestCustomersReportModel : BaseSiteGeekModel
    {
        #region Properties

        public int CustomerId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.Fields.Customer")]
        public string CustomerName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.Fields.OrderTotal")]
        public string OrderTotal { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.Fields.OrderCount")]
        public decimal OrderCount { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.Fields.ProvinceName")]
        public string ProvinceName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Customers.BestBy.Fields.CityName")]
        public string CityName { get; set; }
        #endregion
    }
}