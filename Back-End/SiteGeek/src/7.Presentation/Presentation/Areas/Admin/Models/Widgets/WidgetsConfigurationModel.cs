using Framework.Models;

namespace Presentation.Areas.Admin.Models.Widgets
{
    /// <summary>
    /// Represents a plugins configuration model
    /// </summary>
    public partial record WidgetsConfigurationModel : BaseSiteGeekModel
    {
        #region Ctor

        public WidgetsConfigurationModel()
        {
            PluginsLocal = new WidgetSearchModel();
        }

        #endregion

        #region Properties

        public WidgetSearchModel PluginsLocal { get; set; }

        #endregion
    }
}
