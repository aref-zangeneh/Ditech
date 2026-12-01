using Framework.Models;

namespace Presentation.Areas.Admin.Models.Templates
{
    /// <summary>
    /// Represents a category template list model
    /// </summary>
    public partial record CategoryTemplateListModel : BasePagedListModel<CategoryTemplateModel>
    {
    }
}