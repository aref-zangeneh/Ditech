using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a SellingProduct model
    /// </summary>
    public partial record SellingProductModel : BaseSiteGeekModel
    {
        #region Properties

        public int ProductId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.SellingProduct.Fields.Name")]
        public string ProductName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.SellingProduct.Fields.OrderNumber")]
        public string OrderNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.SellingProduct.Fields.TotalAmount")]
        public string Amount { get; set; }

        [SiteGeekResourceDisplayName("Admin.Reports.Sales.SellingProduct.Fields.TotalQuantity")]
        public decimal Quantity { get; set; }

        #endregion
    }
}