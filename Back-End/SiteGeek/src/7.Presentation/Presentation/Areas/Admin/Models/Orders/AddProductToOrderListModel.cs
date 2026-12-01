using Framework.Models;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Models.Orders
{
    /// <summary>
    /// Represents a product list model to add to the order
    /// </summary>
    public partial record AddProductToOrderListModel : BasePagedListModel<ProductModel>
    {
    }
}