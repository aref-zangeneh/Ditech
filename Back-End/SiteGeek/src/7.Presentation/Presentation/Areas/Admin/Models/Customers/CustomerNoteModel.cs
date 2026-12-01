using Framework.Models;
using Framework.Mvc.ModelBinding;

namespace Presentation.Areas.Admin.Models.Customers
{
    /// <summary>
    /// Represents a customer note model
    /// </summary>
    public partial record CustomerNoteModel : BaseSiteGeekEntityModel
    {
        #region Properties

        [SiteGeekResourceDisplayName("Admin.Customers.CustomerNotes.Fields.CustomerName")]
        public string CustomerName { get; set; }
        [SiteGeekResourceDisplayName("Admin.Customers.CustomerNotes.Fields.IssuerName")]
        public string IssuerName { get; set; }
        [SiteGeekResourceDisplayName("Admin.Customers.CustomerNotes.Fields.Note")]
        public string Note { get; set; }
        [SiteGeekResourceDisplayName("Admin.Customers.CustomerNotes.Fields.WarehousName")]
        public string WarehouseName { get; set; }
        [SiteGeekResourceDisplayName("Admin.Customers.CustomerNotes.Fields.CreatedOn")]
        public DateTime CreatedOn { get; set; }

        #endregion
    }
}
