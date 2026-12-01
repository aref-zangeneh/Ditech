using SharedKernel.Configuration;

namespace SharedKernel.Settings.Payment;

/// <summary>
/// Represents settings for the "Check money order" payment method
/// </summary>
public class CheckMoneyOrderPaymentSettings : ISettings
{
    /// <summary>
    /// Gets or sets a description text for the payment method.
    /// </summary>
    public string DescriptionText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the additional fee is specified as a percentage.
    /// True means percentage; false means a fixed value.
    /// </summary>
    public bool AdditionalFeePercentage { get; set; }

    /// <summary>
    /// Gets or sets the additional fee amount for using this payment method.
    /// </summary>
    public decimal AdditionalFee { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether shippable products are required
    /// in order to display this payment method during checkout.
    /// </summary>
    public bool ShippableProductRequired { get; set; }

    /// <summary>
    /// Gets or sets the minimum total cost required for this payment method to be available.
    /// </summary>
    public string FromTotalCost { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the maximum total cost allowed for this payment method to be available.
    /// </summary>
    public string ToTotalCost { get; set; } = string.Empty;
}
