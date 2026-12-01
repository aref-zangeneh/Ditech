namespace Application.Shipping.Models
{
    public record ShippingByWeightByTotalListModel
    {
        public IList<ShippingByWeightByTotalModel> Items { get; set; } = new List<ShippingByWeightByTotalModel>();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}