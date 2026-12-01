using Framework.Models;
using Presentation.Models.Common;

namespace Presentation.Models.Customer
{
    public partial record CustomerAddressListModel : BaseSiteGeekModel
    {
        public CustomerAddressListModel()
        {
            Addresses = new List<AddressModel>();
        }

        public IList<AddressModel> Addresses { get; set; }
    }
}