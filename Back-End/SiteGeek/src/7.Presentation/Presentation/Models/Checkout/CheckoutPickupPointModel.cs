using Framework.Models;

namespace Presentation.Models.Checkout
{
    public partial record CheckoutPickupPointModel : BaseSiteGeekModel
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ProviderSystemName { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string County { get; set; }

        public string StateName { get; set; }

        public string StateProvinceName { get; set; }

        public string CountryName { get; set; }

        public string ZipPostalCode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string PickupFee { get; set; }
        public decimal PickupFeeValue { get; set; }

        public string OpeningHours { get; set; }
        public int CityId { get; set; }
    }
}