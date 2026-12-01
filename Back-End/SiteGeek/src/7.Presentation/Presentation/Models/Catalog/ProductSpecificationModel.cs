using Framework.Models;

namespace Presentation.Models.Catalog
{
    /// <summary>
    /// Represents a product specification model
    /// </summary>
    public partial record ProductSpecificationModel : BaseSiteGeekModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the grouped specification attribute models
        /// </summary>
        public IList<ProductSpecificationAttributeGroupModel> Groups { get; set; }
        public IList<ProductSpecificationAttributeGroupModel> HighlightGroups { get; set; }

        #endregion

        #region Ctor

        public ProductSpecificationModel()
        {
            Groups = new List<ProductSpecificationAttributeGroupModel>();
            HighlightGroups = new List<ProductSpecificationAttributeGroupModel>();
        }

        #endregion
    }
}