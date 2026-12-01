namespace Application.Widgets.Models
{
    public record GoogleAnalyticsConfigurationModel
    {
        public int ActiveStoreScopeConfiguration { get; set; }
        public string GoogleId { get; set; }
        public bool GoogleId_OverrideForStore { get; set; }
        public bool EnableEcommerce { get; set; }
        public bool EnableEcommerce_OverrideForStore { get; set; }
        public bool UseJsToSendEcommerceInfo { get; set; }
        public bool UseJsToSendEcommerceInfo_OverrideForStore { get; set; }
        public string TrackingScript { get; set; }
        public bool TrackingScript_OverrideForStore { get; set; }
        public bool IncludingTax { get; set; }
        public bool IncludingTax_OverrideForStore { get; set; }
        public bool IncludeCustomerId { get; set; }
        public bool IncludeCustomerId_OverrideForStore { get; set; }
    }
}