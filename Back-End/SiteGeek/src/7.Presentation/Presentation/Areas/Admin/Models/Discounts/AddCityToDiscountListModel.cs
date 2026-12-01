using Framework.Models;
using Presentation.Areas.Admin.Models.Directory;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a state province list model to add to the discount
    /// </summary>
    public partial record AddCityToDiscountListModel : BasePagedListModel<CityModel>
    {
    }
}