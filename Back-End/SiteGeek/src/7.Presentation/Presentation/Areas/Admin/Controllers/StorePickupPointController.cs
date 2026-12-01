using Application.Localization.Interfaces;
using Application.Security;
using Application.StorePickupPoints;
using Application.Stores;
using Domain.Entities.PickupInSStore;
using Framework;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Areas.Admin.Controllers
{
    [Area(AreaNames.ADMIN)]
    public class StorePickupPointController : BaseAdminController
    {
        private readonly IStorePickupPointService _storePickupPointService;
        private readonly ILocalizationService _localizationService;
        private readonly IPermissionService _permissionService;
        private readonly IStoreService _storeService;

        public StorePickupPointController(
            IStorePickupPointService storePickupPointService,
            ILocalizationService localizationService,
            IPermissionService permissionService,
            IStoreService storeService)
        {
            _storePickupPointService = storePickupPointService;
            _localizationService = localizationService;
            _permissionService = permissionService;
            _storeService = storeService;
        }

        public async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync("ManageShippingSettings"))
                return AccessDeniedView();
            var pickupPoints = await _storePickupPointService.GetAllStorePickupPointsAsync();
            return View("~/Areas/Admin/Views/StorePickupPoint/Configure.cshtml", pickupPoints);
        }

        public async Task<IActionResult> Create()
        {
            if (!await _permissionService.AuthorizeAsync("ManageShippingSettings"))
                return AccessDeniedView();
            // TODO: Prepare view model for create
            return View("~/Areas/Admin/Views/StorePickupPoint/Create.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Create(StorePickupPoint model)
        {
            if (!await _permissionService.AuthorizeAsync("ManageShippingSettings"))
                return AccessDeniedView();
            await _storePickupPointService.InsertStorePickupPointAsync(model);
            return RedirectToAction("Configure");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!await _permissionService.AuthorizeAsync("ManageShippingSettings"))
                return AccessDeniedView();
            var pickupPoint = await _storePickupPointService.GetStorePickupPointByIdAsync(id);
            if (pickupPoint == null)
                return RedirectToAction("Configure");
            return View("~/Areas/Admin/Views/StorePickupPoint/Edit.cshtml", pickupPoint);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(StorePickupPoint model)
        {
            if (!await _permissionService.AuthorizeAsync("ManageShippingSettings"))
                return AccessDeniedView();
            await _storePickupPointService.UpdateStorePickupPointAsync(model);
            return RedirectToAction("Configure");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync("ManageShippingSettings"))
                return AccessDeniedView();
            var pickupPoint = await _storePickupPointService.GetStorePickupPointByIdAsync(id);
            if (pickupPoint != null)
                await _storePickupPointService.DeleteStorePickupPointAsync(pickupPoint);
            return RedirectToAction("Configure");
        }
    }
}