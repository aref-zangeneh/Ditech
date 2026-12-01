using Presentation.Areas.Admin.Models.Wallets;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the wallet model factory
    /// </summary>
    public partial interface IWalletHistoryModelFactory
    {
        /// <summary>
        /// Prepare wallet search model
        /// </summary>
        /// <param name="searchModel">Wallet search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet search model
        /// </returns>
        Task<WalletHistorySearchModel> PrepareWalletHistorySearchModelAsync(WalletHistorySearchModel searchModel);

        /// <summary>
        /// Prepare paged wallet list model
        /// </summary>
        /// <param name="searchModel">Wallet search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet list model
        /// </returns>
        Task<WalletHistoryListModel> PrepareWalletHistoryListModelAsync(WalletHistorySearchModel searchModel);

    }
}