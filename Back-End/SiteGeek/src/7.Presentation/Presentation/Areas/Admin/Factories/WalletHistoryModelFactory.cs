using Application.Catalog.Interfaces;
using Application.Customers.Interfaces;
using Application.Helpers;
using Application.Localization.Interfaces;
using Application.Wallet;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Wallets;
using SharedKernel.Extensions.Data;
using System.Text.RegularExpressions;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the wallet model factory implementation
    /// </summary>
    public partial class WalletHistoryModelFactory : IWalletHistoryModelFactory
    {

        #region fields 
        private readonly IWalletService _walletService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly ICustomerService _customerService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly ILocalizationService _localizationService;
        #endregion

        #region Ctor
        public WalletHistoryModelFactory(IWalletService walletService,
            IPriceFormatter priceFormatter,
            ICustomerService customerService,
            IDateTimeHelper dateTimeHelper,
            ILocalizationService localizationService)
        {
            _walletService = walletService;
            _priceFormatter = priceFormatter;
            _customerService = customerService;
            _dateTimeHelper = dateTimeHelper;
            _localizationService = localizationService;
        }
        #endregion

        public virtual async Task<WalletHistorySearchModel> PrepareWalletHistorySearchModelAsync(WalletHistorySearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));



            //prepare page parameters
            searchModel.SetGridPageSize();

            return searchModel;
        }

        public virtual async Task<WalletHistoryListModel> PrepareWalletHistoryListModelAsync(WalletHistorySearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var wallets = await _walletService.SearchWalletHistoriesAsync(pageIndex: searchModel.Page - 1, pageSize: searchModel.PageSize, customerUsername: searchModel.CustomerUsername, createdFromUtc: searchModel.StartDate, createdToUtc: searchModel.EndDate);

            var model = await new WalletHistoryListModel().PrepareToGridAsync(searchModel, wallets, () =>
            {
                return wallets.SelectAwait(async wallet =>
                {
                    var customer = await _customerService.GetCustomerByIdAsync(wallet.CustomerId);
                    var walletModel = wallet.ToModel<WalletHistoryDetailModel>();

                    walletModel.CustomerFullName = $"{(!string.IsNullOrEmpty(customer?.Firstname) ? customer.Firstname : "")} " +
                              $"{(!string.IsNullOrEmpty(customer?.Lastname) ? customer.Lastname : "")}" +
                              $"{(!string.IsNullOrEmpty(customer?.Firstname) && !string.IsNullOrEmpty(customer?.Lastname) ? " | " : "")}" +
                              $"{customer?.Username}";
                    walletModel.CustomOrderNumber = wallet.OrderId.HasValue ? "FBO-" + wallet.OrderId.ToString() : "بدون سفارش";
                    walletModel.CustomerId = wallet.CustomerId;
                    walletModel.OrderId = wallet.OrderId;
                    walletModel.Amount = await _priceFormatter.FormatPriceAsync(wallet.Amount);
                    walletModel.Balance = await _priceFormatter.FormatPriceAsync(wallet.Balance);
                    walletModel.Description = wallet.Description;
                    walletModel.AdminComment = wallet.AdminComment;
                    walletModel.CreatedOnUtc = await _dateTimeHelper.ConvertToUserTimeAsync(wallet.CreatedOnUtc, DateTimeKind.Utc);
                    walletModel.AdminFullName = walletModel.AdminFullName = await _localizationService.GetResourceAsync("Admin.Customer.Wallet.NotApplicable");
                    walletModel.AdminId = 0;
                    // searching for admin usernames in admin comment - because the administrator username would be attached to the end of admin comment automatically
                    if (!string.IsNullOrEmpty(wallet.AdminComment))
                    {
                        var pattern = @"09\d{9}";
                        var phoneNumberMatch = Regex.Match(wallet.AdminComment, pattern);

                        if (!string.IsNullOrEmpty(phoneNumberMatch.Value))
                        {
                            var adminUserMatch = await _customerService.GetCustomerByUsernameAsync(phoneNumberMatch.Value);

                            walletModel.AdminFullName = adminUserMatch != null
                                ? $"{adminUserMatch.Firstname} {adminUserMatch.Lastname} - [{adminUserMatch.Username}]"
                                : await _localizationService.GetResourceAsync("Admin.Customer.Wallet.NotChargedByAdmin");
                            walletModel.AdminId = adminUserMatch?.Id;
                        }
                        else
                        {
                            walletModel.AdminFullName = await _localizationService.GetResourceAsync("Admin.Customer.Wallet.NotApplicable");
                        }
                    }
                    return walletModel;
                });

            });
            return model;
        }
    }
}