using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents a stateProvince model
    /// </summary>
    public partial record StateProvinceModel : BaseSiteGeekEntityModel, ILocalizedModel<StateProvinceLocalizedModel>, IStoreMappingSupportedModel
    {
        #region Ctor

        public StateProvinceModel()
        {
            Locales = new List<StateProvinceLocalizedModel>();
            SelectedStoreIds = new List<int>();
            AvailableStores = new List<SelectListItem>();
            CitySearchModel = new CitySearchModel();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.Name")]
        public string Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.AllowsBilling")]
        public bool AllowsBilling { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.AllowsShipping")]
        public bool AllowsShipping { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.TwoLetterIsoCode")]
        public string TwoLetterIsoCode { get; set; }

        //[SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.ThreeLetterIsoCode")]
        //public string ThreeLetterIsoCode { get; set; }

        //[SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.NumericIsoCode")]
        //public int NumericIsoCode { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.SubjectToVat")]
        public bool SubjectToVat { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.Published")]
        public bool Published { get; set; }

        public int StateProvinceId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.NumberOfStates")]
        public int NumberOfStates { get; set; }

        public IList<StateProvinceLocalizedModel> Locales { get; set; }

        //store mapping
        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.LimitedToStores")]
        public IList<int> SelectedStoreIds { get; set; }
        public IList<SelectListItem> AvailableStores { get; set; }

        public CitySearchModel CitySearchModel { get; set; }

        #endregion
    }

    public partial record StateProvinceLocalizedModel : ILocalizedLocaleModel
    {
        public int LanguageId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Countries.Fields.Name")]
        public string Name { get; set; }
    }
}