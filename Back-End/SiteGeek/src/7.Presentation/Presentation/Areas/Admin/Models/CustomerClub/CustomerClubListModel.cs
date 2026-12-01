using Framework.Models;

namespace Presentation.Areas.Admin.Models.CustomerClub
{
    /// <summary>
    /// Represents a customer list model
    /// </summary>
    public partial record CustomerClubListModel : BasePagedListModel<CustomerClubListItemModel>
    {
    }
}