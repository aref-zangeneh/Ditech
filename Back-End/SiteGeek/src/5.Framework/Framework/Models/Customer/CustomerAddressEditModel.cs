using Framework.Models.Common;

namespace Framework.Models.Customer;

public partial record CustomerAddressEditModel : BaseSiteGeekModel
{
    public CustomerAddressEditModel()
    {
        Address = new AddressModel();
    }

    public AddressModel Address { get; set; }
}