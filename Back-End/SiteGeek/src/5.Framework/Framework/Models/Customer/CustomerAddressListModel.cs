using Framework.Models.Common;

namespace Framework.Models.Customer;

public partial record CustomerAddressListModel : BaseSiteGeekModel
{
    public CustomerAddressListModel()
    {
        Addresses = new List<AddressModel>();
    }

    public IList<AddressModel> Addresses { get; set; }
}