namespace Application.ExportImport.ExcelItems;
public class CustomProduct
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ManufacturerPartNumber { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string GuarantyName { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public decimal OldPrice { get; set; }
    public int? CombinationId { get; set; }
    public decimal FestivalPrice { get; set; }
    public bool DisableBuyButton { get; set; }
}