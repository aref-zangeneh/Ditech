namespace Application.ExportImport;

public sealed class ExcelImportRowError
{
    public int RowNumber { get; set; }
    public string Identifier { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public sealed class ExcelImportReport
{
    public bool Success { get; set; }
    public string EntityKey { get; set; } = string.Empty;
    public string EntityTitle { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int UpdatedCount { get; set; }
    public int CreatedCount { get; set; }
    public int SuccessCount => UpdatedCount + CreatedCount;
    public int ErrorCount => Errors.Count;
    public List<string> MatchedColumns { get; set; } = new();
    public List<string> IgnoredColumns { get; set; } = new();
    public List<ExcelImportRowError> Errors { get; set; } = new();
}
