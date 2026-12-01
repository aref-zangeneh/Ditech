using Framework.Models;
using Presentation.Areas.Admin.Models.Common;

namespace Presentation.Areas.Admin.Models.Orders
{
    public partial record OrderAddressModel : BaseSiteGeekModel
    {
        #region Ctor

        public OrderAddressModel()
        {
            Address = new AddressModel();
        }

        #endregion

        #region Properties

        public int OrderId { get; set; }

        public AddressModel Address { get; set; }

        #endregion
    }
}