using Framework.Models;

namespace Presentation.Areas.Admin.Models.Discounts
{
    /// <summary>
    /// Represents a discount state province model
    /// </summary>
    public partial record DiscountCityModel : BaseSiteGeekEntityModel
    {
        #region Properties

        public int StateProvinceId { get; set; }

        public string StateProvinceName { get; set; }

        public int CityId { get; set; }
        public string CityName { get; set; }

        #endregion
    }
}