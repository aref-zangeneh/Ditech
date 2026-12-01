using SharedKernel.Configuration;

namespace SharedKernel.Settings.Wallet;

/// <summary>
/// Represents settings of the Wallet payment
/// </summary>
public class WalletPaymentSettings : ISettings
{
    /// <summary>
    /// Gets or sets Merchant Configuration ID
    /// </summary>
    public bool WalletPaymentEnabled { get; set; }
}