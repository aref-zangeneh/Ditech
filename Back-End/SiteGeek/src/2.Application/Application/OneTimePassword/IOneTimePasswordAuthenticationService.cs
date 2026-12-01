using Application.OneTimePassword.Resultss;

namespace Application.OneTimePassword;

/// <summary>
/// One-time password authentication service interface
/// </summary>
public partial interface IOneTimePasswordAuthenticationService
{
    /// <summary>
    /// Sends an authentication code to the specified phone number.
    /// </summary>
    /// <param name="phoneNumber">The phone number to which the authentication code should be sent</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task SendAuthenticationCodeAsync(string phoneNumber);

    /// <summary>
    /// Authenticates a user using the provided phone number and verification code.
    /// </summary>
    /// <param name="phoneNumber">The phone number used for authentication</param>
    /// <param name="verificationCode">The verification code provided by the user</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result of the authentication attempt
    /// </returns>
    Task<OneTimePasswordAuthenticationResult> AuthenticateAsync(string phoneNumber, string verificationCode);

    /// <summary>
    /// Get a one time password authentication method instance by its system name.
    /// </summary>
    /// <param name="systemName">The system name of the password authentication method</param>
    /// <returns>
    /// The pasword authentication method instance if found; otherwise, null
    /// </returns>
    IOneTimePasswordAuthenticationMethod GetBySystemName(string systemName);
}
