using Framework.Models;

namespace Presentation.Areas.Admin.Models.Orders
{
    /// <summary>
    /// Represents a checkout attribute list model
    /// </summary>
    public record CheckoutAttributeListModel : BasePagedListModel<CheckoutAttributeModel>
    {
    }
}