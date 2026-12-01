using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Application.Payments.Interfaces;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Directory;
using Presentation.Areas.Admin.Models.Payments;
using SharedKernel.Extensions.Data;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the payment method model factory implementation
    /// </summary>
    public partial class PaymentModelFactory : IPaymentModelFactory
    {
        #region Fields

        private readonly ICityService _stateProvinceService;
        private readonly ILocalizationService _localizationService;
        private readonly IPaymentMethodManager _paymentMethodManager;
        private readonly IPaymentTransactionService _transactionService;
        private readonly ICityService _cityService;

        #endregion

        #region Ctor

        public PaymentModelFactory(ICityService stateProvinceService,
            ILocalizationService localizationService,
            IPaymentMethodManager paymentMethodManager,
            ICityService cityService, IPaymentTransactionService transactionService)
        {
            _stateProvinceService = stateProvinceService;
            _localizationService = localizationService;
            _paymentMethodManager = paymentMethodManager;
            _cityService = cityService;
            _transactionService = transactionService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare payment methods model
        /// </summary>
        /// <param name="methodsModel">Payment methods model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the payment methods model
        /// </returns>
        public virtual async Task<PaymentMethodsModel> PreparePaymentMethodsModelAsync(PaymentMethodsModel methodsModel)
        {
            if (methodsModel == null)
                throw new ArgumentNullException(nameof(methodsModel));

            //prepare nested search models
            await PreparePaymentMethodSearchModelAsync(methodsModel.PaymentsMethod);
            await PreparePaymentMethodRestrictionModelAsync(methodsModel.StatePrevinceId, methodsModel.PaymentMethodRestriction);

            return methodsModel;
        }

        /// <summary>
        /// Prepare paged payment method list model
        /// </summary>
        /// <param name="searchModel">Payment method search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the payment method list model
        /// </returns>
        public virtual async Task<PaymentMethodListModel> PreparePaymentMethodListModelAsync(PaymentMethodSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var paymentMethods = (await _paymentMethodManager.LoadAllPaymentMethodsAsync()).ToList().ToPagedList(searchModel);

            var model = await new PaymentMethodListModel().PrepareToGridAsync(searchModel, paymentMethods, () =>
            {
                return paymentMethods.SelectAwait(async method =>
                {
                    var paymentMethodModel = new PaymentMethodModel
                    {
                        FriendlyName = _paymentMethodManager.GetPaymentMethodFriendlyName(method),
                        SystemName = _paymentMethodManager.GetPaymentMethodSystemName(method),
                        DisplayOrder = 0,
                        IsActive = _paymentMethodManager.IsPaymentMethodActive(method),
                        ConfigurationUrl = null,
                        LogoUrl = null,
                        SupportCapture = method.SupportCapture,
                        SupportPartiallyRefund = method.SupportPartiallyRefund,
                        SupportRefund = method.SupportRefund,
                        SupportVoid = method.SupportVoid,
                        RecurringPaymentType = method.RecurringPaymentType.ToString()
                    };

                    return paymentMethodModel;
                });
            });

            return model;
        }


        /// <summary>
        /// Prepare payment method search model
        /// </summary>
        /// <param name="searchModel">Payment method search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the payment method search model
        /// </returns>
        public virtual Task<PaymentMethodSearchModel> PreparePaymentMethodSearchModelAsync(PaymentMethodSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare payment method restriction model
        /// </summary>
        /// <param name="model">Payment method restriction model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the payment method restriction model
        /// </returns>
        public virtual async Task<PaymentMethodRestrictionModel> PreparePaymentMethodRestrictionModelAsync(int statePrevinceId, PaymentMethodRestrictionModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var citys = await _cityService.GetCitysByStateProvinceIdAsync(statePrevinceId);
            model.AvailableCitys = await citys.SelectAwait(async city =>
            {
                var cityModel = city.ToModel<CityModel>();
                //stateProvinceModel.NumberOfStates = (await _cityService.GetCitysByStateProvinceIdAsync(stateProvince.Id))?.Count ?? 0;

                return cityModel;
            }).ToListAsync();

            foreach (var method in await _paymentMethodManager.LoadActivePaymentMethodsAsync())
            {

                var paymentMethodModel = new PaymentMethodModel
                {
                    FriendlyName = _paymentMethodManager.GetPaymentMethodFriendlyName(method),
                    SystemName = _paymentMethodManager.GetPaymentMethodSystemName(method),
                    DisplayOrder = 0,
                    IsActive = _paymentMethodManager.IsPaymentMethodActive(method),
                    ConfigurationUrl = null,
                    LogoUrl = null,
                    SupportCapture = method.SupportCapture,
                    SupportPartiallyRefund = method.SupportPartiallyRefund,
                    SupportRefund = method.SupportRefund,
                    SupportVoid = method.SupportVoid,
                    RecurringPaymentType = method.RecurringPaymentType.ToString()
                };
            }

            return model;
        }

        public virtual async Task<PaymentTransactionListModel> PaymentTransactionListModelAsync(PaymentTransactionSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get guaranty
            var transactions = (await _transactionService.GetTransactionByOrderIdAsync
                (orderId: searchModel.OrderId)).ToPagedList(searchModel);

            //prepare grid model
            var model = await new PaymentTransactionListModel().PrepareToGridAsync(searchModel, transactions, () =>
            {
                return transactions.SelectAwait(async transaction =>
                {
                    //fill in model values from the entity
                    var transactionModel = transaction.ToModel<PaymentTransactionModel>();
                    transactionModel.PaymentGateway = await _localizationService.GetResourceAsync(transactionModel.PaymentGateway);
                    return transactionModel;
                }).OrderByDescending(x => x.Id);
            });

            return model;
        }

        #endregion
    }
}