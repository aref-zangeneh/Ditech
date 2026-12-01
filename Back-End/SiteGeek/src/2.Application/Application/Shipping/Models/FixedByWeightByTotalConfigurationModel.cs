namespace Application.Shipping.Models
{
    public record FixedByWeightByTotalConfigurationModel
    {
        public bool LimitMethodsToCreated { get; set; }
        public bool ShippingByWeightByTotalEnabled { get; set; }

        public int SearchStoreId { get; set; }
        public int SearchWarehouseId { get; set; }
        public int SearchStateProvinceId { get; set; }
        public int SearchCityId { get; set; }
        public int SearchZoneId { get; set; }
        public string SearchZip { get; set; }
        public int SearchShippingMethodId { get; set; }

        public IList<(int Id, string Name)> AvailableCountries { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableZones { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableStates { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableShippingMethods { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableStores { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableWarehouses { get; set; } = new List<(int, string)>();
    }
}