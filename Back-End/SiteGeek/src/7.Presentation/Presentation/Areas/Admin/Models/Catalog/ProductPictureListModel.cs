using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product picture list model
    /// </summary>
    public partial record ProductPictureListModel : BasePagedListModel<ProductPictureModel>
    {
    }
}