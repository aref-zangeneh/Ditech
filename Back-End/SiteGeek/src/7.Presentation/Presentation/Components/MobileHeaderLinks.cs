using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;

namespace Presentation.Components
{
    public class MobileHeaderLinksViewComponent : SiteGeekViewComponent
    {
        private readonly ICommonModelFactory _commonModelFactory;

        public MobileHeaderLinksViewComponent(ICommonModelFactory commonModelFactory)
        {
            _commonModelFactory = commonModelFactory;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _commonModelFactory.PrepareHeaderLinksModelAsync();
            return View(model);
        }
    }
}
