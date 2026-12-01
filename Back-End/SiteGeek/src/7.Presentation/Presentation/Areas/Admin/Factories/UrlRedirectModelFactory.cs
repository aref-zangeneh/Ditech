using Application.Seo;
using Domain.Entities.Seo;
using Framework.Models.Extensions;
using Presentation.Areas.Admin.Infrastructure.Mapper.Extensions;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the sms account model factory implementation
    /// </summary>
    public partial class UrlRedirectModelFactory : IUrlRedirectModelFactory
    {
        private readonly IUrlRecordService _urlRecordService;

        public UrlRedirectModelFactory(IUrlRecordService urlRecordService)
        {
            _urlRecordService = urlRecordService;
        }

        /// <summary>
        /// Prepare sms account search model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account search model
        /// </returns>
        public virtual Task<UrlRedirectSearchModel> PrepareUrlRedirectSearchModelAsync(UrlRedirectSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //prepare page parameters
            searchModel.SetGridPageSize();

            return Task.FromResult(searchModel);
        }

        /// <summary>
        /// Prepare paged sms account list model
        /// </summary>
        /// <param name="searchModel">SMS account search model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account list model
        /// </returns>
        public virtual async Task<UrlRedirectListModel> PrepareUrlRedirectListModelAsync(UrlRedirectSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            //get sms accounts
            var urlRedirects = (await _urlRecordService.GetAllUrlRedirectsAsync()).ToPagedList(searchModel);

            //prepare grid model
            var model = new UrlRedirectListModel().PrepareToGrid(searchModel, urlRedirects, () =>
            {
                return urlRedirects.Select(urlRedirect =>
                {
                    //fill in model values from the entity
                    var urlRedirectModel = urlRedirect.ToModel<UrlRedirectModel>();
                    //fill in additional values (not existing in the entity)
                    return urlRedirectModel;
                });
            });

            return model;
        }

        /// <summary>
        /// Prepare sms account model
        /// </summary>
        /// <param name="model">SMS account model</param>
        /// <param name="urlRedirect">SMS account</param>
        /// <param name="excludeProperties">Whether to exclude populating of some properties of model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sms account model
        /// </returns>
        public virtual Task<UrlRedirectModel> PrepareUrlRedirectModelAsync(UrlRedirectModel model,
            UrlRedirect urlRedirect, bool excludeProperties = false)
        {
            //fill in model values from the entity
            if (urlRedirect != null)
            {
                model ??= urlRedirect.ToModel<UrlRedirectModel>();
            }

            return Task.FromResult(model);
        }
    }
}
