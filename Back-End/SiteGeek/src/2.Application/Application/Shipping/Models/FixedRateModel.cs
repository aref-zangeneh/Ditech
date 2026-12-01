namespace Application.Shipping.Models
{
    public record FixedRateModel
    {
        public int ShippingMethodId { get; set; }
        public string ShippingMethodName { get; set; }
        public decimal Rate { get; set; }
        public int? TransitDays { get; set; }
    }
}