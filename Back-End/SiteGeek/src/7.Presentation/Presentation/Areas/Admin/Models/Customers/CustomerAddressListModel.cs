using Framework.Models;
using Presentation.Areas.Admin.Models.Common;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer address list model
    /// </summary>
    public partial record CustomerAddressListModel : BasePagedListModel<AddressModel>
    {
    }
}