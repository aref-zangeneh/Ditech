namespace Application.Shipping.Models
{
    public record FixedRateListModel
    {
        public IList<FixedRateModel> Items { get; set; } = new List<FixedRateModel>();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}