using Framework.Models;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a product list model to add to the discount
    /// </summary>
    public partial record AddProductToDiscountListModel : BasePagedListModel<ProductModel>
    {
    }
}