using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Discounts
{
    public record HasOneProductRequirementModel
    {
        public int DiscountId { get; set; }
        public int RequirementId { get; set; }
        [SiteGeekResourceDisplayName("Plugins.DiscountRules.HasOneProduct.Fields.Products")]
        public string ProductIds { get; set; }
    }
}