using Application.Configuration;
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
    public class HasOneProductDiscountRequirementRule : BaseDiscountRequirementRule
    {
        private readonly IDiscountService _discountService;
        private readonly ILocalizationService _localizationService;
        private readonly ISettingService _settingService;
        private readonly IShoppingCartService _shoppingCartService;

        public HasOneProductDiscountRequirementRule(
            IActionContextAccessor actionContextAccessor,
            IDiscountService discountService,
            ILocalizationService localizationService,
            ISettingService settingService,
            IShoppingCartService shoppingCartService,
            IUrlHelperFactory urlHelperFactory)
            : base(actionContextAccessor, urlHelperFactory)
        {
            _discountService = discountService;
            _localizationService = localizationService;
            _settingService = settingService;
            _shoppingCartService = shoppingCartService;
        }

        public override async Task<DiscountRequirementValidationResult> CheckRequirementAsync(DiscountRequirementValidationRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var result = new DiscountRequirementValidationResult();

            var restrictedProductIds = await _settingService.GetSettingByKeyAsync<string>(string.Format(DiscountRuleHasOneProductRequirementDefaults.SETTINGS_KEY, request.DiscountRequirementId));
            if (string.IsNullOrWhiteSpace(restrictedProductIds))
            {
                result.IsValid = true;
                return result;
            }

            if (request.Customer == null)
                return result;

            var restrictedProducts = restrictedProductIds.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            if (!restrictedProducts.Any())
                return result;

            var cart = (await _shoppingCartService.GetShoppingCartAsync(
                customer: request.Customer,
                shoppingCartType: Domain.Entities.Orders.Enums.ShoppingCartType.ShoppingCart,
                storeId: request.Store?.Id ?? 0))
                .GroupBy(sci => sci.ProductId)
                .Select(g => new { ProductId = g.Key, TotalQuantity = g.Sum(x => x.Quantity) });

            var found = false;
            foreach (var restrictedProduct in restrictedProducts)
            {
                if (string.IsNullOrWhiteSpace(restrictedProduct))
                    continue;

                foreach (var sci in cart)
                {
                    if (restrictedProduct.Contains(":"))
                    {
                        if (restrictedProduct.Contains("-"))
                        {
                            if (!int.TryParse(restrictedProduct.Split(':')[0], out var restrictedProductId))
                                return result;
                            if (!int.TryParse(restrictedProduct.Split(':')[1].Split('-')[0], out var quantityMin))
                                return result;
                            if (!int.TryParse(restrictedProduct.Split(':')[1].Split('-')[1], out var quantityMax))
                                return result;

                            if (sci.ProductId == restrictedProductId && quantityMin <= sci.TotalQuantity && sci.TotalQuantity <= quantityMax)
                            {
                                found = true;
                                break;
                            }
                        }
                        else
                        {
                            if (!int.TryParse(restrictedProduct.Split(':')[0], out var restrictedProductId))
                                return result;
                            if (!int.TryParse(restrictedProduct.Split(':')[1], out var quantity))
                                return result;

                            if (sci.ProductId == restrictedProductId && sci.TotalQuantity == quantity)
                            {
                                found = true;
                                break;
                            }
                        }
                    }
                    else
                    {
                        if (int.TryParse(restrictedProduct, out var restrictedProductId))
                        {
                            if (sci.ProductId == restrictedProductId)
                            {
                                found = true;
                                break;
                            }
                        }
                    }
                }

                if (found)
                {
                    break;
                }
            }

            if (found)
            {
                result.IsValid = true;
                return result;
            }

            return result;
        }

        public override string GetConfigurationUrl(int discountId, int? discountRequirementId)
        {
            var urlHelper = GetUrlHelper();
            return urlHelper.Action(
                "ConfigureHasOneProduct",
                "DiscountRequirementRule",
                new { area = "Admin", discountId, discountRequirementId }
            );
        }

        public override string SystemName => DiscountRuleHasOneProductRequirementDefaults.SYSTEM_NAME;
        public override string FriendlyName => "تخفیف بر اساس وجود یک محصول مشروط در سبد خرید";
    }
}