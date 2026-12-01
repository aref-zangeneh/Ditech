using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.CustomerClub
{
    public class CustomerClubLevelBirthDayGiftCardsModel
    {
        public CustomerClubLevelBirthDayGiftCardsModel()
        {
            CustomerClubLevelBirthDayGiftCardModels = new List<CustomerClubLevelBirthDayGiftCardModel>();
        }
        public IList<CustomerClubLevelBirthDayGiftCardModel> CustomerClubLevelBirthDayGiftCardModels { get; set; }
        public string PrimaryStoreCurrencyCode { get; set; }

        [SiteGeekResourceDisplayName("Admin.GiftCard.BirthDay.Fields.DaysLeftToExpire")]
        public int RemainingDays { get; set; }

        public partial record CustomerClubLevelBirthDayGiftCardModel : BaseSiteGeekModel
        {
            [SiteGeekResourceDisplayName("Admin.GiftCard.BirthDay.Fields.Name")]
            public string CustomerClubLevelName { get; set; }
            [SiteGeekResourceDisplayName("Admin.GiftCard.BirthDay.Fields.Amount")]
            public decimal GiftCardAmount { get; set; }
        }
    }
}