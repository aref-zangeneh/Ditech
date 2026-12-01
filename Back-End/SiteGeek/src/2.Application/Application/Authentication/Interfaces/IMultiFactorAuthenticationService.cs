namespace Application.Authentication.Interfaces;

/// <summary>
/// Represents a service for managing multi-factor authentication methods
/// </summary>
public interface IMultiFactorAuthenticationService
{
    /// <summary>
    /// Get all active MFA methods
    /// </summary>
    /// <returns>List of active MFA method instances</returns>
    IEnumerable<IMultiFactorAuthenticationMethod> GetActiveMethods();

    /// <summary>
    /// Get a method by its system name
    /// </summary>
    /// <param name="systemName">System name of the method</param>
    /// <returns>The MFA method instance</returns>
    IMultiFactorAuthenticationMethod GetBySystemName(string systemName);

    /// <summary>
    /// Check whether a given system name corresponds to an active MFA method
    /// </summary>
    /// <param name="systemName">System name to check</param>
    /// <returns>True if active</returns>
    bool IsActive(string systemName);

    /// <summary>
    /// Check if any MFA method is active
    /// </summary>
    /// <returns>True if at least one method is active</returns>
    bool HasAnyActive();
}

