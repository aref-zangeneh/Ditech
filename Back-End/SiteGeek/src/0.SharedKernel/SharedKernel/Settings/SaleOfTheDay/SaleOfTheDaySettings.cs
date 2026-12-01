using SharedKernel.Configuration;

namespace SharedKernel.Settings.SaleOfTheDay;

/// <summary>
/// Represents configuration settings for the "Sale of the Day" feature,
/// including activation and display options
/// </summary>
public class SaleOfTheDaySettings : ISettings
{
    /// <summary>
    /// Gets or sets a value indicating whether the "Sale of the Day" feature is enabled
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to display a countdown timer for special prices
    /// </summary>
    public bool ShowSpecialPriceCountdownTimer { get; set; }
}