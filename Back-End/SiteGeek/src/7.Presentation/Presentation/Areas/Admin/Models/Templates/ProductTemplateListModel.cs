using Framework.Models;

namespace Presentation.Areas.Admin.Models.Templates
{
    /// <summary>
    /// Represents a product template list model
    /// </summary>
    public partial record ProductTemplateListModel : BasePagedListModel<ProductTemplateModel>
    {
    }
}