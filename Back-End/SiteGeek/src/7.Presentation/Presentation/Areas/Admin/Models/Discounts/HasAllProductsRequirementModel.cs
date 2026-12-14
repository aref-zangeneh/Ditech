using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Discounts
{
    public record HasAllProductsRequirementModel
    {
        public int DiscountId { get; set; }
        [SiteGeekResourceDisplayName("Plugins.DiscountRules.HasAllProducts.Fields.Products")]
        public string ProductIds { get; set; }
        public int RequirementId { get; set; }
    }
}