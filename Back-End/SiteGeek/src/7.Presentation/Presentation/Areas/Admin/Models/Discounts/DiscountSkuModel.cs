using Framework.Models;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a discount product model
    /// </summary>
    public partial record DiscountSkuModel : BaseSiteGeekEntityModel
    {
        #region Properties

        public int ProductId { get; set; }
        public bool IsProduct { get; set; }
        public string ProductName { get; set; }
        public string Sku { get; set; }
        public string Url { get; set; }

        #endregion
    }
}