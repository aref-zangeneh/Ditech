using Application.ExportImport;
using Domain.Entities.Catalog;

namespace Presentation.Areas.Admin.Services;

public sealed class AdminExcelEntityInfo
{
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public bool SupportsImport { get; set; } = true;
}

public sealed class ClientTableExportRequest
{
    public string Title { get; set; } = "گزارش";
    public string FileName { get; set; } = "export.xlsx";
    public List<string> Headers { get; set; } = new();
    public List<List<string>> Rows { get; set; } = new();
}

public interface IAdminUniversalExcelService
{
    AdminExcelEntityInfo? GetEntityInfo(string entityKey);
    IReadOnlyList<AdminExcelEntityInfo> GetAllEntities();
    Task<bool> AuthorizeEntityAsync(string entityKey);

    Task<(byte[] Bytes, string FileName)> ExportEntityAsync(string entityKey, IList<int>? selectedIds = null);
    Task<byte[]> ExportProductsFullAsync(IEnumerable<Product> products);
    Task<ExcelImportReport> ImportEntityAsync(string entityKey, Stream excelStream);
    Task<ExcelImportReport> ImportProductsFullAsync(Stream excelStream);
    byte[] ExportClientTable(ClientTableExportRequest request);
}
