using Framework.Models;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents a stateProvince list model
    /// </summary>
    public partial record StateProvinceListModel : BasePagedListModel<StateProvinceModel>
    {
    }
}