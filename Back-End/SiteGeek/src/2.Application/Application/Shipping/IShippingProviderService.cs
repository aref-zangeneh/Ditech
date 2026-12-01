namespace Application.Shipping;

/// <summary>
/// Represents the shipping provider service
/// </summary>
public interface IShippingProviderService
{
    /// <summary>
    /// Get all active providers based on config
    /// </summary>
    IEnumerable<IShippingRateComputationMethod> GetActiveMethods();

    /// <summary>
    /// Get provider by system name
    /// </summary>
    IShippingRateComputationMethod GetBySystemName(string systemName);
}
