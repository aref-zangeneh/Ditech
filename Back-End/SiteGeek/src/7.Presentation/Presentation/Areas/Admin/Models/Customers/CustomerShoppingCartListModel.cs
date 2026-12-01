using Framework.Models;
using Presentation.Areas.Admin.Models.ShoppingCart;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer shopping cart list model
    /// </summary>
    public partial record CustomerShoppingCartListModel : BasePagedListModel<ShoppingCartItemModel>
    {
    }
}