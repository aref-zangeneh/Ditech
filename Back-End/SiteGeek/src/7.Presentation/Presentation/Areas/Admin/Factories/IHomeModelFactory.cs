using Framework.Models.DataTables;
using Presentation.Areas.Admin.Models.Home;

namespace Presentation.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the home models factory
    /// </summary>
    public partial interface IHomeModelFactory
    {
        /// <summary>
        /// Prepare dashboard model
        /// </summary>
        /// <param name="model">Dashboard model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the dashboard model
        /// </returns>
        Task<DashboardModel> PrepareDashboardModelAsync(DashboardModel model);
        /// <summary>
        /// Prepare popular search term report model
        /// </summary>
        /// <param name="model">DataTables model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the dashboard model
        /// </returns>
        Task<DataTablesModel> PreparePopularSearchTermReportModelAsync(DataTablesModel model);

        /// <summary>
        /// Prepare bestsellers brief by amount report model
        /// </summary>
        /// <param name="model">DataTables model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the dashboard model
        /// </returns>
        Task<DataTablesModel> PrepareBestsellersBriefReportByAmountModelAsync(DataTablesModel model);

        /// <summary>
        /// Prepare bestsellers brief by quantity report model
        /// </summary>
        /// <param name="model">DataTables model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the dashboard model
        /// </returns>
        Task<DataTablesModel> PrepareBestsellersBriefReportByQuantityModelAsync(DataTablesModel model);

        /// <summary>
        /// Prepare latest orders model
        /// </summary>
        /// <param name="model">DataTables model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the dashboard model
        /// </returns>
        Task<DataTablesModel> PrepareLatestOrdersModelAsync(DataTablesModel model);

        /// <summary>
        /// Prepare sitegeek news model
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the sitegeek news model
        /// </returns>
        Task<SiteGeekNewsModel> PrepareSiteGeekNewsModelAsync();

        /// <summary>
        /// Prepare incomplete orders report model
        /// </summary>
        /// <param name="model">DataTables model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the dashboard model
        /// </returns>
        Task<DataTablesModel> PrepareOrderIncompleteModelAsync(DataTablesModel model);

        /// <summary>
        /// Prepare order average report model
        /// </summary>
        /// <param name="model">DataTables model</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the dashboard model
        /// </returns>
        Task<DataTablesModel> PrepareOrderAverageModelAsync(DataTablesModel model);
    }
}