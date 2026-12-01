using Application.Security;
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

        #endregion

        #region Ctor

        public WalletController(IPermissionService permissionService,
            IWalletHistoryModelFactory walletHistoryModelFactory)
        {
            _permissionService = permissionService;
            _walletHistoryModelFactory = walletHistoryModelFactory;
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


        #endregion
    }
}