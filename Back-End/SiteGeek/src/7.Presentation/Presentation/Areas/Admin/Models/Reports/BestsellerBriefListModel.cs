using Framework.Models;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a bestseller brief list model
    /// </summary>
    public record BestsellerBriefListModel : BasePagedListModel<BestsellerModel>
    {
    }
}