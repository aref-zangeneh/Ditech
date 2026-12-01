using Framework.Models;
using Presentation.Areas.Admin.Models.Catalog;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer role product list model
    /// </summary>
    public partial record CustomerRoleProductListModel : BasePagedListModel<ProductModel>
    {
    }
}