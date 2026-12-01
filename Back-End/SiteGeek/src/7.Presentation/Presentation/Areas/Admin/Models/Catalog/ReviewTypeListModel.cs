using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a review type list model
    /// </summary>
    public partial record ReviewTypeListModel : BasePagedListModel<ReviewTypeModel>
    {
    }
}
