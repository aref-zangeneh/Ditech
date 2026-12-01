using Framework.Models;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a product model to add to the discount
    /// </summary>
    public partial record AddSkuToDiscountModel : BaseSiteGeekModel
    {
        #region Properties

        public int DiscountId { get; set; }

        public string SearchSku { get; set; }

        #endregion
    }
}