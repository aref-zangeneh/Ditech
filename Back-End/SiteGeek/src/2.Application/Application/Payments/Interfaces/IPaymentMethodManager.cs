namespace Application.Payments.Interfaces
{
    /// <summary>
    /// Payment method manager interface
    /// </summary>
    public interface IPaymentMethodManager
    {
        /// <summary>
        /// Load all payment methods
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of payment methods
        /// </returns>
        Task<IList<IPaymentMethod>> LoadAllPaymentMethodsAsync();

        /// <summary>
        /// Load active payment methods
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of active payment methods
        /// </returns>
        Task<IList<IPaymentMethod>> LoadActivePaymentMethodsAsync();

        /// <summary>
        /// Load payment method by system name
        /// </summary>
        /// <param name="systemName">Payment method system name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the payment method
        /// </returns>
        Task<IPaymentMethod> LoadPaymentMethodBySystemNameAsync(string systemName);

        /// <summary>
        /// Check if payment method is active
        /// </summary>
        /// <param name="paymentMethod">Payment method</param>
        /// <returns>True if payment method is active; otherwise false</returns>
        bool IsPaymentMethodActive(IPaymentMethod paymentMethod);

        /// <summary>
        /// Get payment method system name
        /// </summary>
        /// <param name="paymentMethod">Payment method</param>
        /// <returns>Payment method system name</returns>
        string GetPaymentMethodSystemName(IPaymentMethod paymentMethod);

        /// <summary>
        /// Get payment method friendly name
        /// </summary>
        /// <param name="paymentMethod">Payment method</param>
        /// <returns>Payment method friendly name</returns>
        string GetPaymentMethodFriendlyName(IPaymentMethod paymentMethod);
    }
}