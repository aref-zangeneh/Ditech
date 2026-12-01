using Application.Wallet.Requests;
using Domain.Entities.Wallet;
using SharedKernel;

namespace Application.Wallet;

public interface IWalletService
{
    /// <summary>
    /// Deletes an wallet history
    /// </summary>
    /// <param name="walletHistory">The wallet history</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task DeleteWalletHistoryAsync(WalletHistory walletHistory);

    /// <summary>
    /// Inserts an wallet history
    /// </summary>
    /// <param name="walletHistory">Order</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task InsertWalletHistoryAsync(WalletHistory walletHistory);

    /// <summary>
    /// Updates the wallet history
    /// </summary>
    /// <param name="walletHistory">The wallet history</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task UpdateWalletHistoryAsync(WalletHistory walletHistory);

    /// <summary>
    /// Gets an wallet history by payment transactionId identifier
    /// </summary>
    /// <param name="paymentTransactionId">The Payment transactionId identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the wallet history
    /// </returns>
    Task<WalletHistory> GetWalletHistoryByPaymentTransactionIdAsync(int paymentTransactionId);

    /// <summary>
    /// Gets an wallet history
    /// </summary>
    /// <param name="walletHistoryId">The order identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the wallet history
    /// </returns>
    Task<WalletHistory> GetWalletHistoryByIdAsync(int walletHistoryId);

    /// <summary>
    /// Search wallet history
    /// </summary>
    /// <param name="storeId">Store identifier; null to load all records</param>
    /// <param name="orderId">Order identifier; null to load all records</param>
    /// <param name="customerId">Customer identifier; null to load all records</param>
    /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
    /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
    /// <param name="transactionTypeIds">Wallet transaction type identifiers; null to load all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <param name="getOnlyTotalCount">A value in indicating whether you want to load only total number of records. Set to "true" if you don't want to load data from database</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the wallet Histories
    /// </returns>
    Task<IPagedList<WalletHistory>> SearchWalletHistoriesAsync(int orderId = 0, int customerId = 0,
        DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
        List<int> transactionTypeIds = null,
        int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false, string customerUsername = "");

    /// <summary>
    /// Gets customer wallet balance
    /// </summary>
    /// <param name="customerId">The customer identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the wallet history
    /// </returns>
    Task<decimal> GetCustomerWalletBalanceAsync(int customerId);

    /// <summary>
    /// Gets customer wallet History
    /// </summary>
    /// <param name="customerId">The customer identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the wallet history
    /// </returns>
    Task<List<WalletHistory>> GetCustomerWalletHistory(int customerId);

    /// <summary>
    /// Charge the wallet
    /// </summary>
    /// <param name="model">The wallet history model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the wallet balance
    /// </returns>
    Task<decimal> ChargeWalletAsync(AddWalletHistoryRequest request);

    /// <summary>
    /// Use wallet credit
    /// </summary>
    /// <param name="model">The wallet charge model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the wallet balance
    /// </returns>
    Task<decimal> UseWalletCreditAsync(AddWalletHistoryRequest request);
}