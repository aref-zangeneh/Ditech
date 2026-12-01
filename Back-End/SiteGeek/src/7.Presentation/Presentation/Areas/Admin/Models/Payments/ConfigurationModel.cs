using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Payments
{
    public record ConfigurationModel : BaseSiteGeekModel
    {
        public ConfigurationModel()
        {
            Locales = new List<ConfigurationLocalizedModel>();
        }

        public int ActiveStoreScopeConfiguration { get; set; }

        [SiteGeekResourceDisplayName("Widgets.Payments.Manual.Fields.AdditionalFeePercentage")]
        public bool AdditionalFeePercentage { get; set; }

        [SiteGeekResourceDisplayName("Widgets.Payment.CheckMoneyOrder.DescriptionText")]
        public string DescriptionText { get; set; }
        public bool DescriptionText_OverrideForStore { get; set; }

        public bool AdditionalFeePercentage_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Widgets.Payments.Manual.Fields.AdditionalFee")]
        public decimal AdditionalFee { get; set; }
        public bool AdditionalFee_OverrideForStore { get; set; }

        public int TransactModeId { get; set; }
        [SiteGeekResourceDisplayName("Widgets.Payments.Manual.Fields.TransactMode")]
        public SelectList TransactModeValues { get; set; }
        public bool TransactModeId_OverrideForStore { get; set; }
        public bool FromTotalCost_OverrideForStore { get; set; }
        public bool ToTotalCost_OverrideForStore { get; set; }

        public IList<ConfigurationLocalizedModel> Locales { get; set; }

        [SiteGeekResourceDisplayName("Widgets.Payment.CheckMoneyOrder.ShippableProductRequired")]
        public bool ShippableProductRequired { get; set; }
        public bool ShippableProductRequired_OverrideForStore { get; set; }

        [SiteGeekResourceDisplayName("Widgets.Payments.Manual.Fields.FromTotalCost")]
        public string FromTotalCost { get; set; }
        [SiteGeekResourceDisplayName("Widgets.Payments.Manual.Fields.ToTotalCost")]
        public string ToTotalCost { get; set; }

        #region Nested class

        public partial class ConfigurationLocalizedModel : ILocalizedLocaleModel
        {
            public int LanguageId { get; set; }

            [SiteGeekResourceDisplayName("Widgets.Payment.CheckMoneyOrder.DescriptionText")]
            public string DescriptionText { get; set; }
        }

        #endregion
    }
}