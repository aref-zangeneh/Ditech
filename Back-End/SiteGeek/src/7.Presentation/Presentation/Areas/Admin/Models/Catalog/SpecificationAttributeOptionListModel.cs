using Framework.Models;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a specification attribute option list model
    /// </summary>
    public partial record SpecificationAttributeOptionListModel : BasePagedListModel<SpecificationAttributeOptionModel>
    {
    }
}