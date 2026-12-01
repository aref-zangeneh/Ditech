using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Messages
{
    /// <summary>
    /// Represents an email account model
    /// </summary>
    public partial record SMSAccountModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.OperatorName")]
        public string OperatorName { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.SenderNumber")]
        public string SenderNumber { get; set; }

        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.Token")]
        public string Token { get; set; }
        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.IsDefault")]
        public bool IsDefault { get; set; }
        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.IsDefaultSMSAccount")]
        public bool IsDefaultSMSAccount { get; set; }
        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.SendTestSMSTo")]
        public string SendTestSMSTo { get; set; }

        #endregion
    }
}