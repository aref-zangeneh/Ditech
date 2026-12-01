using Framework.Models;

namespace Presentation.Areas.Admin.Models.Festivals
{
    /// <summary>
    /// Represents a discount product model
    /// </summary>
    public partial record FestivalSkuModel : BaseSiteGeekEntityModel
    {
        #region Properties

        public int ProductId { get; set; }
        public bool IsProduct { get; set; }
        public string ProductName { get; set; }
        public string Sku { get; set; }
        public string Gtin { get; set; }
        public string Url { get; set; }
        public decimal Price { get; set; }

        #endregion
    }
}