using SharedKernel.Configuration;

namespace Application.Payments
{
    /// <summary>
    /// Represents settings of manual payment plugin
    /// </summary>
    public class ManualPaymentSettings : ISettings
    {
        /// <summary>
        /// Gets or sets payment transaction mode
        /// </summary>
        public TransactMode TransactMode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to "additional fee" is specified as percentage. true - percentage, false - fixed value.
        /// </summary>
        public bool AdditionalFeePercentage { get; set; }

        /// <summary>
        /// Gets or sets an additional fee
        /// </summary>
        public decimal AdditionalFee { get; set; }

        /// <summary>
        /// Gets or sets the minimum total cost for this payment method
        /// </summary>
        public string FromTotalCost { get; set; }

        /// <summary>
        /// Gets or sets the maximum total cost for this payment method
        /// </summary>
        public string ToTotalCost { get; set; }
    }
}