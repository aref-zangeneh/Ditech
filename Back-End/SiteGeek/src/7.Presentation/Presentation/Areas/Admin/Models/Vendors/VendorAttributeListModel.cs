using Framework.Models;

namespace Presentation.Areas.Admin.Models.Vendors
{
    /// <summary>
    /// Represents a vendor attribute list model
    /// </summary>
    public partial record VendorAttributeListModel : BasePagedListModel<VendorAttributeModel>
    {
    }
}