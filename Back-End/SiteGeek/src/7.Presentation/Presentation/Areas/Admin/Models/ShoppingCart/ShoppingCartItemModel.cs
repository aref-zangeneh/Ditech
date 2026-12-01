using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.ShoppingCart
{
    /// <summary>
    /// Represents a shopping cart item model
    /// </summary>
    public partial record ShoppingCartItemModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.CurrentCarts.Store")]
        public string Store { get; set; }

        [SiteGeekResourceDisplayName("Admin.CurrentCarts.Product")]
        public int ProductId { get; set; }

        [SiteGeekResourceDisplayName("Admin.CurrentCarts.Product")]
        public string ProductName { get; set; }

        public string AttributeInfo { get; set; }

        [SiteGeekResourceDisplayName("Admin.CurrentCarts.UnitPrice")]
        public string UnitPrice { get; set; }

        [SiteGeekResourceDisplayName("Admin.CurrentCarts.Quantity")]
        public int Quantity { get; set; }

        [SiteGeekResourceDisplayName("Admin.CurrentCarts.Total")]
        public string Total { get; set; }

        [SiteGeekResourceDisplayName("Admin.CurrentCarts.UpdatedOn")]
        public DateTime UpdatedOn { get; set; }

        #endregion
    }
}