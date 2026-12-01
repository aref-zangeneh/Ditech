using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;

namespace Presentation.Components
{
    public class HeaderTopicLinksViewComponent : SiteGeekViewComponent
    {
        private readonly ICommonModelFactory _commonModelFactory;

        public HeaderTopicLinksViewComponent(ICommonModelFactory commonModelFactory)
        {
            _commonModelFactory = commonModelFactory;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _commonModelFactory.PrepareHeaderLinksModelAsync();
            var links = await _commonModelFactory.PrepareHeaderTopicLinksAsync();
            model.HeaderTopicLinksModels = links;
            return View(model);
        }
    }
}
