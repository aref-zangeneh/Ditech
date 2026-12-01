namespace Application.Shipping;

/// <summary>
/// Represents a service for managing pickup point providers.
/// </summary>
public interface IPickupPointProviderService
{
    /// <summary>
    /// Load active pickup point providers.
    /// </summary>
    /// <returns>List of active pickup point providers.</returns>
    IEnumerable<IPickupPointProvider> GetActiveProviders();

    /// <summary>
    /// Check whether the passed pickup point provider is active.
    /// </summary>
    bool IsProviderActive(IPickupPointProvider provider);

    /// <summary>
    /// Check whether the pickup point provider with the given system name is active.
    /// </summary>
    bool IsProviderActiveWithSystemName(string systemName);

    /// <summary>
    /// Gets pickup point by system name
    /// </summary>
    /// <returns>Pickup point with the same system name</returns>
    IPickupPointProvider GetBySystemName(string systemName);
}
