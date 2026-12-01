using Framework.Models;
using Presentation.Areas.Admin.Models.Orders;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product order list model
    /// </summary>
    public partial record ProductOrderListModel : BasePagedListModel<OrderModel>
    {
    }
}