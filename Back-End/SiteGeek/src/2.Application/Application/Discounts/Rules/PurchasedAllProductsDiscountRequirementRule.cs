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
using SharedKernel.Extensions.Data;

namespace Application.Discounts.Rules
{
    public class PurchasedAllProductsDiscountRequirementRule : BaseDiscountRequirementRule
    {
        private readonly IDiscountService _discountService;
        private readonly ILocalizationService _localizationService;
        private readonly IReturnRequestService _returnRequestService;
        private readonly IOrderService _orderService;
        private readonly ISettingService _settingService;

        public PurchasedAllProductsDiscountRequirementRule(
            IActionContextAccessor actionContextAccessor,
            IDiscountService discountService,
            ILocalizationService localizationService,
            IReturnRequestService returnRequestService,
            IOrderService orderService,
            ISettingService settingService,
            IUrlHelperFactory urlHelperFactory)
            : base(actionContextAccessor, urlHelperFactory)
        {
            _discountService = discountService;
            _localizationService = localizationService;
            _returnRequestService = returnRequestService;
            _orderService = orderService;
            _settingService = settingService;
        }

        public override async Task<DiscountRequirementValidationResult> CheckRequirementAsync(DiscountRequirementValidationRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var result = new DiscountRequirementValidationResult();

            var restrictedProductVariantIdsStr = await _settingService.GetSettingByKeyAsync<string>(string.Format(DiscountRulePurchasedAllProductsRequirementDefaults.SETTINGS_KEY, request.DiscountRequirementId));

            if (string.IsNullOrWhiteSpace(restrictedProductVariantIdsStr))
            {
                result.IsValid = true;
                return result;
            }

            if (request.Customer == null)
                return result;

            List<int> restrictedProductIds;
            try
            {
                restrictedProductIds = restrictedProductVariantIdsStr
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x))
                    .ToList();
            }
            catch
            {
                return result;
            }

            if (restrictedProductIds.Count == 0)
                return result;

            var customerId = request.Customer.Id;

            var availableOrders = await _orderService.SearchOrdersAsync(
                customerId: customerId,
                osIds: new List<int> { (int)Domain.Entities.Orders.Enums.OrderStatus.Complete });

            var purchasedProductIds = await availableOrders
                .SelectManyAwait(async order => await _orderService.GetOrderItemsAsync(order.Id))
                .WhereAwait(async orderItem =>
                {
                    var returnRequests = (await _returnRequestService.SearchReturnRequestsAsync(customerId: customerId, orderItemId: orderItem.Id))
                        .Where(returnRequest => returnRequest.ReturnRequestStatus != Domain.Entities.Orders.Enums.ReturnRequestStatus.Cancelled &&
                                                returnRequest.ReturnRequestStatus != Domain.Entities.Orders.Enums.ReturnRequestStatus.RequestRejected &&
                                                returnRequest.ReturnRequestStatus != Domain.Entities.Orders.Enums.ReturnRequestStatus.ItemsRepaired);
                    var returnedQuantity = 0;
                    foreach (var returnRequest in returnRequests)
                        returnedQuantity += returnRequest.Quantity;

                    return returnedQuantity < orderItem.Quantity;
                })
                .Select(orderItem => orderItem.ProductId)
                .Distinct()
                .ToListAsync();

            result.IsValid = restrictedProductIds
                .All(productId => purchasedProductIds.Any(purchasedProductId => purchasedProductId == productId));

            return result;
        }

        public override string GetConfigurationUrl(int discountId, int? discountRequirementId)
        {
            var urlHelper = GetUrlHelper();
            return urlHelper.Action(
                "ConfigurePurchasedAllProducts",
                "DiscountRequirementRule",
                new { area = "Admin", discountId, discountRequirementId }
            );
        }

        public override string SystemName => DiscountRulePurchasedAllProductsRequirementDefaults.SYSTEM_NAME;
        public override string FriendlyName => "DiscountBasedOnPurchasedAllPreferredProducts";
    }
}