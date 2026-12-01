using Framework.Models;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer activity log model
    /// </summary>
    public partial record CustomerWalletActivityLogModel : BaseSiteGeekEntityModel
    {
        #region Ctor
        //public CustomerWalletActivityLogModel()
        //{
        //    ActivityLogType = new List<SelectListItem>();
        //}
        #endregion

        #region Properties
        public DateTime CreatedOn { get; set; }
        //[SiteGeekResourceDisplayName("Admin.Customers.WalletActivityLog.Fields.ActivityLogType")]
        //public int ActivityLogTypeId { get; set; }
        public string ActivityLogTypeName { get; set; }

        public string IpAddress { get; set; }

        public string Comment { get; set; }

        public string NameAndPhonenumber { get; set; }

        public int CustomerId { get; set; }


        #endregion
    }
}