namespace SharedKernel.Enums;

/// <summary>
/// Represents the type of multi-factor authentication used for user verification
/// </summary>
public enum MultiFactorAuthenticationType
{
    /// <summary>
    /// TOTP (Time-based One-time Password Algorithm) verification using applications like Microsoft Authenticator or Google Authenticator
    /// </summary>
    ApplicationVerification = 0,

    /// <summary>
    /// Verification via SMS (Short Message Service)
    /// </summary>
    SMSVerification = 1,

    /// <summary>
    /// Verification via email
    /// </summary>
    EmailVerification = 2
}