using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Discounts
{
    public record PurchasedAllProductsRequirementModel
    {
        public int DiscountId { get; set; }
        public int RequirementId { get; set; }
        [SiteGeekResourceDisplayName("Plugins.DiscountRules.PurchasedAllProducts.Fields.Products")]
        public string ProductIds { get; set; }
    }
}