using Domain.Entities.Messages;

namespace Application.Messages.Interfaces;

/// <summary>
/// Represents a service for sending SMS messages.
/// </summary>
public partial interface ISMSSender
{
    /// <summary>
    /// Sends an SMS message.
    /// </summary>
    /// <param name="smsAccount">The SMS account to use for sending the message.</param>
    /// <param name="receptor">The recipient's phone number.</param>
    /// <param name="body">The content of the SMS message.</param>
    /// <param name="queuedSms">The queued SMS record, if applicable (optional).</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the SMS provider's message ID or status code.
    /// </returns>
    Task<int> SendSMSAsync(SMSAccount smsAccount, string receptor, string body, QueuedSMS queuedSms = null);

    /// <summary>
    /// Gets the status of a previously sent SMS message.
    /// </summary>
    /// <param name="queuedSms">The queued SMS record to check the status for.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains the message status code, or null if not available.
    /// </returns>
    Task<int?> GetMessageStatus(QueuedSMS queuedSms);
}