using Domain.Primitives;

namespace Domain.Entities.Messages;

/// <summary>
/// Represents an sms template
/// </summary>
public class SMSTemplate : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the sms account identifier
    /// </summary>
    public int SMSAccountId { get; set; }

    /// <summary>
    /// Gets or sets the body
    /// </summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the value that indicates whether the template is active 
    /// </summary>
    public bool IsActive { get; set; }
}