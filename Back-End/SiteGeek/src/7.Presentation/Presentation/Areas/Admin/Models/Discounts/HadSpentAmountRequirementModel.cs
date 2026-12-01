namespace Presentation.Areas.Admin.Models.Discounts
{
    public record HadSpentAmountRequirementModel
    {
        public int DiscountId { get; set; }
        public int RequirementId { get; set; }
        public decimal SpentAmount { get; set; }
    }
}