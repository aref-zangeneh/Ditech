using Framework.Models;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a discount product search model
    /// </summary>
    public partial record DiscountSkuSearchModel : BaseSearchModel
    {
        #region Properties

        public int DiscountId { get; set; }

        public string Sku { get; set; }

        #endregion
    }
}