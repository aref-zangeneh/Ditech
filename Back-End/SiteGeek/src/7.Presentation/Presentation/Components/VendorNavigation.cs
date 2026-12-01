using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;
using SharedKernel.Settings.Vendor;

namespace Presentation.Components
{
    public class VendorNavigationViewComponent : SiteGeekViewComponent
    {
        private readonly ICatalogModelFactory _catalogModelFactory;
        private readonly VendorSettings _vendorSettings;

        public VendorNavigationViewComponent(ICatalogModelFactory catalogModelFactory,
            VendorSettings vendorSettings)
        {
            _catalogModelFactory = catalogModelFactory;
            _vendorSettings = vendorSettings;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (_vendorSettings.VendorsBlockItemsToDisplay == 0)
                return Content("");

            var model = await _catalogModelFactory.PrepareVendorNavigationModelAsync();
            if (!model.Vendors.Any())
                return Content("");

            return View(model);
        }
    }
}
