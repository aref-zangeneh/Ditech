using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Directory
{
    /// <summary>
    /// Represents an email account search model
    /// </summary>
    public partial record ZoneSearchModel : BaseSearchModel
    {
        [SiteGeekResourceDisplayName("Admin.Catalog.Zone.List.SearchZoneName")]
        public string Name { get; set; }
        public int CityId { get; set; }
    }
}