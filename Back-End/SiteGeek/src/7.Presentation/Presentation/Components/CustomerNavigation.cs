using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;

namespace Presentation.Components
{
    public class CustomerNavigationViewComponent : SiteGeekViewComponent
    {
        private readonly ICustomerModelFactory _customerModelFactory;

        public CustomerNavigationViewComponent(ICustomerModelFactory customerModelFactory)
        {
            _customerModelFactory = customerModelFactory;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync(int selectedTabId = 0)
        {
            var model = await _customerModelFactory.PrepareCustomerNavigationModelAsync(selectedTabId);
            return View(model);
        }
    }
}
