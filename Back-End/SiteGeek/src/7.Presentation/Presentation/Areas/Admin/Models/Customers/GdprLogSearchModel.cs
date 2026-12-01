using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a GDPR log search model
    /// </summary>
    public partial record GdprLogSearchModel : BaseSearchModel
    {
        #region Ctor

        public GdprLogSearchModel()
        {
            AvailableRequestTypes = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Customers.GdprLog.List.SearchEmail")]
        public string SearchEmail { get; set; }

        [SiteGeekResourceDisplayName("Admin.Customers.GdprLog.List.SearchRequestType")]
        public int SearchRequestTypeId { get; set; }

        public IList<SelectListItem> AvailableRequestTypes { get; set; }

        #endregion
    }
}