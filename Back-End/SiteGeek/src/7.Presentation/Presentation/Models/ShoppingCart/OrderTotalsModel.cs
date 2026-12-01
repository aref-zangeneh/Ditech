using Domain.Entities.Discounts;
using Framework.Models;

namespace Presentation.Models.ShoppingCart
{
    public partial record OrderTotalsModel : BaseSiteGeekModel
    {
        public OrderTotalsModel()
        {
            TaxRates = new List<TaxRate>();
            GiftCards = new List<GiftCardModel>();
        }
        public bool PickupInStore { get; set; }
        public bool IsPasKeraye { get; set; }
        public bool IsEditable { get; set; }

        public string SubTotal { get; set; }

        public string SubTotalDiscount { get; set; }

        public string Shipping { get; set; }
        public decimal ShippingFee { get; set; }
        public bool RequiresShipping { get; set; }
        public string SelectedShippingMethod { get; set; }
        public bool HideShippingTotal { get; set; }
        public int ItemsCount { get; set; }
        public string PaymentMethodAdditionalFee { get; set; }

        public string Tax { get; set; }
        public IList<TaxRate> TaxRates { get; set; }
        public bool DisplayTax { get; set; }
        public bool DisplayTaxRates { get; set; }

        public IList<GiftCardModel> GiftCards { get; set; }

        public string OrderTotalDiscount { get; set; }
        public List<Discount> AppliedDiscounts { get; set; }
        public int RedeemedRewardPoints { get; set; }
        public string RedeemedRewardPointsAmount { get; set; }

        public int WillEarnRewardPoints { get; set; }

        public string OrderTotal { get; set; }

        public int MergeableOrderId { get; set; }

        #region Nested classes

        public partial record TaxRate : BaseSiteGeekModel
        {
            public string Rate { get; set; }
            public string Value { get; set; }
        }

        public partial record GiftCardModel : BaseSiteGeekEntityModel
        {
            public string CouponCode { get; set; }
            public string Amount { get; set; }
            public string RemainingAmount { get; set; }
        }

        #endregion
    }
}