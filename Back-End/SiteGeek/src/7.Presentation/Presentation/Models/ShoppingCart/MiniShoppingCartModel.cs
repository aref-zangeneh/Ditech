using Framework.Models;
using Presentation.Models.Catalog;
using Presentation.Models.Media;

namespace Presentation.Models.ShoppingCart
{
    public partial record MiniShoppingCartModel : BaseSiteGeekModel
    {
        public MiniShoppingCartModel()
        {
            Items = new List<ShoppingCartItemModel>();
        }

        public IList<ShoppingCartItemModel> Items { get; set; }
        public int TotalProducts { get; set; }
        public string SubTotal { get; set; }
        public bool DisplayShoppingCartButton { get; set; }
        public bool DisplayCheckoutButton { get; set; }
        public bool CurrentCustomerIsGuest { get; set; }
        public bool AnonymousCheckoutAllowed { get; set; }
        public bool ShowProductImages { get; set; }

        #region Nested Classes

        public partial record ShoppingCartItemModel : BaseSiteGeekEntityModel
        {
            public ShoppingCartItemModel()
            {
                Picture = new PictureModel();
            }

            public int ProductId { get; set; }

            public string ProductName { get; set; }

            public string ProductSeName { get; set; }

            public int Quantity { get; set; }

            public string UnitPrice { get; set; }

            public List<ProductAttributeValueModel> AttributeInfo { get; set; }

            public PictureModel Picture { get; set; }
            public string Guaranty { get; set; }
            public ProductDetailsModel.ColorModel Color { get; set; }
        }

        #endregion
    }
}