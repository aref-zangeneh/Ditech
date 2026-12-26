using Framework.Models;
using Framework.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Messages
{
    /// <summary>
    /// Represents an email account model
    /// </summary>
    public partial record SMSTemplateModel : BaseSiteGeekEntityModel
    {
        public SMSTemplateModel()
        {
            AvailableSMSAccounts = new List<SelectListItem>();
        }
        #region Properties

        [SiteGeekResourceDisplayName("Admin.ContentManagement.SMSTemplates.Fields.AllowedTokens")]
        public string AllowedTokens { get; set; }
        [SiteGeekResourceDisplayName("Admin.contentmanagement.SMSTemplates.Fields.Name")]
        public string Name { get; set; }
        [SiteGeekResourceDisplayName("Admin.contentmanagement.SMSTemplates.Fields.SMSAccountId")]
        public int SMSAccountId { get; set; }
        [SiteGeekResourceDisplayName("Admin.contentmanagement.SMSTemplates.Fields.Body")]
        public string Body { get; set; }
        [SiteGeekResourceDisplayName("Admin.contentmanagement.SMSTemplates.Fields.IsActive")]
        public bool IsActive { get; set; }
        [SiteGeekResourceDisplayName("Admin.Configuration.SMSAccounts.Fields.IsSMSAccount")]
        public string SMSAccountName { get; set; }
        public string SenderLineNumber { get; set; } = string.Empty;
        public string ProvidersLinesJson { get; set; } = "[]";
        public IEnumerable<SelectListItem> AvailableSMSAccounts { get; set; }

        #endregion
    }

    public partial record SMSTemplateLocalizedModel : ILocalizedLocaleModel
    {
        public SMSTemplateLocalizedModel()
        {
            AvailableSMSAccounts = new List<SelectListItem>();
        }

        public int LanguageId { get; set; }

        [SiteGeekResourceDisplayName("Admin.contentmanagement.SMSTemplates.Fields.Name")]
        public string Name { get; set; }
        [SiteGeekResourceDisplayName("Admin.contentmanagement.SMSTemplates.Fields.SMSAccountId")]
        public int SMSAccountId { get; set; }
        [SiteGeekResourceDisplayName("Admin.contentmanagement.SMSTemplates.Fields.Body")]
        public string Body { get; set; }
        [SiteGeekResourceDisplayName("Admin.contentmanagement.SMSTemplates.Fields.IsActive")]
        public bool IsActive { get; set; }
        public IList<SelectListItem> AvailableSMSAccounts { get; set; }
    }
}