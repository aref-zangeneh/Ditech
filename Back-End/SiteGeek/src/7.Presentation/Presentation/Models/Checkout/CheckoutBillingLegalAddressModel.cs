using Framework.Models;

namespace Presentation.Models.Checkout
{
    public partial record CheckoutBillingLegalAddressModel : BaseSiteGeekModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Company { get; set; }
        public int? StateProvinceId { get; set; }
        public int? CityId { get; set; }
        public string City { get; set; }
        public string Address1 { get; set; }
        public string ZipPostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Sabt { get; set; }
        public string ShenaseMelli { get; set; }
        public string CodeEghtesadi { get; set; }
        public string Sheba { get; set; }
        public string TelephoneSabt { get; set; }

    }
}