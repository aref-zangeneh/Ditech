using Domain.Entities.Messages;

namespace Application.Messages.Interfaces;

/// <summary>
/// Represents a service for managing SMS accounts.
/// </summary>
public partial interface ISMSAccountService
{
    /// <summary>
    /// Inserts a new SMS account.
    /// </summary>
    /// <param name="smsAccount">The SMS account to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertSMSAccountAsync(SMSAccount smsAccount);

    /// <summary>
    /// Updates an existing SMS account.
    /// </summary>
    /// <param name="smsAccount">The SMS account to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateSMSAccountAsync(SMSAccount smsAccount);

    /// <summary>
    /// Deletes an SMS account.
    /// </summary>
    /// <param name="smsAccount">The SMS account to delete.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains a tuple indicating success status and a message.
    /// </returns>
    Task<Tuple<bool, string>> DeleteSMSAccountAsync(SMSAccount smsAccount);

    /// <summary>
    /// Gets an SMS account by its identifier.
    /// </summary>
    /// <param name="smsAccountId">The identifier of the SMS account.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the SMS account.
    /// </returns>
    Task<SMSAccount> GetSMSAccountByIdAsync(int smsAccountId);

    /// <summary>
    /// Gets all SMS accounts.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of all SMS accounts.
    /// </returns>
    Task<IList<SMSAccount>> GetAllSMSAccountsAsync();

    /// <summary>
    /// Gets the default SMS account.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the default SMS account.
    /// </returns>
    Task<SMSAccount> GetIsDefaultSMSAccount();

    /// <summary>
    /// Clears any cached data related to SMS accounts.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ClearCacheAsync();
}
