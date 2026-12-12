using Framework.Models;
using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Settings
{
    /// <summary>
    /// Represents a store information settings model
    /// </summary>
    public partial record StoreInformationSettingsModel : BaseSiteGeekModel, ISettingsModel
    {
        #region Ctor

        public StoreInformationSettingsModel()
        {
            AvailableStoreThemes = new List<ThemeModel>();
            CustomerClubPriceRange = new List<CustomerClubPriceRangeItem>();
        }

        #endregion

        #region Properties

        public int ActiveStoreScopeConfiguration { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.StoreClosed")]
        public bool StoreClosed { get; set; }
        public bool StoreClosed_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.DefaultStoreTheme")]
        public string DefaultStoreTheme { get; set; }
        public bool DefaultStoreTheme_OverrideForStore { get; set; }
        public IList<ThemeModel> AvailableStoreThemes { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.AllowCustomerToSelectTheme")]
        public bool AllowCustomerToSelectTheme { get; set; }
        public bool AllowCustomerToSelectTheme_OverrideForStore { get; set; }

        [UIHint("Picture")]
        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.Logo")]
        public int LogoPictureId { get; set; }
        public bool LogoPictureId_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.DisplayEuCookieLawWarning")]
        public bool DisplayEuCookieLawWarning { get; set; }
        public bool DisplayEuCookieLawWarning_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.FacebookLink")]
        public string FacebookLink { get; set; }
        public bool FacebookLink_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.TwitterLink")]
        public string TwitterLink { get; set; }
        public bool TwitterLink_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.YoutubeLink")]
        public string YoutubeLink { get; set; }
        public bool YoutubeLink_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.InstagramLink")]
        public string InstagramLink { get; set; }
        public bool InstagramLink_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.TelegramLink")]
        public string TelegramLink { get; set; }
        public bool TelegramLink_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.WhatsAppLink")]
        public string WhatsAppLink { get; set; }
        public bool WhatsAppLink_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.LinkedInLink")]
        public string LinkedInLink { get; set; }
        public bool LinkedInLink_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.AparatLink")]
        public string AparatLink { get; set; }
        public bool AparatLink_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.SubjectFieldOnContactUsForm")]
        public bool SubjectFieldOnContactUsForm { get; set; }
        public bool SubjectFieldOnContactUsForm_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.UseSystemEmailForContactUsForm")]
        public bool UseSystemEmailForContactUsForm { get; set; }
        public bool UseSystemEmailForContactUsForm_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.PopupForTermsOfServiceLinks")]
        public bool PopupForTermsOfServiceLinks { get; set; }
        public bool PopupForTermsOfServiceLinks_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.CustomerClubIsActive")]
        public bool CustomerClubIsActive { get; set; }
        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.CustomerClubPriceRange")]

        public List<CustomerClubPriceRangeItem> CustomerClubPriceRange { get; set; }
        [SiteGeekResourceDisplayName("Admin.Configuration.Settings.GeneralCommon.CustomerClubDiscountExpireAfter")]
        public int CustomerClubDiscountExpireAfter { get; set; }

        public string CustomerClubPriceRangeJSON { get; set; }


        #endregion

        #region Nested classes

        public partial record ThemeModel
        {
            public string SystemName { get; set; }
            public string FriendlyName { get; set; }
            public string PreviewImageUrl { get; set; }
            public string PreviewText { get; set; }
            public bool SupportRtl { get; set; }
            public bool Selected { get; set; }
        }

        public partial record CustomerClubPriceRangeItem
        {
            public int From { get; set; }
            public int To { get; set; }
            public int Percentage { get; set; }
            public decimal MaxDiscount { get; set; }
            public int LevelId { get; set; }

        }

        #endregion
    }
}