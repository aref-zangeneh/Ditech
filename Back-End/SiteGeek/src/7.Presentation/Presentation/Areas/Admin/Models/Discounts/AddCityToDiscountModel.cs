using Framework.Models;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a state province model to add to the discount
    /// </summary>
    public partial record AddCityToDiscountModel : BaseSiteGeekModel
    {
        #region Ctor

        public AddCityToDiscountModel()
        {
            SelectedCityIds = new List<int>();
        }
        #endregion

        #region Properties

        public int DiscountId { get; set; }

        public IList<int> SelectedCityIds { get; set; }

        #endregion
    }
}