using Framework.Models;
using Presentation.Models.Common;

namespace Presentation.Models.Customer
{
    public partial record CustomerAddressEditModel : BaseSiteGeekModel
    {
        public CustomerAddressEditModel()
        {
            Address = new AddressModel();
        }

        public AddressModel Address { get; set; }
    }
}