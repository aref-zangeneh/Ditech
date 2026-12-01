using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product list model to add to the manufacturer
    /// </summary>
    public partial record AddProductToManufacturerListModel : BasePagedListModel<ProductModel>
    {
    }
}