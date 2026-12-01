using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Catalog
{
    public partial record ProductCustomerRecommendationModel : BaseSiteGeekEntityModel
    {
        [SiteGeekResourceDisplayName("Admin.Catalog.ProductCustomerRecommendation.Fields.ProductId")]
        public string ProductId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.ProductCustomerRecommendation.Fields.CustomerId")]
        public string CustomerId { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.ProductCustomerRecommendation.Fields.ProductName")]
        public string ProductName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.ProductCustomerRecommendation.Fields.CustomerFullName")]
        public string CustomerFullName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.ProductCustomerRecommendation.Fields.Gtin")]
        public string Gtin { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.ProductCustomerRecommendation.Fields.Sku")]
        public string Sku { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.ProductCustomerRecommendation.Fields.Recommend")]
        public bool Recommend { get; set; }

        [SiteGeekResourceDisplayName("Admin.Catalog.ProductCustomerRecommendation.Fields.CreatedOn")]
        public DateTime CreatedOn { get; set; }
    }
}
