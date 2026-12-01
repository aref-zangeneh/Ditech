using Framework.Models;

namespace Presentation.Models.Customer
{
    /// <summary>
    /// Represents a gift card model
    /// </summary>
    public partial record GiftCardModel : BaseSiteGeekEntityModel
    {
        #region Properties
        public string Amount { get; set; }
        public int CustomerId { get; set; }

        public string RemainingAmount { get; set; }

        public bool IsGiftCardActivated { get; set; }

        public string GiftCardCouponCode { get; set; }

        public DateTime CreatedOn { get; set; }
        public string CouponCode { get; set; }
        #endregion
    }
}