using Application.Authentication.Interfaces;
using SharedKernel.Settings.Customers;

namespace Application.Authentication.MultiFactor;

/// <summary>
/// Represents a service for managing multi-factor authentication methods
/// </summary>
public class MultiFactorAuthenticationService : IMultiFactorAuthenticationService
{
    #region Fields

    private readonly IEnumerable<IMultiFactorAuthenticationMethod> _methods;
    private readonly MultiFactorAuthenticationSettings _settings;

    #endregion

    #region Ctor
    public MultiFactorAuthenticationService(
    IEnumerable<IMultiFactorAuthenticationMethod> methods,
    MultiFactorAuthenticationSettings settings)
    {
        _methods = methods;
        _settings = settings;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Get all active MFA methods
    /// </summary>
    /// <returns>List of active MFA method instances</returns>
    public IEnumerable<IMultiFactorAuthenticationMethod> GetActiveMethods()
    {
        return _methods.Where(m => _settings.ActiveAuthenticationMethodSystemNames
            .Contains(m.GetType().Name, StringComparer.InvariantCultureIgnoreCase));
    }

    /// <summary>
    /// Get a method by its system name
    /// </summary>
    /// <param name="systemName">System name of the method</param>
    /// <returns>The MFA method instance</returns>
    public IMultiFactorAuthenticationMethod GetBySystemName(string systemName)
    {
        return _methods.FirstOrDefault(m =>
            m.GetType().Name.Equals(systemName, StringComparison.InvariantCultureIgnoreCase));
    }

    /// <summary>
    /// Check whether a given system name corresponds to an active MFA method
    /// </summary>
    /// <param name="systemName">System name to check</param>
    /// <returns>True if active</returns>
    public bool IsActive(string systemName)
    {
        return _settings.ActiveAuthenticationMethodSystemNames
            .Contains(systemName, StringComparer.InvariantCultureIgnoreCase);
    }

    /// <summary>
    /// Check if any MFA method is active
    /// </summary>
    /// <returns>True if at least one method is active</returns>
    public bool HasAnyActive()
    {
        return GetActiveMethods().Any();
    }

    #endregion
}
