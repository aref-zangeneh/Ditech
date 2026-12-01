namespace Presentation.Models.Catalog
{
    public class ProductEmallsModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsAvailable { get; set; }
        public bool Published { get; set; }
        public string Url { get; set; }
        public string GuarantyName { get; set; }
    }
}
