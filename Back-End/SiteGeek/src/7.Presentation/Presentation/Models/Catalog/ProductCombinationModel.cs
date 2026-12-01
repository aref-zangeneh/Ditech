using Framework.Models;

namespace Presentation.Models.Catalog
{
    /// <summary>
    /// Represents a product combination model
    /// </summary>
    public record ProductCombinationModel : BaseSiteGeekModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the attributes
        /// </summary>
        public IList<ProductAttributeModel> Attributes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to the combination have stock
        /// </summary>
        public bool InStock { get; set; }

        #endregion

        #region Ctor

        public ProductCombinationModel()
        {
            Attributes = new List<ProductAttributeModel>();
        }

        #endregion
    }
}
