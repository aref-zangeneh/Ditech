using Application.Seo;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SharedKernel.Settings.Seo;
using System.Net;
using System.Text.RegularExpressions;

namespace Framework.Mvc.Filters
{
    /// <summary>
    /// Represents a filter attribute that checks WWW at the beginning of the URL and properly redirect if necessary
    /// </summary>
    public sealed class RedirectAttribute : TypeFilterAttribute
    {
        #region Ctor

        /// <summary>
        /// Create instance of the filter attribute
        /// </summary>
        public RedirectAttribute() : base(typeof(RedirectFilter))
        {
        }

        #endregion

        #region Nested filter

        /// <summary>
        /// Represents a filter that checks WWW at the beginning of the URL and properly redirect if necessary
        /// </summary>
        private class RedirectFilter : IAsyncAuthorizationFilter
        {
            #region Fields

            private readonly IWebHelper _webHelper;
            private readonly SeoSettings _seoSettings;
            private readonly IUrlRecordService _urlRecordService;

            #endregion

            #region Ctor

            public RedirectFilter(IWebHelper webHelper,
                SeoSettings seoSettings,
                IUrlRecordService urlRecordService)
            {
                _webHelper = webHelper;
                _seoSettings = seoSettings;
                _urlRecordService = urlRecordService;
            }

            #endregion

            #region Utilities

            /// <summary>
            /// Check WWW prefix at the beginning of the URL and properly redirect if necessary
            /// </summary>
            /// <param name="context">Authorization filter context</param>
            /// <param name="withWww">Whether URL must start with WWW</param>
            private void RedirectRequest(AuthorizationFilterContext context, string url)
            {
                url = url.Trim();
                url = Regex.Replace(url, @"\t|\n|\r", "");
                url = WebUtility.UrlDecode(url);
                context.Result = new RedirectResult(url, true);
            }

            /// <summary>
            /// Called early in the filter pipeline to confirm request is authorized
            /// </summary>
            /// <param name="context">Authorization filter context</param>
            /// <returns>A task that represents the asynchronous operation</returns>
            private async Task CheckRedirectRequirementAsync(AuthorizationFilterContext context)
            {
                if (context == null)
                    throw new ArgumentNullException(nameof(context));

                //only in GET requests, otherwise the browser might not propagate the verb and request body correctly.
                if (!context.HttpContext.Request.Method.Equals(WebRequestMethods.Http.Get, StringComparison.InvariantCultureIgnoreCase))
                    return;

                var urls = await _urlRecordService.GetAllUrlRedirectsAsync();
                var currentUrl = WebUtility.UrlDecode(_webHelper.GetThisPageUrl(true));
                var target = urls.Where(c => currentUrl.Contains(WebUtility.UrlDecode(c.OldUrl)));
                if (target.Any())
                {
                    RedirectRequest(context, target.FirstOrDefault().NewUrl);
                }
                else
                {
                    if (!currentUrl.Contains("/admin") && !currentUrl.Contains("/plugins") &&
                        !currentUrl.Contains("/api-frontend") && !currentUrl.Contains("localhost") &&
                        !currentUrl.Contains("/ProductSocials") && !currentUrl.Contains("/emalls") &&
                        !currentUrl.Contains("/scheduletask"))
                    {
                        RedirectRequest(context, currentUrl.Replace("api.faresbazar", "faresbazar"));
                    }
                }

            }

            #endregion

            #region Methods

            /// <summary>
            /// Called early in the filter pipeline to confirm request is authorized
            /// </summary>
            /// <param name="context">Authorization filter context</param>
            /// <returns>A task that represents the asynchronous operation</returns>
            public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
            {
                await CheckRedirectRequirementAsync(context);
            }

            #endregion
        }

        #endregion
    }
}