using Application.Customers.Interfaces;
using Application.Localization.Interfaces;
using Application.Logging;
using Application.Wallet.Requests;
using Domain;
using Domain.Defaults;
using Domain.Entities.Wallet;
using Domain.Interfaces.Persistence;
using SharedKernel;
using SharedKernel.Extensions.Data;

namespace Application.Wallet
{
    public class WalletService : IWalletService
    {
        private readonly IRepository<WalletHistory> _walletHistoryRepository;
        private readonly ILogger _logger;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ILocalizationService _localizationService;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;

        public WalletService(
            IRepository<WalletHistory> walletHistoryRepository,
            ILogger logger,
            ICustomerActivityService customerActivityService,
            ILocalizationService localizationService,
            IWorkContext workContext,
            ICustomerService customerService)
        {
            _walletHistoryRepository = walletHistoryRepository;
            _logger = logger;
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
            _workContext = workContext;
            _customerService = customerService;
        }

        /// <summary>
        /// Deletes an wallet history
        /// </summary>
        /// <param name="walletHistory">The wallet history</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task DeleteWalletHistoryAsync(WalletHistory walletHistory)
        {
            await _walletHistoryRepository.DeleteAsync(walletHistory);
        }

        /// <summary>
        /// Inserts an wallet history
        /// </summary>
        /// <param name="walletHistory">Order</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task InsertWalletHistoryAsync(WalletHistory walletHistory)
        {
            await _walletHistoryRepository.InsertAsync(walletHistory);
        }

        /// <summary>
        /// Updates the wallet history
        /// </summary>
        /// <param name="walletHistory">The wallet history</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task UpdateWalletHistoryAsync(WalletHistory walletHistory)
        {
            await _walletHistoryRepository.UpdateAsync(walletHistory);
        }

        /// <summary>
        /// Gets an wallet history
        /// </summary>
        /// <param name="walletHistoryId">The order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet history
        /// </returns>
        public async Task<WalletHistory> GetWalletHistoryByIdAsync(int walletHistoryId)
        {
            return await _walletHistoryRepository.GetByIdAsync(walletHistoryId,
                cache => cache.PrepareKeyForShortTermCache(SiteGeekEntityCacheDefaults<WalletHistory>.ByIdCacheKey, walletHistoryId));
        }

        /// <summary>
        /// Gets an wallet history by payment transactionId identifier
        /// </summary>
        /// <param name="paymentTransactionId">The Payment transactionId identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet history
        /// </returns>
        public async Task<WalletHistory> GetWalletHistoryByPaymentTransactionIdAsync(int paymentTransactionId)
        {
            return await _walletHistoryRepository.Table
                .FirstOrDefaultAsync(c => c.PaymentTransactionId == paymentTransactionId);
        }

        /// <summary>
        /// Search wallet history
        /// </summary>
        /// <param name="storeId">Store identifier; null to load all records</param>
        /// <param name="orderId">Order identifier; null to load all records</param>
        /// <param name="customerId">Customer identifier; null to load all records</param>
        /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
        /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
        /// <param name="transactionTypeIds">Wallet transaction type identifiers; null to load all records</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="getOnlyTotalCount">A value in indicating whether you want to load only total number of records. Set to "true" if you don't want to load data from database</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet Histories
        /// </returns>
        public async Task<IPagedList<WalletHistory>> SearchWalletHistoriesAsync(int orderId = 0, int customerId = 0, DateTime? createdFromUtc = null,
            DateTime? createdToUtc = null, List<int> transactionTypeIds = null, int pageIndex = 0, int pageSize = int.MaxValue,
            bool getOnlyTotalCount = false, string customerUsername = "")
        {
            var query = _walletHistoryRepository.Table;


            if (customerId > 0)
                query = query.Where(o => o.CustomerId == customerId);

            if (orderId > 0)
                query = query.Where(o => o.OrderId == orderId);

            if (createdFromUtc.HasValue)
                query = query.Where(o => createdFromUtc.Value <= o.CreatedOnUtc);

            if (createdToUtc.HasValue)
                query = query.Where(o => createdToUtc.Value >= o.CreatedOnUtc);

            if (!string.IsNullOrEmpty(customerUsername))
            {
                var customer = await _customerService.GetCustomerByUsernameAsync(customerUsername);
                if (customer != null)
                    query = query.Where(q => q.CustomerId == customer.Id);
            }

            query = query.OrderByDescending(o => o.Id);

            //database layer paging
            return await query.ToPagedListAsync(pageIndex, pageSize, getOnlyTotalCount);
        }

        /// <summary>
        /// Gets customer wallet balance
        /// </summary>
        /// <param name="customerId">The customer identifier</param>
        /// <param name="storeId">The store identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet history
        /// </returns>
        public async Task<decimal> GetCustomerWalletBalanceAsync(int customerId)
        {
            var query = _walletHistoryRepository.Table
                .Where(c => c.CustomerId == customerId);

            query = query
                .OrderByDescending(c => c.CreatedOnUtc)
                .ThenByDescending(c => c.Id);

            return (await query.FirstOrDefaultAsync())?.Balance ?? 0;
        }

        /// <summary>
        /// Gets customer wallet history
        /// </summary>
        /// <param name="customerId">The customer identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet history
        /// </returns>
        public async Task<List<WalletHistory>> GetCustomerWalletHistory(int customerId)
        {
            var query = _walletHistoryRepository.Table
                .Where(c => c.CustomerId == customerId);

            return await query.ToListAsync();
        }

        /// <summary>
        /// Charge the wallet
        /// </summary>
        /// <param name="model">The wallet charge model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet balance
        /// </returns>
        public async Task<decimal> ChargeWalletAsync(AddWalletHistoryRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Amount should be positive!", nameof(request.Amount));

            var balance = await GetCustomerWalletBalanceAsync(request.CustomerId);

            balance += request.Amount;

            WalletHistory walletHistory = new WalletHistory()
            {
                Amount = request.Amount,
                Balance = balance,
                CreatedOnUtc = DateTime.UtcNow,
                CustomerId = request.CustomerId,
                PaymentTransactionId = request.TransactionId,
                OrderId = request.OrderId,
                Description = request.Description,
                AdminComment = request.AdminComment
            };
            try
            {
                await InsertWalletHistoryAsync(walletHistory);
                //activity log
                var customer = await _customerService.GetCustomerByIdAsync(request.CustomerId);
                await _customerActivityService.InsertActivityAsync("ChargeWallet",
                    string.Format(await _localizationService.GetResourceAsync("WalletLog.ChargeWallet"), request.Amount), customer);
            }
            catch (Exception ex)
            {
                await _logger.InsertLogAsync(Domain.Entities.Logging.Enums.LogLevel.Information, "insert wallet history", ex.StackTrace);
            }
            return balance;
        }

        /// <summary>
        /// Use wallet credit
        /// </summary>
        /// <param name="model">The wallet charge model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the wallet balance
        /// </returns>
        public async Task<decimal> UseWalletCreditAsync(AddWalletHistoryRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Amount should be positive!", nameof(request.Amount));

            var balance = await GetCustomerWalletBalanceAsync(request.CustomerId);

            if (request.Amount > balance)
                throw new Exception("Wallet balance is not enough!");

            balance -= request.Amount;

            await InsertWalletHistoryAsync(new WalletHistory
            {
                Amount = -request.Amount,
                Balance = balance,
                CreatedOnUtc = DateTime.UtcNow,
                CustomerId = request.CustomerId,
                OrderId = request.OrderId,
                Description = request.Description,
            });

            return balance;
        }
    }
}
