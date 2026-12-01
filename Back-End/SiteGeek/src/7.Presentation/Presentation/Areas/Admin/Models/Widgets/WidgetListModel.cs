using Framework.Models;

namespace Presentation.Areas.Admin.Models.Widgets
{
    /// <summary>
    /// Represents a plugin list model
    /// </summary>
    public partial record WidgetListModel : BasePagedListModel<WidgetModel>
    {
    }
}