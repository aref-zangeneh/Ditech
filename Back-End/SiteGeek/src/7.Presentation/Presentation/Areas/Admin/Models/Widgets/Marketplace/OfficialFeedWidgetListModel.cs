using Framework.Models;

namespace Presentation.Areas.Admin.Models.Widgets.Marketplace
{
    /// <summary>
    /// Represents a list model of plugins of the official feed
    /// </summary>
    public partial record OfficialFeedWidgetListModel : BasePagedListModel<OfficialFeedWidgetModel>
    {
    }
}