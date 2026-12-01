using Microsoft.AspNetCore.Mvc;
using Presentation.Areas.Admin.Factories;

namespace Presentation.Areas.Admin.Components
{
    /// <summary>
    /// Represents a view component that displays the SiteGeek news
    /// </summary>
    public class SiteGeekNewsViewComponent : ViewComponent
    {
        #region Fields

        private readonly IHomeModelFactory _homeModelFactory;

        #endregion

        #region Ctor

        public SiteGeekNewsViewComponent(IHomeModelFactory homeModelFactory)
        {
            _homeModelFactory = homeModelFactory;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invoke view component
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the view component result
        /// </returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return Content(string.Empty);
            //try
            //{
            //    //prepare model
            //    var model = await _homeModelFactory.PrepareSiteGeekNewsModelAsync();

            //    return View(model);
            //}
            //catch
            //{
            //}
        }

        #endregion
    }
}