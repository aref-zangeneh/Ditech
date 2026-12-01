using Framework.Models;

namespace Presentation.Areas.Admin.Models.Cms
{
    /// <summary>
    /// Represents a widget list model
    /// </summary>
    public partial record WidgetListModel : BasePagedListModel<WidgetModel>
    {
    }
}