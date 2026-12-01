using SharedKernel.Settings.Shipping;

namespace Application.Shipping;

/// <summary>
/// Represents a service for managing pickup point providers.
/// </summary>
public class PickupPointProviderService : IPickupPointProviderService
{
    private readonly IEnumerable<IPickupPointProvider> _pickupPointProviders;
    private readonly ShippingSettings _shippingSettings;

    public PickupPointProviderService(IEnumerable<IPickupPointProvider> pickupPointProviders,
        ShippingSettings shippingSettings)
    {
        _pickupPointProviders = pickupPointProviders;
        _shippingSettings = shippingSettings;
    }

    /// <summary>
    /// Load active pickup point providers.
    /// </summary>
    /// <returns>List of active pickup point providers.</returns>
    public IEnumerable<IPickupPointProvider> GetActiveProviders()
    {
        return _pickupPointProviders.Where(p => _shippingSettings.ActivePickupPointProviderSystemNames.Contains(p.SystemName));
    }

    /// <summary>
    /// Gets pickup point by system name
    /// </summary>
    /// <returns>Pickup point with the same system name</returns>
    public IPickupPointProvider GetBySystemName(string systemName)
    {
        return _pickupPointProviders.FirstOrDefault(p => p.SystemName == systemName);
    }

    /// <summary>
    /// Check whether the passed pickup point provider is active.
    /// </summary>
    public bool IsProviderActive(IPickupPointProvider provider)
    {
        if (provider == null)
            return false;

        return _shippingSettings.ActivePickupPointProviderSystemNames.Contains(provider.SystemName);
    }

    /// <summary>
    /// Check whether the pickup point provider with the given system name is active.
    /// </summary>
    public bool IsProviderActiveWithSystemName(string systemName)
    {
        var providers = GetActiveProviders();
        return providers.Any(p => p.SystemName == systemName);
    }
}
