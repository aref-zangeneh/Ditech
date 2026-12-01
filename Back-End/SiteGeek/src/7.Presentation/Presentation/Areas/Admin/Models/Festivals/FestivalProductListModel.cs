using Framework.Models;

namespace Presentation.Areas.Admin.Models.Festivals
{
    /// <summary>
    /// Represents an email account list model
    /// </summary>
    public partial record FestivalProductListModel : BasePagedListModel<FestivalModel>
    {
    }
}