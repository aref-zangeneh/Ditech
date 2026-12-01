using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;
using SharedKernel.Settings.Catalog;

namespace Presentation.Components
{
    public class PopularProductTagsViewComponent : SiteGeekViewComponent
    {
        private readonly CatalogSettings _catalogSettings;
        private readonly ICatalogModelFactory _catalogModelFactory;

        public PopularProductTagsViewComponent(CatalogSettings catalogSettings, ICatalogModelFactory catalogModelFactory)
        {
            _catalogSettings = catalogSettings;
            _catalogModelFactory = catalogModelFactory;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _catalogModelFactory.PreparePopularProductTagsModelAsync(_catalogSettings.NumberOfProductTags);

            if (!model.Tags.Any())
                return Content("");

            return View(model);
        }
    }
}
