using Application.Messages.Interfaces;
using Application.Security;
using Domain;
using Domain.Entities.Customers;
using Domain.Entities.Wallet;
using Domain.Entities.Wallet.Enums;
using Domain.Interfaces.Persistence;
using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;
using Presentation.Areas.Admin.Models.Wallets;

namespace Presentation.Areas.Admin.Controllers
{
    public partial class WalletController : BaseAdminController
    {
        #region Fields
        private readonly IPermissionService _permissionService;
        private readonly IWalletHistoryModelFactory _walletHistoryModelFactory;
        private readonly INotificationService _notificationService;
        private readonly IWorkContext _workContext;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<WalletHistory> _walletHistoryRepository;

        #endregion

        #region Ctor

        public WalletController(IPermissionService permissionService,
            IWalletHistoryModelFactory walletHistoryModelFactory,
            INotificationService notificationService,
            IWorkContext workContext,
            IRepository<Customer> customerRepository,
            IRepository<WalletHistory> walletHistoryRepository)
        {
            _permissionService = permissionService;
            _walletHistoryModelFactory = walletHistoryModelFactory;
            _notificationService = notificationService;
            _workContext = workContext;
            _customerRepository = customerRepository;
            _walletHistoryRepository = walletHistoryRepository;
        }

        #endregion

        #region Methods

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWallet))
                return AccessDeniedView();

            //prepare model
            var model = await _walletHistoryModelFactory.PrepareWalletHistorySearchModelAsync(new WalletHistorySearchModel());

            return View(model);
        }

        [HttpPost, ActionName("WalletList")]
        [IgnoreAntiforgeryToken]
        public virtual async Task<IActionResult> WalletList(WalletHistorySearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWallet))
                return await AccessDeniedDataTablesJson();

            //prepare model
            var model = await _walletHistoryModelFactory.PrepareWalletHistoryListModelAsync(searchModel);

            return Json(model);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AdjustBalance(string customerIdentifier, decimal amount, string mode = "credit", string description = "")
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWallet))
                return AccessDeniedView();

            var ident = (customerIdentifier ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(ident))
            {
                _notificationService.ErrorNotification("لطفاً شماره موبایل، ایمیل یا شناسه مشتری را وارد کنید.");
                return RedirectToAction(nameof(List));
            }

            if (amount <= 0m)
            {
                _notificationService.ErrorNotification("مبلغ باید بیشتر از صفر باشد.");
                return RedirectToAction(nameof(List));
            }

            var customers = (await _customerRepository.GetAllAsync(
                q => q.Where(c => !c.Deleted),
                includeDeleted: false)).ToList();

            Customer? target = null;
            if (int.TryParse(ident, out var cid))
                target = customers.FirstOrDefault(c => c.Id == cid);

            target ??= customers.FirstOrDefault(c =>
                string.Equals(c.Phone?.Trim(), ident, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c.Email?.Trim(), ident, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(c.Username?.Trim(), ident, StringComparison.OrdinalIgnoreCase));

            if (target == null)
            {
                _notificationService.ErrorNotification("مشتری با این مشخصات یافت نشد.");
                return RedirectToAction(nameof(List));
            }

            var latest = (await _walletHistoryRepository.GetAllAsync(
                q => q.Where(w => w.CustomerId == target.Id)))
                .OrderByDescending(w => w.CreatedOnUtc)
                .ThenByDescending(w => w.Id)
                .FirstOrDefault();

            var currentBalance = latest?.Balance ?? 0m;
            var isDebit = string.Equals(mode, "debit", StringComparison.OrdinalIgnoreCase);

            if (isDebit && amount > currentBalance)
            {
                _notificationService.ErrorNotification($"موجودی فعلی مشتری ({currentBalance:N0} تومان) برای کسر این مبلغ کافی نیست.");
                return RedirectToAction(nameof(List));
            }

            var signedAmount = isDebit ? -amount : amount;
            var nextBalance = currentBalance + signedAmount;
            var adminUser = await _workContext.GetCurrentCustomerAsync();
            var adminTag = adminUser?.Username ?? adminUser?.Email ?? "admin";

            await _walletHistoryRepository.InsertAsync(new WalletHistory
            {
                StoreId = 1,
                CustomerId = target.Id,
                TransactionTypeId = isDebit
                    ? (int)WalletTransactionType.OrderPayment
                    : (int)WalletTransactionType.ManualWalletCharge,
                Amount = signedAmount,
                Balance = nextBalance,
                Description = string.IsNullOrWhiteSpace(description)
                    ? (isDebit ? "کسر دستی اعتبار توسط مدیر" : "شارژ دستی کیف پول توسط مدیر")
                    : description.Trim(),
                AdminComment = $"تنظیم دستی توسط مدیر ({adminTag})",
                CreatedOnUtc = DateTime.UtcNow
            }, publishEvent: false);

            _notificationService.SuccessNotification($"کیف پول مشتری با موفقیت به‌روزرسانی شد. موجودی جدید: {nextBalance:N0} تومان");
            return RedirectToAction(nameof(List));
        }

        #endregion
    }
}
