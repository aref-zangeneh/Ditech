using Framework.Models;

namespace Presentation.Areas.Admin.Models.Home
{
    /// <summary>
    /// Represents a SiteGeek news details model
    /// </summary>
    public partial record SiteGeekNewsDetailsModel : BaseSiteGeekModel
    {
        #region Properties

        public string Title { get; set; }

        public string Url { get; set; }

        public string Summary { get; set; }

        public DateTimeOffset PublishDate { get; set; }

        #endregion
    }
}