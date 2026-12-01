using Framework.Models;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents a state and province list model
    /// </summary>
    public record CityListModel : BasePagedListModel<CityModel>
    {
    }
}