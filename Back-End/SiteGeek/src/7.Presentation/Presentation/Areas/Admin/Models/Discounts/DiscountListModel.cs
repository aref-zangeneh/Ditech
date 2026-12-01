using Framework.Models;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a discount list model
    /// </summary>
    public partial record DiscountListModel : BasePagedListModel<DiscountModel>
    {
    }
}