using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a related product model
    /// </summary>
    public partial record GiftProductModel : BaseSiteGeekEntityModel
    {
        #region Properties

        public int ProductId2 { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.GiftProducts.Fields.Product")]
        public string Product2Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Products.GiftProducts.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        public string ProductPictureThumb2 { get; set; }

        #endregion
    }
}