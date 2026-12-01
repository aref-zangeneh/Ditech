using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product model to associate to the product attribute value
    /// </summary>
    public partial record AssociateProductToAttributeValueModel : BaseSiteGeekModel
    {
        #region Properties

        public int AssociatedToProductId { get; set; }

        #endregion
    }
}