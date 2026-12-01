namespace Application.Shipping.Models
{
    public record ShippingByWeightByTotalModel
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int StateProvinceId { get; set; }
        public string StateProvinceName { get; set; }
        public int CityId { get; set; }
        public string CityName { get; set; }
        public int ZoneId { get; set; }
        public string ZoneName { get; set; }
        public string Zip { get; set; }
        public int ShippingMethodId { get; set; }
        public string ShippingMethodName { get; set; }
        public int? TransitDays { get; set; }
        public decimal WeightFrom { get; set; }
        public decimal WeightTo { get; set; }
        public decimal OrderSubtotalFrom { get; set; }
        public decimal OrderSubtotalTo { get; set; }
        public decimal AdditionalFixedCost { get; set; }
        public decimal PercentageRateOfSubtotal { get; set; }
        public decimal RatePerWeightUnit { get; set; }
        public decimal LowerWeightLimit { get; set; }
        public string DataHtml { get; set; }
        public string PrimaryStoreCurrencyCode { get; set; }
        public string BaseWeightIn { get; set; }
        public IList<(int Id, string Name)> AvailableCitys { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableStates { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableZones { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableShippingMethods { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableStores { get; set; } = new List<(int, string)>();
        public IList<(int Id, string Name)> AvailableWarehouses { get; set; } = new List<(int, string)>();
    }
}