using Framework.Models;

namespace Presentation.Areas.Admin.Models.Orders
{
    /// <summary>
    /// Represents a gift card list model
    /// </summary>
    public record GiftCardListModel : BasePagedListModel<GiftCardModel>
    {
    }
}