using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a category product list model
    /// </summary>
    public partial record AttributeCategoryListModel : BasePagedListModel<AttributeCategoryModel>
    {
    }
}