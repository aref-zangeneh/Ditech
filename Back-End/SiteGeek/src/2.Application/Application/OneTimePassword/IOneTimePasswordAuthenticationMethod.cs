using Application.OneTimePassword.Resultss;

namespace Application.OneTimePassword;

/// <summary>
/// Represents a method for one-time password authentication
/// </summary>
public partial interface IOneTimePasswordAuthenticationMethod
{
    /// <summary>
    /// Gets the name of the view component for displaying the plugin in the public store.
    /// </summary>
    /// <returns>
    /// The name of the view component
    /// </returns>
    string GetPublicViewComponentName();

    /// <summary>
    /// Sends an authentication code to the specified phone number.
    /// </summary>
    /// <param name="phoneNumber">The phone number to which the authentication code should be sent</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// </returns>
    Task SendAuthenticationCodeAsync(string phoneNumber);

    /// <summary>
    /// Authenticates a customer using the provided phone number and verification code.
    /// </summary>
    /// <param name="phoneNumber">The phone number used for authentication</param>
    /// <param name="verificationCode">The verification code provided by the user</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the result of the authentication attempt
    /// </returns>
    Task<OneTimePasswordAuthenticationResult> AuthenticateAsync(string phoneNumber, string verificationCode);
}
