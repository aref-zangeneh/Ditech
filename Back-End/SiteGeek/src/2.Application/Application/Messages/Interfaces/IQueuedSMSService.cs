using Domain.Entities.Messages;
using SharedKernel;

namespace Application.Messages.Interfaces;

/// <summary>
/// Represents a service for managing queued SMS messages.
/// </summary>
public partial interface IQueuedSMSService
{
    /// <summary>
    /// Inserts a queued SMS message.
    /// </summary>
    /// <param name="queuedSMS">The queued SMS message to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertQueuedSMSAsync(QueuedSMS queuedSMS);

    /// <summary>
    /// Inserts a list of queued SMS messages.
    /// </summary>
    /// <param name="queuedSMSs">The list of queued SMS messages to insert.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task InsertQueuedSMSAsync(IList<QueuedSMS> queuedSMSs);

    /// <summary>
    /// Updates a queued SMS message.
    /// </summary>
    /// <param name="queuedSMS">The queued SMS message to update.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateQueuedSMSAsync(QueuedSMS queuedSMS);

    /// <summary>
    /// Deletes a queued SMS message.
    /// </summary>
    /// <param name="queuedSMS">The queued SMS message to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteQueuedSMSAsync(QueuedSMS queuedSMS);

    /// <summary>
    /// Deletes a list of queued SMS messages.
    /// </summary>
    /// <param name="queuedSMSs">The list of queued SMS messages to delete.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteQueuedSMSsAsync(IList<QueuedSMS> queuedSMSs);

    /// <summary>
    /// Gets a queued SMS message by its identifier.
    /// </summary>
    /// <param name="queuedSMSId">The identifier of the queued SMS message.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the queued SMS message.
    /// </returns>
    Task<QueuedSMS> GetQueuedSMSByIdAsync(int queuedSMSId);

    /// <summary>
    /// Gets queued SMS messages by their identifiers.
    /// </summary>
    /// <param name="queuedSMSIds">The identifiers of the queued SMS messages.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the list of queued SMS messages.
    /// </returns>
    Task<IList<QueuedSMS>> GetQueuedSMSsByIdsAsync(int[] queuedSMSIds);

    /// <summary>
    /// Searches queued SMS messages with optional filters.
    /// </summary>
    /// <param name="fromSMS">Sender phone number filter.</param>
    /// <param name="toSMS">Recipient phone number filter.</param>
    /// <param name="createdFromUtc">Filter by created date from (UTC); null to ignore.</param>
    /// <param name="createdToUtc">Filter by created date to (UTC); null to ignore.</param>
    /// <param name="fromUser">Filter by sender user (name or identifier).</param>
    /// <param name="pageIndex">Page index for pagination.</param>
    /// <param name="pageSize">Page size for pagination.</param>
    /// <param name="forMarketing">Whether to include only marketing SMS messages.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains a paged list of queued SMS messages.
    /// </returns>
    Task<IPagedList<QueuedSMS>> SearchSMSsAsync(
        string fromSMS,
        string toSMS,
        DateTime? createdFromUtc,
        DateTime? createdToUtc,
        string fromUser,
        int pageIndex = 0,
        int pageSize = int.MaxValue,
        bool forMarketing = false);

    /// <summary>
    /// Deletes SMS messages that have already been sent within the specified date range.
    /// </summary>
    /// <param name="createdFromUtc">Filter by created date from (UTC); null to ignore.</param>
    /// <param name="createdToUtc">Filter by created date to (UTC); null to ignore.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the number of deleted SMS messages.
    /// </returns>
    Task<int> DeleteAlreadySentSMSsAsync(DateTime? createdFromUtc, DateTime? createdToUtc);

    /// <summary>
    /// Deletes all queued SMS messages.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteAllSMSsAsync();
}
