using Application.Discounts.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Defaults;

namespace Application.Discounts.Rules
{
    public class DiscountRequirementRuleFactory : IDiscountRequirementRuleFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Dictionary<string, Type> _ruleTypes = new()
        {
            { DiscountRulePurchasedAllProductsRequirementDefaults.SYSTEM_NAME, typeof(PurchasedAllProductsDiscountRequirementRule) },
            { DiscountRuleHasOneProductRequirementDefaults.SYSTEM_NAME, typeof(HasOneProductDiscountRequirementRule) },
            { DiscountRuleHasAllProductsRequirementDefaults.SYSTEM_NAME, typeof(HasAllProductsDiscountRequirementRule) },
            { DiscountRuleHadSpentAmountRequirementDefaults.SystemName, typeof(HadSpentAmountDiscountRequirementRule) }
        };

        public DiscountRequirementRuleFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public BaseDiscountRequirementRule GetRuleBySystemName(string systemName)
        {
            if (_ruleTypes.TryGetValue(systemName, out var type))
                return (BaseDiscountRequirementRule)_serviceProvider.GetRequiredService(type);
            return null;
        }

        public IEnumerable<BaseDiscountRequirementRule> GetAllRules()
        {
            foreach (var type in _ruleTypes.Values)
                yield return (BaseDiscountRequirementRule)_serviceProvider.GetRequiredService(type);
        }
    }
}