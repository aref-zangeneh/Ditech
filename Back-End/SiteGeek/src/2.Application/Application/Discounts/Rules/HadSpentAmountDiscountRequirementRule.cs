using Application.Configuration;
using Application.Customers.Interfaces;
using Application.Discounts.Interfaces;
using Application.Discounts.Requests;
using Application.Discounts.Results;
using Application.Localization.Interfaces;
using Application.Orders.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using SharedKernel.Defaults;

namespace Application.Discounts.Rules
{
    /// <summary>
    /// Had spent amount discount requirement rule
    /// </summary>
    public class HadSpentAmountDiscountRequirementRule : BaseDiscountRequirementRule
    {
        private readonly ICustomerService _customerService;
        private readonly IDiscountService _discountService;
        private readonly ILocalizationService _localizationService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ISettingService _settingService;

        public HadSpentAmountDiscountRequirementRule(
            IActionContextAccessor actionContextAccessor,
            ICustomerService customerService,
            IDiscountService discountService,
            ILocalizationService localizationService,
            IShoppingCartService shoppingCartService,
            ISettingService settingService,
            IUrlHelperFactory urlHelperFactory)
            : base(actionContextAccessor, urlHelperFactory)
        {
            _customerService = customerService;
            _discountService = discountService;
            _localizationService = localizationService;
            _shoppingCartService = shoppingCartService;
            _settingService = settingService;
        }

        /// <summary>
        /// Check discount requirement
        /// </summary>
        public override async Task<DiscountRequirementValidationResult> CheckRequirementAsync(DiscountRequirementValidationRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var result = new DiscountRequirementValidationResult();

            var spentAmountRequirement = await _settingService.GetSettingByKeyAsync<decimal>($"DiscountRequirement.HadSpentAmount-{request.DiscountRequirementId}");
            var discountRequirement = await _discountService.GetDiscountRequirementByIdAsync(request.DiscountRequirementId);
            var allDiscountRequirements = await _discountService.GetAllDiscountRequirementsAsync(discountRequirement.DiscountId);
            var hasOneProduct = allDiscountRequirements.Where(c => c.DiscountRequirementRuleSystemName == "DiscountRequirement.HasOneProduct");
            var restrictedProductIds = string.Empty;
            var restrictedProducts = new List<string>();
            if (hasOneProduct.Any())
            {
                restrictedProductIds = await _settingService.GetSettingByKeyAsync<string>($"DiscountRequirement.RestrictedProductIds-{hasOneProduct.FirstOrDefault().Id}");
                if (restrictedProductIds != null)
                    restrictedProducts = restrictedProductIds.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            }
            if (spentAmountRequirement == decimal.Zero)
            {
                result.IsValid = true;
                return result;
            }

            if (request.Customer == null)
                return result;

            var shoppingCart = await _shoppingCartService.GetShoppingCartAsync(request.Customer, Domain.Entities.Orders.Enums.ShoppingCartType.ShoppingCart);
            var spentAmount = 0m;
            foreach (var item in shoppingCart)
            {
                var subTotal = await _shoppingCartService.GetSubTotalAsync(item, false);
                if (restrictedProducts.Any())
                {
                    if (restrictedProducts.Contains(item.ProductId.ToString()))
                    {
                        spentAmount += subTotal.subTotal;
                    }
                }
                else
                {
                    spentAmount += subTotal.subTotal;
                }
            }
            if (spentAmount > spentAmountRequirement)
            {
                result.IsValid = true;
            }
            else
            {
                result.UserError = await _localizationService.GetResourceAsync("Plugins.DiscountRules.HadSpentAmount.NotEnough");
            }

            return result;
        }

        /// <summary>
        /// Get URL for rule configuration
        /// </summary>
        public override string GetConfigurationUrl(int discountId, int? discountRequirementId)
        {
            var urlHelper = GetUrlHelper();
            return urlHelper.Action(
                "ConfigureHadSpentAmount",
                "DiscountRequirementRule",
                new { area = "Admin", discountId, discountRequirementId }
            );
        }

        /// <summary>
        /// Gets the system name of the discount requirement rule
        /// </summary>
        public override string SystemName => DiscountRuleHadSpentAmountRequirementDefaults.SystemName;

        /// <summary>
        /// Gets the friendly name of the discount requirement rule
        /// </summary>
        public override string FriendlyName => "تخفیف بر اساس مبلغ خرید";
    }
}