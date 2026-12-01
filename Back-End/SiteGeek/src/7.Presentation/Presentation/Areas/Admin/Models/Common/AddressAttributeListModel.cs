using Framework.Models;

namespace Presentation.Areas.Admin.Models.Common
{
    /// <summary>
    /// Represents an address attribute list model
    /// </summary>
    public record AddressAttributeListModel : BasePagedListModel<AddressAttributeModel>
    {
    }
}