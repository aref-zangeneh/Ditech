using Framework.Models;

namespace Presentation.Areas.Admin.Models.Home
{
    /// <summary>
    /// Represents a SiteGeek news model
    /// </summary>
    public partial record SiteGeekNewsModel : BaseSiteGeekModel
    {
        #region Ctor

        public SiteGeekNewsModel()
        {
            Items = new List<SiteGeekNewsDetailsModel>();
        }

        #endregion

        #region Properties

        public List<SiteGeekNewsDetailsModel> Items { get; set; }

        public bool HasNewItems { get; set; }

        public bool HideAdvertisements { get; set; }

        #endregion
    }
}