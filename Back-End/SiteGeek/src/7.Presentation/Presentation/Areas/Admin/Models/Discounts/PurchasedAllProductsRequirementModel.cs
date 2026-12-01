namespace Presentation.Areas.Admin.Models.Discounts
{
    public record PurchasedAllProductsRequirementModel
    {
        public int DiscountId { get; set; }
        public int RequirementId { get; set; }
        public string ProductIds { get; set; }
    }
}