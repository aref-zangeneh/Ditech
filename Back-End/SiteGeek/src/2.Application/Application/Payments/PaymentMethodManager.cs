using Application.Localization.Interfaces;
using Application.Payments.Interfaces;
using SharedKernel.Defaults;
using SharedKernel.Settings.Payment;

namespace Application.Payments
{
    /// <summary>
    /// Payment method manager
    /// </summary>
    public class PaymentMethodManager : IPaymentMethodManager
    {
        #region Fields

        private readonly IServiceProvider _serviceProvider;
        private readonly PaymentSettings _paymentSettings;
        private readonly ILocalizationService _localizationService;

        #endregion

        #region Ctor

        public PaymentMethodManager(IServiceProvider serviceProvider,
            PaymentSettings paymentSettings,
            ILocalizationService localizationService)
        {
            _serviceProvider = serviceProvider;
            _paymentSettings = paymentSettings;
            _localizationService = localizationService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Load all payment methods
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of payment methods
        /// </returns>
        public async Task<IList<IPaymentMethod>> LoadAllPaymentMethodsAsync()
        {
            var paymentMethods = new List<IPaymentMethod>();

            // Add integrated payment methods
            // CheckMoneyOrder
            var checkMoneyOrderProcessor = _serviceProvider.GetService(typeof(CheckMoneyOrderPaymentProcessor)) as CheckMoneyOrderPaymentProcessor;
            if (checkMoneyOrderProcessor != null)
                paymentMethods.Add(checkMoneyOrderProcessor);

            // Manual
            var manualPaymentProcessor = _serviceProvider.GetService(typeof(ManualPaymentProcessor)) as ManualPaymentProcessor;
            if (manualPaymentProcessor != null)
                paymentMethods.Add(manualPaymentProcessor);

            // Add more integrated payment methods here as they are migrated

            return paymentMethods;
        }

        /// <summary>
        /// Load active payment methods
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of active payment methods
        /// </returns>
        public async Task<IList<IPaymentMethod>> LoadActivePaymentMethodsAsync()
        {
            var allPaymentMethods = await LoadAllPaymentMethodsAsync();
            return allPaymentMethods.Where(pm => IsPaymentMethodActive(pm)).ToList();
        }

        /// <summary>
        /// Load payment method by system name
        /// </summary>
        /// <param name="systemName">Payment method system name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the payment method
        /// </returns>
        public async Task<IPaymentMethod> LoadPaymentMethodBySystemNameAsync(string systemName)
        {
            var allPaymentMethods = await LoadAllPaymentMethodsAsync();
            return allPaymentMethods.FirstOrDefault(pm => GetPaymentMethodSystemName(pm) == systemName);
        }

        /// <summary>
        /// Check if payment method is active
        /// </summary>
        /// <param name="paymentMethod">Payment method</param>
        /// <returns>True if payment method is active; otherwise false</returns>
        public bool IsPaymentMethodActive(IPaymentMethod paymentMethod)
        {
            if (paymentMethod == null)
                return false;

            var systemName = GetPaymentMethodSystemName(paymentMethod);
            return _paymentSettings.ActivePaymentMethodSystemNames.Contains(systemName);
        }

        /// <summary>
        /// Get payment method system name
        /// </summary>
        /// <param name="paymentMethod">Payment method</param>
        /// <returns>Payment method system name</returns>
        public string GetPaymentMethodSystemName(IPaymentMethod paymentMethod)
        {
            return paymentMethod switch
            {
                CheckMoneyOrderPaymentProcessor => CheckMoneyOrderDefaults.SystemName,
                ManualPaymentProcessor => ManualPaymentDefaults.SystemName,
                _ => string.Empty
            };
        }

        /// <summary>
        /// Get payment method friendly name
        /// </summary>
        /// <param name="paymentMethod">Payment method</param>
        /// <returns>Payment method friendly name</returns>
        public string GetPaymentMethodFriendlyName(IPaymentMethod paymentMethod)
        {
            return paymentMethod switch
            {
                CheckMoneyOrderPaymentProcessor => "Check / Money Order",
                ManualPaymentProcessor => "Credit Card",
                _ => string.Empty
            };
        }

        #endregion
    }
}