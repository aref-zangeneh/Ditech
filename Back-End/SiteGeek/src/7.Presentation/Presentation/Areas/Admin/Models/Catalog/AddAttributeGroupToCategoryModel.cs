using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product model to add to the category
    /// </summary>
    public partial record AddAttributeGroupToCategoryModel : BaseSiteGeekModel
    {
        #region Ctor

        public AddAttributeGroupToCategoryModel()
        {
            SelectedAttributeCategoryIds = new List<int>();
        }
        #endregion

        #region Properties

        public int CategoryId { get; set; }

        public IList<int> SelectedAttributeCategoryIds { get; set; }

        #endregion
    }
}