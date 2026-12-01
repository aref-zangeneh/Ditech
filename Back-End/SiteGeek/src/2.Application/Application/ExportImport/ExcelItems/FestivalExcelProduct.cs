namespace Application.ExportImport.ExcelItems;

public class FestivalExcelProduct
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ManufacturerName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public bool DisableBuyButton { get; set; }
    public decimal OldPrice { get; set; }
    public decimal FestivalPrice { get; set; }
}