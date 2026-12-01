using Framework.Models;

namespace Presentation.Areas.Admin.Models.Reports
{
    /// <summary>
    /// Represents a stateProvince report list model
    /// </summary>
    public partial record StateProvinceReportListModel : BasePagedListModel<StateProvinceReportModel>
    {
    }
}