using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Guaranties
{
    public partial record GuarantyModel : BaseSiteGeekEntityModel
    {
        [SiteGeekResourceDisplayName("Admin.Catalog.Guaranties.Fields.Name")]
        public string Name { get; set; }

        [UIHint("Picture")]
        [SiteGeekResourceDisplayName("Admin.Catalog.Guaranties.Fields.Logo")]
        public int? LogoId { get; set; }
        [SiteGeekResourceDisplayName("Admin.Catalog.Guaranties.Fields.ParentName")]
        public int? ParentId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.Guaranties.Fields.DisplayOrder")]
        public int DisplayOrder { get; set; }


        [SiteGeekResourceDisplayName("Admin.Catalog.Guaranties.Fields.ParentName")]
        public List<SelectListItem> ParentCategories { get; set; }
        public string ParentName { get; set; }
        public string LogoUrl { get; set; }
        public bool IsDeleted { get; set; }
    }
}
