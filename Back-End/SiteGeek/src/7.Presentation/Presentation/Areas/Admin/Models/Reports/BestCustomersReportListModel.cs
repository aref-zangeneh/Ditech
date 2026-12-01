using Framework.Models;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a best customers report list model
    /// </summary>
    public partial record BestCustomersReportListModel : BasePagedListModel<BestCustomersReportModel>
    {
    }
}