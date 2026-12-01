using Application.Discounts.Rules;

namespace Application.Discounts.Interfaces;
public interface IDiscountRequirementRuleFactory
{
    BaseDiscountRequirementRule GetRuleBySystemName(string systemName);
    IEnumerable<BaseDiscountRequirementRule> GetAllRules();
}
