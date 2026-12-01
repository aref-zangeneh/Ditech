namespace Application.ExportImport.ExcelItems;

public class FestivalExcelItem
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Gtin { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal FestivalPrice { get; set; }
}