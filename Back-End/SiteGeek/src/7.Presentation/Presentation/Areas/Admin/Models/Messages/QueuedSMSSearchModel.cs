using Framework.Models;
using Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Presentation.Areas.Admin.Models.Messages
{
    /// <summary>
    /// Represents a queued sms search model
    /// </summary>
    public partial record QueuedSMSSearchModel : BaseSearchModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.List.StartDate")]
        [UIHint("DateNullable")]
        public DateTime? SearchStartDate { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.List.EndDate")]
        [UIHint("DateNullable")]
        public DateTime? SearchEndDate { get; set; }

        //[DataType(DataType.SMSAddress)]
        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.List.FromSMS")]
        public string SearchFromSMS { get; set; }

        //[DataType(DataType.SMSAddress)]
        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.List.ToSMS")]
        public string SearchToSMS { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.List.LoadNotSent")]
        public bool SearchLoadNotSent { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.List.MaxSentTries")]
        public int SearchMaxSentTries { get; set; }

        [SiteGeekResourceDisplayName("Admin.System.QueuedSMSs.List.GoDirectlyToNumber")]
        public int GoDirectlyToNumber { get; set; }

        #endregion
    }
}