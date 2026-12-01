using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a tier price list model
    /// </summary>
    public partial record TierPriceListModel : BasePagedListModel<TierPriceModel>
    {
    }
}