using Application.Discounts.Requests;
using Application.Discounts.Results;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Application.Discounts.Rules
{
    public abstract class BaseDiscountRequirementRule
    {
        protected readonly IActionContextAccessor _actionContextAccessor;
        protected readonly IUrlHelperFactory _urlHelperFactory;

        protected BaseDiscountRequirementRule(IActionContextAccessor actionContextAccessor, IUrlHelperFactory urlHelperFactory)
        {
            _actionContextAccessor = actionContextAccessor;
            _urlHelperFactory = urlHelperFactory;
        }

        public abstract Task<DiscountRequirementValidationResult> CheckRequirementAsync(DiscountRequirementValidationRequest request);

        public abstract string GetConfigurationUrl(int discountId, int? discountRequirementId);

        public abstract string SystemName { get; }
        public abstract string FriendlyName { get; }

        protected Microsoft.AspNetCore.Mvc.IUrlHelper GetUrlHelper()
        {
            return _urlHelperFactory.GetUrlHelper(_actionContextAccessor.ActionContext);
        }
    }
}