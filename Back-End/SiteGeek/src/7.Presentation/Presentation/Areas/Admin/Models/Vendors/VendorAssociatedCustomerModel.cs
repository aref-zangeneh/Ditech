using Framework.Models;

namespace Presentation.Areas.Admin.Models.Vendors
{
    /// <summary>
    /// Represents a vendor associated customer model
    /// </summary>
    public partial record VendorAssociatedCustomerModel : BaseSiteGeekEntityModel
    {
        #region Properties

        public string Email { get; set; }

        #endregion
    }
}