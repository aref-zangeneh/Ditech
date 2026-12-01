using Framework.Models;

namespace Presentation.Areas.Admin.Models.Common
{
    /// <summary>
    /// Represents an address attribute value list model
    /// </summary>
    public record AddressAttributeValueListModel : BasePagedListModel<AddressAttributeValueModel>
    {
    }
}