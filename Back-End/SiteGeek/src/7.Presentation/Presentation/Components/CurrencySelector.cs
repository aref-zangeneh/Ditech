using Framework.Components;
using Microsoft.AspNetCore.Mvc;
using Presentation.Factories;

namespace Presentation.Components
{
    public class CurrencySelectorViewComponent : SiteGeekViewComponent
    {
        private readonly ICommonModelFactory _commonModelFactory;

        public CurrencySelectorViewComponent(ICommonModelFactory commonModelFactory)
        {
            _commonModelFactory = commonModelFactory;
        }

        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _commonModelFactory.PrepareCurrencySelectorModelAsync();
            if (model.AvailableCurrencies.Count == 1)
                return Content("");

            return View(model);
        }
    }
}
