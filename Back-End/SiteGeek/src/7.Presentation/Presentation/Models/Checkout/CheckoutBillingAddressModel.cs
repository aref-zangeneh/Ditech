using Framework.Models;
using Presentation.Models.Common;
using Presentation.Models.Customer;

namespace Presentation.Models.Checkout
{
    public partial record CheckoutBillingAddressModel : BaseSiteGeekModel
    {
        public CheckoutBillingAddressModel()
        {
            ExistingAddresses = new List<AddressModel>();
            InvalidExistingAddresses = new List<AddressModel>();
            BillingNewAddress = new AddressModel();
        }

        public IList<string> Warnings { get; set; }
        public IList<AddressModel> ExistingAddresses { get; set; }
        public IList<AddressModel> InvalidExistingAddresses { get; set; }

        public CheckoutShippingMethodModel CheckoutShippingMethodModel { get; set; }
        public CheckoutShippingAddressModel CheckoutShippingAddressModel { get; set; }

        public AddressModel BillingNewAddress { get; set; }
        public AddressModel NewLegalAddress { get; set; }
        public CustomerInformationModel MainBillingAddress { get; set; }
        public CustomerLegalInformationModel LegalBillingAddress { get; set; }

        public bool ShipToSameAddress { get; set; }
        public bool ShipToSameAddressAllowed { get; set; }

        /// <summary>
        /// Used on one-page checkout page
        /// </summary>
        public bool NewAddressPreselected { get; set; }

    }
}