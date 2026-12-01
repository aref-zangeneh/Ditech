using Framework.Models;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents a currency list model
    /// </summary>
    public partial record CurrencyListModel : BasePagedListModel<CurrencyModel>
    {
    }
}