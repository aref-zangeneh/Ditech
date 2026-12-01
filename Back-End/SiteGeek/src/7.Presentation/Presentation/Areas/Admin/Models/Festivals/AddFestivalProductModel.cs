using Framework.Models;

namespace Presentation.Areas.Admin.Models.Festivals
{
    /// <summary>
    /// Represents a related product model to add to the product
    /// </summary>
    public partial record AddFestivalProductModel : BaseSiteGeekModel
    {
        #region Ctor

        public AddFestivalProductModel()
        {
            SelectedProductIds = new List<int>();
        }
        #endregion

        #region Properties

        public int FestivalId { get; set; }

        public IList<int> SelectedProductIds { get; set; }

        public string Sku { get; set; }

        #endregion
    }
}