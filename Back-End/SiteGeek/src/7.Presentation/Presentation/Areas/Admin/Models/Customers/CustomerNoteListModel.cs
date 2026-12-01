using Framework.Models;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer note list model
    /// </summary>
    public partial record CustomerNoteListModel : BasePagedListModel<CustomerNoteModel>
    {
    }
}
