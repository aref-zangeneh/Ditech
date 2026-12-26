using Framework.Models;
using Framework.Mvc.ModelBinding;
using SharedKernel.Settings.Messages;

namespace Presentation.Areas.Admin.Models.Messages
{
    /// <summary>
    /// Represents a dynamic multi-provider & multi-line SMS account model.
    /// </summary>
    public partial record SMSAccountModel : BaseSiteGeekEntityModel
    {
        public SMSAccountModel()
        {
            SenderLines = new List<SmsSenderLine>();
            ProviderSettings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.OperatorName")]
        public string OperatorName { get; set; } = string.Empty;

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.SenderNumber")]
        public string SenderNumber { get; set; } = string.Empty;

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.Token")]
        public string Token { get; set; } = string.Empty;

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.IsDefault")]
        public bool IsDefault { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.IsDefaultSMSAccount")]
        public bool IsDefaultSMSAccount { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.SendTestSMSTo")]
        public string SendTestSMSTo { get; set; } = string.Empty;

        // --- Dynamic Multi-Provider & Multi-Line Properties ---

        public string ProviderType { get; set; } = SmsProviderTypes.Kavenegar;
        public string ProviderDisplayTitle { get; set; } = string.Empty;
        public bool IsEnabled { get; set; } = true;
        public bool SandboxMode { get; set; }

        public int SenderLinesCount { get; set; }
        public string SenderLinesSummary { get; set; } = string.Empty;
        public string StatusSummary { get; set; } = string.Empty;

        public Dictionary<string, string> ProviderSettings { get; set; }
        public List<SmsSenderLine> SenderLines { get; set; }

        /// <summary>
        /// Bound JSON payload of dynamic provider settings from the UI.
        /// </summary>
        public string ProviderSettingsJson { get; set; } = "{}";

        /// <summary>
        /// Bound JSON payload of sender lines from the UI.
        /// </summary>
        public string SenderLinesJson { get; set; } = "[]";

        /// <summary>
        /// Metadata registry JSON for rendering provider-specific fields dynamically.
        /// </summary>
        public string ProviderSchemasJson { get; set; } = "[]";

        // Test SMS extras
        public string SendTestFromLine { get; set; } = string.Empty;
        public string SendTestMessage { get; set; } = "سلام، این یک پیامک آزمایشی از پنل مدیریت دای‌تک است.";
        public bool SendTestUseTemplate { get; set; }
        public string SendTestTemplateId { get; set; } = string.Empty;
        public string SendTestTemplateParams { get; set; } = string.Empty;
    }
}
