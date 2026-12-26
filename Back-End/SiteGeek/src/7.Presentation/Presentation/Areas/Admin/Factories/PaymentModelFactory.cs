using Application.Directory.Interfaces;
using Application.Localization.Interfaces;
using Application.Payments.Interfaces;
using Domain.Entities.Configuration;
using Domain.Interfaces.Persistence;
using Framework.Models.Extensions;
using Newtonsoft.Json;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Directory;
using Presentation.Areas.Admin.Models.Payments;
using SharedKernel.Extensions.Data;
using SharedKernel.Settings.Payment;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the payment method model factory implementation
    /// </summary>
    public partial class PaymentModelFactory : IPaymentModelFactory
    {
        public const string PaymentRestrictionsSettingKey = "daitech.payment.method.restrictions";

        #region Fields

        private readonly ICityService _stateProvinceService;
        private readonly ILocalizationService _localizationService;
        private readonly IPaymentMethodManager _paymentMethodManager;
        private readonly IPaymentTransactionService _transactionService;
        private readonly ICityService _cityService;
        private readonly IRepository<Setting> _settingRepository;
        private readonly IStateProvinceService _provinceService;

        #endregion

        #region Ctor

        public PaymentModelFactory(ICityService stateProvinceService,
            ILocalizationService localizationService,
            IPaymentMethodManager paymentMethodManager,
            ICityService cityService,
            IPaymentTransactionService transactionService,
            IRepository<Setting> settingRepository,
            IStateProvinceService provinceService)
        {
            _stateProvinceService = stateProvinceService;
            _localizationService = localizationService;
            _paymentMethodManager = paymentMethodManager;
            _cityService = cityService;
            _transactionService = transactionService;
            _settingRepository = settingRepository;
            _provinceService = provinceService;
        }

        #endregion

        #region Methods

        public virtual async Task<PaymentMethodsModel> PreparePaymentMethodsModelAsync(PaymentMethodsModel methodsModel)
        {
            if (methodsModel == null)
                throw new ArgumentNullException(nameof(methodsModel));

            await PreparePaymentMethodSearchModelAsync(methodsModel.PaymentsMethod);
            await PreparePaymentMethodRestrictionModelAsync(methodsModel.StatePrevinceId, methodsModel.PaymentMethodRestriction);

            return methodsModel;
        }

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

        public virtual Task<PaymentMethodSearchModel> PreparePaymentMethodSearchModelAsync(PaymentMethodSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        public virtual async Task<PaymentMethodRestrictionModel> PreparePaymentMethodRestrictionModelAsync(int statePrevinceId, PaymentMethodRestrictionModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            if (statePrevinceId > 0)
            {
                var citys = await _cityService.GetCitysByStateProvinceIdAsync(statePrevinceId);
                model.AvailableCitys = citys.Select(city => city.ToModel<CityModel>()).ToList();
            }
            else
            {
                // Show all Iran provinces when no specific province is selected
                var provinces = await _provinceService.GetAllStateProvinceAsync(showHidden: true);
                model.AvailableCitys = provinces.Select(p => new CityModel
                {
                    Id = p.Id,
                    Name = p.Name
                }).ToList();
            }

            // Load DaiTech dynamic payment gateways from Setting
            var pmSetting = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == PaymentMethodConfig.SettingKey && s.StoreId == 0)))
                .FirstOrDefault();
            var dynamicMethods = PaymentMethodConfig.DeserializeOrDefault(pmSetting?.Value)
                .OrderBy(m => m.DisplayOrder)
                .ToList();

            var seenSystemNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var dm in dynamicMethods)
            {
                if (string.IsNullOrWhiteSpace(dm.SystemName) || !seenSystemNames.Add(dm.SystemName))
                    continue;
                model.AvailablePaymentMethods.Add(new PaymentMethodModel
                {
                    FriendlyName = dm.Title,
                    SystemName = dm.SystemName,
                    DisplayOrder = dm.DisplayOrder,
                    IsActive = dm.IsActive
                });
            }

            foreach (var method in await _paymentMethodManager.LoadActivePaymentMethodsAsync())
            {
                var sysName = _paymentMethodManager.GetPaymentMethodSystemName(method);
                if (string.IsNullOrWhiteSpace(sysName) || !seenSystemNames.Add(sysName))
                    continue;
                model.AvailablePaymentMethods.Add(new PaymentMethodModel
                {
                    FriendlyName = _paymentMethodManager.GetPaymentMethodFriendlyName(method),
                    SystemName = sysName,
                    DisplayOrder = 0,
                    IsActive = _paymentMethodManager.IsPaymentMethodActive(method),
                    SupportCapture = method.SupportCapture,
                    SupportPartiallyRefund = method.SupportPartiallyRefund,
                    SupportRefund = method.SupportRefund,
                    SupportVoid = method.SupportVoid,
                    RecurringPaymentType = method.RecurringPaymentType.ToString()
                });
            }

            // Load persisted restriction matrix
            var restrictionSettingKey = statePrevinceId > 0
                ? $"{PaymentRestrictionsSettingKey}.province.{statePrevinceId}"
                : PaymentRestrictionsSettingKey;
            var restrictionSetting = (await _settingRepository.GetAllAsync(
                q => q.Where(s => s.Name.ToLower() == restrictionSettingKey && s.StoreId == 0)))
                .FirstOrDefault();
            var savedMap = new Dictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(restrictionSetting?.Value))
            {
                try
                {
                    var parsed = JsonConvert.DeserializeObject<Dictionary<string, List<int>>>(restrictionSetting.Value);
                    if (parsed != null)
                    {
                        foreach (var kv in parsed)
                            savedMap[kv.Key] = new HashSet<int>(kv.Value ?? new List<int>());
                    }
                }
                catch { }
            }

            foreach (var pm in model.AvailablePaymentMethods)
            {
                if (!model.Restricted.ContainsKey(pm.SystemName))
                    model.Restricted[pm.SystemName] = new Dictionary<int, bool>();
                savedMap.TryGetValue(pm.SystemName, out var restrictedIds);
                foreach (var loc in model.AvailableCitys)
                {
                    model.Restricted[pm.SystemName][loc.Id] = restrictedIds != null && restrictedIds.Contains(loc.Id);
                }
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