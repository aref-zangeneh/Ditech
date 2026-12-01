using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents a state and province model
    /// </summary>
    public partial record CityModel : BaseSiteGeekEntityModel, ILocalizedModel<CityLocalizedModel>
    {
        #region Ctor

        public CityModel()
        {
            Locales = new List<CityLocalizedModel>();
        }

        #endregion

        #region Properties

        public int StateProvinceId { get; set; }

        [SiteGeekResourceDisplayName("admin.configuration.citys.Fields.Name")]
        public string Name { get; set; }

        //[SiteGeekResourceDisplayName("admin.configuration.citys.Fields.Abbreviation")]
        //public string Abbreviation { get; set; }

        [SiteGeekResourceDisplayName("admin.configuration.citys.Fields.Published")]
        public bool Published { get; set; }

        [SiteGeekResourceDisplayName("admin.configuration.citys.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        public IList<CityLocalizedModel> Locales { get; set; }
        public ZoneSearchModel ZoneSearchModel { get; set; }

        public IList<ZoneSearchModel> ZoneListModel { get; set; }

        #endregion
    }

    public partial record CityLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }

        [SiteGeekResourceDisplayName("admin.configuration.citys.Fields.Name")]
        public string Name { get; set; }
    }
}