using Framework.Models;

namespace Presentation.Areas.Admin.Models.Festivals
{
    /// <summary>
    /// Represents a related product model to add to the product
    /// </summary>
    public partial record AddFestivalSkuModel : BaseSiteGeekModel
    {

        #region Properties

        public int FestivalId { get; set; }

        public string Sku { get; set; }

        #endregion
    }
}