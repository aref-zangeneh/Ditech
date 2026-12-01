using Framework.Models;

namespace Presentation.Areas.Admin.Models.Wallets
{
    /// <summary>
    /// Represents a widget list model
    /// </summary>
    public partial record WalletHistoryListModel : BasePagedListModel<WalletHistoryDetailModel>
    {
    }
}