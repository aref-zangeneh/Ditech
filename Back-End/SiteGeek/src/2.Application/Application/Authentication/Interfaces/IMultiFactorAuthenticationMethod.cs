using SharedKernel.Enums;

namespace Application.Authentication.Interfaces;

/// <summary>
/// Represents a multi-factor authentication method (e.g. SMS, App, Email)
/// </summary>
public interface IMultiFactorAuthenticationMethod
{
    /// <summary>
    /// Gets or sets the system name
    /// </summary>
    string SystemName { get; }

    /// <summary>
    /// Gets the MFA method type
    /// </summary>
    MultiFactorAuthenticationType Type { get; }

    /// <summary>
    /// Gets the name of the view component for selecting the method
    /// </summary>
    string GetPublicViewComponentName();

    /// <summary>
    /// Gets the name of the view component for verification step
    /// </summary>
    string GetVerificationViewComponentName();

    /// <summary>
    /// Gets a description of the method shown to the customer
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    Task<string> GetDescriptionAsync();
}