using Domain.Primitives;

namespace Domain.Entities.OneTimePassword;

/// <summary>
/// Represents a one-time password (OTP) code used for customer authentication
/// </summary>
public partial class OtpCode : BaseEntity
{
    /// <summary>
    /// Gets or sets the verification code sent to the customer.
    /// </summary>
    public string VerificationCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the phone number associated with the OTP.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the identifier of the associated customer; null if not yet linked.
    /// </summary>
    public int? CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the timeout duration (in seconds) for the verification code.
    /// </summary>
    public int Timeout { get; set; }
}
