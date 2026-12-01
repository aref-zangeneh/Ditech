using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product attribute list model
    /// </summary>
    public partial record ProductAttributeListModel : BasePagedListModel<ProductAttributeModel>
    {
    }
}