using Framework.Models;

namespace Presentation.Areas.Admin.Models.Localization
{
    /// <summary>
    /// Represents a locale resource list model
    /// </summary>
    public record LocaleResourceListModel : BasePagedListModel<LocaleResourceModel>
    {
    }
}