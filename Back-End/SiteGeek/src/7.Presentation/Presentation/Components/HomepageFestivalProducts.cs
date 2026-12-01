using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;

namespace Presentation.Components
{
    public class HomepageFestivalProductsViewComponent : SiteGeekViewComponent
    {
        private readonly ICatalogModelFactory _catalogModelFactory;
        public HomepageFestivalProductsViewComponent(ICatalogModelFactory catalogModelFactory)
        {
            _catalogModelFactory = catalogModelFactory;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _catalogModelFactory.PrepareProductFestivalModelAsync();
            if (!model.Any())
                return Content("");

            return View(model);
        }
    }
}
