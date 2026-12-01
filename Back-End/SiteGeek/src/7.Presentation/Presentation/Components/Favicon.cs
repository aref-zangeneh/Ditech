using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;

namespace Presentation.Components
{
    public class FaviconViewComponent : SiteGeekViewComponent
    {
        private readonly ICommonModelFactory _commonModelFactory;

        public FaviconViewComponent(ICommonModelFactory commonModelFactory)
        {
            _commonModelFactory = commonModelFactory;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _commonModelFactory.PrepareFaviconAndAppIconsModelAsync();
            if (string.IsNullOrEmpty(model.HeadCode))
                return Content("");
            return View(model);
        }
    }
}
