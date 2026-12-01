using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a specification attribute list model
    /// </summary>
    public partial record SpecificationAttributeListModel : BasePagedListModel<SpecificationAttributeModel>
    {
    }
}