namespace Presentation.Areas.Admin.Models.Discounts
{
    public record HasAllProductsRequirementModel
    {
        public int DiscountId { get; set; }
        public string ProductIds { get; set; }
        public int RequirementId { get; set; }
    }
}