using Application.Catalog.Interfaces;
using Application.Customers.Interfaces;
using Application.Security;
using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;

namespace Presentation.Components
{
    public class HomePageManufacturer : SiteGeekViewComponent
    {
        private readonly IPermissionService _permissionService;
        private readonly ICustomerService _customerService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ICatalogModelFactory _catalogModelFactory;
        public HomePageManufacturer(IPermissionService permissionService,
            ICustomerService customerService, IManufacturerService manufacturerService, ICatalogModelFactory catalogModelFactory)
        {
            _permissionService = permissionService;
            _customerService = customerService;
            _manufacturerService = manufacturerService;
            _catalogModelFactory = catalogModelFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? productThumbPictureSize, bool grid = false)
        {
            var manufacturers = await _manufacturerService.GetAllManufacturersAsync(hasPicture: true);
            var model = await _catalogModelFactory.PrepareManufacturertModelAsync(manufacturers, productThumbPictureSize);
            ViewBag.grid = grid;
            return View(model);
        }
    }
}
