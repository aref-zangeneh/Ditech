using Framework.Models;

namespace Presentation.Areas.Admin.Models.Widgets
{
    /// <summary>
    /// Represents a plugin model that is used for admin navigation
    /// </summary>
    public partial record AdminNavigationWidgetModel : BaseSiteGeekModel
    {
        #region Properties

        public string FriendlyName { get; set; }

        public string ConfigurationUrl { get; set; }

        #endregion
    }
}