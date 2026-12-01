using Framework.Models;

namespace Presentation.Areas.Admin.Models.Logging
{
    /// <summary>
    /// Represents a log list model
    /// </summary>
    public partial record LogListModel : BasePagedListModel<LogModel>
    {
    }
}