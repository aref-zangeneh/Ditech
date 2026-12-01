using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Templates
{
    /// <summary>
    /// Represents a category template model
    /// </summary>
    public partial record CategoryTemplateModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.System.Templates.Category.Name")]
        public string Name { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.Templates.Category.ViewPath")]
        public string ViewPath { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.Templates.Category.DisplayOrder")]
        public int DisplayOrder { get; set; }

        #endregion
    }
}