using Framework.Models;

namespace Presentation.Areas.Admin.Models.ShoppingCart
{
    /// <summary>
    /// Represents a shopping cart item list model
    /// </summary>
    public partial record ShoppingCartItemListModel : BasePagedListModel<ShoppingCartItemModel>
    {
    }
}