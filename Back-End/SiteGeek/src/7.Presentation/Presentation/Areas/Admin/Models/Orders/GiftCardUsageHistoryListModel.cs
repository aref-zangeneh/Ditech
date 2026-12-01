using Framework.Models;

namespace Presentation.Areas.Admin.Models.Orders
{
    /// <summary>
    /// Represents a gift card usage history list model
    /// </summary>
    public record GiftCardUsageHistoryListModel : BasePagedListModel<GiftCardUsageHistoryModel>
    {
    }
}