using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents a state and province model
    /// </summary>
    public partial record ZoneModel : BaseSiteGeekEntityModel, ILocalizedModel<ZoneLocalizedModel>
    {
        #region Ctor

        public ZoneModel()
        {
            Locales = new List<ZoneLocalizedModel>();
        }

        #endregion

        #region Properties

        public int CityId { get; set; }

        [SiteGeekResourceDisplayName("admin.configuration.zones.Fields.Name")]
        public string Name { get; set; }

        public ZoneSearchModel ZoneSearchModel { get; set; }

        public IList<ZoneLocalizedModel> Locales { get; set; }

        #endregion
    }

    public partial record ZoneLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }

        [SiteGeekResourceDisplayName("admin.configuration.zones.Fields.Name")]
        public string Name { get; set; }
    }
}