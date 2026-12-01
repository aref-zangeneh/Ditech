using Framework.Models;

namespace Presentation.Models.Catalog
{
    public partial record CategoryNavigationModel : BaseSiteGeekModel
    {
        public CategoryNavigationModel()
        {
            Categories = new List<CategorySimpleModel>();
        }

        public int CurrentCategoryId { get; set; }
        public List<CategorySimpleModel> Categories { get; set; }

        #region Nested classes

        public record CategoryLineModel : BaseSiteGeekModel
        {
            public int CurrentCategoryId { get; set; }
            public CategorySimpleModel Category { get; set; }
        }

        #endregion
    }
}