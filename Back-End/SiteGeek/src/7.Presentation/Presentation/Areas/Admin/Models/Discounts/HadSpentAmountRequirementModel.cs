using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Discounts
{
    public record HadSpentAmountRequirementModel
    {
        public int DiscountId { get; set; }
        public int RequirementId { get; set; }
        [SiteGeekResourceDisplayName("Plugins.DiscountRules.HadSpentAmount.Fields.Amount")]
        public decimal SpentAmount { get; set; }
    }
}