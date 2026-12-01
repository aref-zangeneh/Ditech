using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Catalog
{
    /// <summary>
    /// Represents a category product model
    /// </summary>
    public partial record AttributeCategoryModel : BaseSiteGeekEntityModel
    {
        #region Properties

        public int CategoryId { get; set; }

        public int SpecificationAttributeGroupId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.SpecificationAttributeGroup.Fields.SpecificationAttributeGroup")]
        public string SpecificationAttributeGroupName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Categories.Fields.CategoryName")]
        public string CategoryName { get; set; }

        #endregion
    }
}