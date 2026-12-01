using SharedKernel.Settings.Shipping;

namespace Application.Shipping;

/// <summary>
/// Represents the shipping provider service
/// </summary>
public class ShippingProviderService : IShippingProviderService
{
    private readonly IEnumerable<IShippingRateComputationMethod> _providers;
    private readonly ShippingSettings _shippingSettings;

    public ShippingProviderService(
        IEnumerable<IShippingRateComputationMethod> providers,
        ShippingSettings shippingSettings)
    {
        _providers = providers;
        _shippingSettings = shippingSettings;
    }

    /// <summary>
    /// Get all active providers based on config
    /// </summary>
    public IEnumerable<IShippingRateComputationMethod> GetActiveMethods()
    {
        return _providers.Where(p => _shippingSettings.ActiveShippingRateComputationMethodSystemNames.Contains(p.SystemName));
    }

    /// <summary>
    /// Get provider by system name
    /// </summary>
    public IShippingRateComputationMethod GetBySystemName(string systemName)
    {
        return _providers.FirstOrDefault(p => p.SystemName == systemName);
    }
}
