using Framework.Models;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents a state and province search model
    /// </summary>
    public partial record CitySearchModel : BaseSearchModel
    {
        #region Properties

        public int StateProvinceId { get; set; }

        #endregion
    }
}