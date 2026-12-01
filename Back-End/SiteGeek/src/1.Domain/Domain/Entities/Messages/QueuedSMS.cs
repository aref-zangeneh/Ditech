using Domain.Entities.Messages.Enums;
using Domain.Primitives;

namespace Domain.Entities.Messages;

/// <summary>
/// Represents an sms item
/// </summary>
public partial class QueuedSMS : BaseEntity
{
    /// <summary>
    /// Gets or sets the priority
    /// </summary>
    public int PriorityId { get; set; }

    /// <summary>
    /// Gets or sets the From property (sms address)
    /// </summary>
    public string From { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the To property (sms address)
    /// </summary>
    public string To { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the body
    /// </summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the send tries
    /// </summary>
    public int SentTries { get; set; }

    /// <summary>
    /// Gets or sets the sent date and time
    /// </summary>
    public DateTime? SentOnUtc { get; set; }

    /// <summary>
    /// Gets or sets the used sms account identifier
    /// </summary>
    public int SMSAccountId { get; set; }

    /// <summary>
    /// Gets or sets the reference message identifier
    /// </summary>
    public long ReferenceId { get; set; }

    /// <summary>
    /// Gets or sets the status identifier if available
    /// </summary>
    public int? StatusId { get; set; }

    /// <summary>
    /// Gets or sets the priority
    /// </summary>
    public QueuedEmailPriority Priority
    {
        get => (QueuedEmailPriority)PriorityId;
        set => PriorityId = (int)value;
    }
}