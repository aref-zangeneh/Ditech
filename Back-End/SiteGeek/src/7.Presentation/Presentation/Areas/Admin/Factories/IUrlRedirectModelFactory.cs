using Domain.Entities.Seo;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the urlRedirect model factory
    /// </summary>
    public partial interface IUrlRedirectModelFactory
    {
        /// <summary>
        /// Prepare urlRedirect search model
        /// </summary>
        /// <param name="searchModel">urlRedirect search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the urlRedirect search model
        /// </returns>
        Task<UrlRedirectSearchModel> PrepareUrlRedirectSearchModelAsync(UrlRedirectSearchModel searchModel);

        /// <summary>
        /// Prepare paged urlRedirect list model
        /// </summary>
        /// <param name="searchModel">urlRedirect search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the urlRedirect list model
        /// </returns>
        Task<UrlRedirectListModel> PrepareUrlRedirectListModelAsync(UrlRedirectSearchModel searchModel);

        /// <summary>
        /// Prepare urlRedirect model
        /// </summary>
        /// <param name="model">urlRedirect model</param>
        /// <param name="UrlRedirect">urlRedirect</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the urlRedirect model
        /// </returns>
        Task<UrlRedirectModel> PrepareUrlRedirectModelAsync(UrlRedirectModel model,
            UrlRedirect urlRedirect, bool excludeProperties = false);
    }
}