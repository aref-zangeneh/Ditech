using Framework.Models;
using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Messages
{
    /// <summary>
    /// Represents a queued sms model
    /// </summary>
    public partial record QueuedSMSModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.Id")]
        public override int Id { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.Priority")]
        public string PriorityName { get; set; }

        //[SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.From")]
        //public string From { get; set; }

        //[SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.FromName")]
        //public string FromName { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.To")]
        public string To { get; set; }

        //[SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.ToName")]
        //public string ToName { get; set; }

        //[SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.ReplyTo")]
        //public string ReplyTo { get; set; }

        //[SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.ReplyToName")]
        //public string ReplyToName { get; set; }

        //[SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.CC")]
        //public string CC { get; set; }

        //[SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.Bcc")]
        //public string Bcc { get; set; }

        //[SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.Subject")]
        //public string Subject { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.Body")]
        public string Body { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.AttachmentFilePath")]
        public string AttachmentFilePath { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.AttachedDownload")]
        [UIHint("Download")]
        public int AttachedDownloadId { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.CreatedOn")]
        public DateTime CreatedOn { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.SendImmediately")]
        public bool SendImmediately { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.DontSendBeforeDate")]
        [UIHint("DateTimeNullable")]
        public DateTime? DontSendBeforeDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.SentTries")]
        public int SentTries { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.SentOn")]
        public DateTime? SentOn { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.Fields.SMSAccountName")]
        public string SMSAccountName { get; set; }
        public string FromUsername { get; set; }
        public string From { get; set; }



        #endregion
    }
}