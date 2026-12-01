using Domain.Entities.Customers;

namespace Application.OneTimePassword.Resultss;

/// <summary>
/// Represents the result of a one-time password authentication attempt.
/// </summary>
public class OneTimePasswordAuthenticationResult
{
    /// <summary>
    /// Gets or sets a value indicating whether the authentication was successful.
    /// </summary>
    public bool Succeeded { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the authenticated customer is new.
    /// </summary>
    public bool IsNewCustomer { get; set; }

    /// <summary>
    /// Gets or sets the main message associated with the authentication result.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the list of error messages encountered during authentication.
    /// </summary>
    public string[] ErrorMessages { get; set; } = [];

    /// <summary>
    /// Gets or sets the URL to redirect the customer after successful authentication.
    /// </summary>
    public string RedirectUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the customer associated with the authentication result.
    /// </summary>
    public Customer Customer { get; set; }

    /// <summary>
    /// Gets or sets the return URL to use after authentication flow completes.
    /// </summary>
    public string ReturnUrl { get; set; } = string.Empty;
}
