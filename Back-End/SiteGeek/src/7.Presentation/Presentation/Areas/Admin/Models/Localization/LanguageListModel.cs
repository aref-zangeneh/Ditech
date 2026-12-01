using Framework.Models;

namespace Presentation.Areas.Admin.Models.Localization
{
    /// <summary>
    /// Represents a language list model
    /// </summary>
    public partial record LanguageListModel : BasePagedListModel<LanguageModel>
    {
    }
}