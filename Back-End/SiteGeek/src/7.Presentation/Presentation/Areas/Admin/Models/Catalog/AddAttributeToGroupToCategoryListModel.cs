using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product list model to add to the category
    /// </summary>
    public partial record AddAttributeToGroupToCategoryListModel : BasePagedListModel<SpecificationAttributeGroupModel>
    {
    }
}