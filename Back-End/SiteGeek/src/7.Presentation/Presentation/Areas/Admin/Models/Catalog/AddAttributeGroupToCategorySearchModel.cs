using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a product search model to add to the category
    /// </summary>
    public partial record AddAttributeGroupToCategorySearchModel : BaseSearchModel
    {
        #region Ctor

        public AddAttributeGroupToCategorySearchModel()
        {

        }

        #endregion

        #region Properties

        [SiteGeekResourceDisplayName("Admin.Catalog.AttributeGroup.List.SearchAttributeGroupName")]
        public string SearchAttributeGroupName { get; set; }

        #endregion
    }
}