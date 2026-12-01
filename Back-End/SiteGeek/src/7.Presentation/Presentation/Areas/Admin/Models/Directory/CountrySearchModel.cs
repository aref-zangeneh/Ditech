using Framework.Models;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents a stateProvince search model
    /// </summary>
    public partial record StateProvinceSearchModel : BaseSearchModel
    {
        public int StateProvinceId { get; set; }
    }
}