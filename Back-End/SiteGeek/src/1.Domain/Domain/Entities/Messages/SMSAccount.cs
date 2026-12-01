using Domain.Primitives;

namespace Domain.Entities.Messages;

/// <summary>
/// Represents and sms account
/// </summary>
public class SMSAccount : BaseEntity
{
    /// <summary>
    /// Gets or sets the operator name
    /// </summary>
    public string OperatorName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the sender number
    /// </summary>
    public string SenderNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the token
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the is default
    /// </summary>
    public bool IsDefault { get; set; }
}