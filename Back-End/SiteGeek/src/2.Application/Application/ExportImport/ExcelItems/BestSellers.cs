namespace Application.ExportImport.ExcelItems;

public class BestSellers
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string GTIN { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int TotalQuantity { get; set; }
}