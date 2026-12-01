using Framework.Models;

namespace Presentation.Areas.Admin.Models.Widgets.Marketplace
{
    /// <summary>
    /// Represents an official feed plugin model
    /// </summary>
    public partial record OfficialFeedWidgetModel : BaseSiteGeekModel
    {
        #region Properties

        public string Url { get; set; }

        public string Name { get; set; }

        public string CategoryName { get; set; }

        public string SupportedVersions { get; set; }

        public string PictureUrl { get; set; }

        public string Price { get; set; }

        #endregion
    }
}