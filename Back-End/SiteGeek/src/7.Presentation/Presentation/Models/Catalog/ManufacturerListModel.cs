
using Framework.Models;

namespace Presentation.Models.Catalog
{
    /// <summary>
    /// Represents a manufacturer list model
    /// </summary>
    public partial record ManufacturerListModel : BasePagedListModel<ManufacturerModel>
    {
    }
}