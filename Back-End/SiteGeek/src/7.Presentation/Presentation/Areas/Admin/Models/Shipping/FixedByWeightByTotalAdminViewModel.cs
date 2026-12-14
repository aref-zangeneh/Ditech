using Domain.Entities.Shipping;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Areas.Admin.Models.Shipping
{
    public class FixedByWeightByTotalAdminViewModel
    {
        public bool ShippingByWeightByTotalEnabled { get; set; }
        public bool LimitMethodsToCreated { get; set; }
        public IList<FixedShippingMethodRateRow> FixedRates { get; set; } = new List<FixedShippingMethodRateRow>();
        public IList<WeightByTotalRateRow> WeightRates { get; set; } = new List<WeightByTotalRateRow>();
        public IList<SelectListItem> AvailableShippingMethods { get; set; } = new List<SelectListItem>();
        public IList<SelectListItem> AvailableStateProvinces { get; set; } = new List<SelectListItem>();
        public IList<SelectListItem> AvailableWarehouses { get; set; } = new List<SelectListItem>();
    }

    public class FixedShippingMethodRateRow
    {
        public int ShippingMethodId { get; set; }
        public string ShippingMethodName { get; set; }
        public decimal Rate { get; set; }
        public int? TransitDays { get; set; }
    }

    public class WeightByTotalRateRow
    {
        public int Id { get; set; }
        public string ShippingMethodName { get; set; }
        public string StateProvinceName { get; set; }
        public string WarehouseName { get; set; }
        public string Zip { get; set; }
        public decimal WeightFrom { get; set; }
        public decimal WeightTo { get; set; }
        public decimal OrderSubtotalFrom { get; set; }
        public decimal OrderSubtotalTo { get; set; }
        public decimal AdditionalFixedCost { get; set; }
        public decimal PercentageRateOfSubtotal { get; set; }
        public decimal RatePerWeightUnit { get; set; }
        public int? TransitDays { get; set; }
    }
}
