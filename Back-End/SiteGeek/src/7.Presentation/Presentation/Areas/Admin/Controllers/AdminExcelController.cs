using System.Text;
using Application.ExportImport;
using Application.Security;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using Presentation.Areas.Admin.Services;
using SharedKernel;

namespace Presentation.Areas.Admin.Controllers;

[SaveSelectedTab(ignore: true)]
public partial class AdminExcelController : BaseAdminController
{
    private readonly IAdminUniversalExcelService _excelService;
    private readonly IPermissionService _permissionService;

    public AdminExcelController(
        IAdminUniversalExcelService excelService,
        IPermissionService permissionService)
    {
        _excelService = excelService;
        _permissionService = permissionService;
    }

    /// <summary>
    /// Validates and normalizes an uploaded .xlsx or .csv file into a readable .xlsx MemoryStream.
    /// Returns a clear Persian error message if the file is legacy .xls, encrypted, or corrupt.
    /// </summary>
    public static async Task<(MemoryStream? Stream, string? ErrorMessage)> PrepareUploadedExcelStreamAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return (null, "لطفاً یک فایل اکسل معتبر (.xlsx یا .csv) انتخاب کنید.");

        var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant() ?? string.Empty;
        if (ext == ".xls")
            return (null, "فرمت قدیمی اکسل (.xls) پشتیبانی نمی‌شود. لطفاً فایل را در اکسل با فرمت «Excel Workbook (.xlsx)» ذخیره کرده و مجدداً بارگذاری کنید.");

        var raw = new MemoryStream();
        await file.CopyToAsync(raw);
        raw.Position = 0;

        var headerBytes = new byte[Math.Min(8, raw.Length)];
        _ = await raw.ReadAsync(headerBytes, 0, headerBytes.Length);
        raw.Position = 0;

        // Detect OLE2 binary (.xls) or encrypted compound document regardless of extension
        if (headerBytes.Length >= 4 && headerBytes[0] == 0xD0 && headerBytes[1] == 0xCF && headerBytes[2] == 0x11 && headerBytes[3] == 0xE0)
        {
            await raw.DisposeAsync();
            return (null, "فایل انتخاب‌شده با فرمت قدیمی (.xls) یا رمزگذاری‌شده است. لطفاً فایل را بدون رمز عبور و با فرمت .xlsx ذخیره کنید.");
        }

        // Valid ZIP / OOXML package starts with PK (0x50, 0x4B)
        var isZip = headerBytes.Length >= 2 && headerBytes[0] == 0x50 && headerBytes[1] == 0x4B;
        if (isZip)
        {
            return (raw, null);
        }

        // Convert UTF-8 / UTF-8-BOM CSV (or .csv file) into an in-memory .xlsx workbook cleanly
        if (ext == ".csv" || (ext != ".xlsx" && ext != ".xlsm"))
        {
            if (ext != ".csv")
            {
                await raw.DisposeAsync();
                return (null, "فرمت فایل باید اکسل (.xlsx یا .csv) باشد.");
            }

            try
            {
                using var reader = new StreamReader(raw, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: false);
                var csvText = await reader.ReadToEndAsync();
                var rows = ParseCsv(csvText);
                if (rows.Count == 0)
                    return (null, "فایل CSV خالی است یا هیچ سطر داده‌ای در آن یافت نشد.");

                var xlsxStream = new MemoryStream();
                using (var xl = new ExcelPackage())
                {
                    var ws = xl.Workbook.Worksheets.Add("Sheet1");
                    for (var r = 0; r < rows.Count; r++)
                    {
                        for (var c = 0; c < rows[r].Count; c++)
                            ws.Cells[r + 1, c + 1].Value = rows[r][c];
                    }
                    xl.SaveAs(xlsxStream);
                }
                xlsxStream.Position = 0;
                return (xlsxStream, null);
            }
            catch (Exception ex)
            {
                return (null, $"خطا در خواندن فایل CSV: {ex.Message}");
            }
        }

        await raw.DisposeAsync();
        return (null, "فایل انتخاب‌شده یک فایل اکسل معتبر (.xlsx) نیست یا خراب است. لطفاً فایل را مجدداً با اکسل ذخیره کرده و بارگذاری نمایید.");
    }

    private static List<List<string>> ParseCsv(string text)
    {
        var rows = new List<List<string>>();
        if (string.IsNullOrWhiteSpace(text))
            return rows;

        // Detect delimiter from first non-empty line (comma vs semicolon vs tab)
        var firstLine = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
        var delimiter = firstLine.Count(c => c == ';') > firstLine.Count(c => c == ',') ? ';'
            : (firstLine.Count(c => c == '\t') > firstLine.Count(c => c == ',') ? '\t' : ',');

        var currentRow = new List<string>();
        var sb = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    sb.Append(ch);
                }
            }
            else
            {
                if (ch == '"')
                {
                    inQuotes = true;
                }
                else if (ch == delimiter)
                {
                    currentRow.Add(sb.ToString());
                    sb.Clear();
                }
                else if (ch == '\r' || ch == '\n')
                {
                    if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                        i++;
                    currentRow.Add(sb.ToString());
                    sb.Clear();
                    if (currentRow.Any(cell => !string.IsNullOrWhiteSpace(cell)))
                        rows.Add(currentRow);
                    currentRow = new List<string>();
                }
                else
                {
                    sb.Append(ch);
                }
            }
        }

        if (sb.Length > 0 || currentRow.Count > 0)
        {
            currentRow.Add(sb.ToString());
            if (currentRow.Any(cell => !string.IsNullOrWhiteSpace(cell)))
                rows.Add(currentRow);
        }

        return rows;
    }

    /// <summary>
    /// Lists all registered universal Excel entity keys & metadata for the Admin UI.
    /// </summary>
    [HttpGet]
    public virtual async Task<IActionResult> Entities()
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.AccessAdminPanel))
            return Forbid();

        return Json(_excelService.GetAllEntities());
    }

    /// <summary>
    /// Exports any registered Admin entity to a Persian RTL Vazirmatn .xlsx workbook.
    /// </summary>
    [HttpGet]
    public virtual async Task<IActionResult> Export(string entity, string? selectedIds = null)
    {
        if (string.IsNullOrWhiteSpace(entity))
            return BadRequest("نام بخش مورد نظر برای خروجی اکسل مشخص نشده است.");

        var info = _excelService.GetEntityInfo(entity);
        if (info == null)
            return NotFound($"بخش «{entity}» برای خروجی اکسل یافت نشد.");

        if (!await _excelService.AuthorizeEntityAsync(entity))
            return AccessDeniedView();

        List<int>? ids = null;
        if (!string.IsNullOrWhiteSpace(selectedIds))
        {
            ids = selectedIds
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => int.TryParse(s.Trim(), out var v) ? v : 0)
                .Where(v => v > 0)
                .Distinct()
                .ToList();
        }

        var (bytes, fileName) = await _excelService.ExportEntityAsync(entity, ids);
        return File(bytes, MimeTypes.TextXlsx, fileName);
    }

    /// <summary>
    /// Imports/updates any writable Admin entity from an uploaded .xlsx or .csv file.
    /// Missing columns are cleanly skipped; returns a complete per-row ExcelImportReport JSON.
    /// </summary>
    [HttpPost]
    [RequestSizeLimit(52_428_800)]
    [RequestFormLimits(MultipartBodyLengthLimit = 52_428_800)]
    public virtual async Task<IActionResult> Import(string entity, IFormFile? file)
    {
        if (string.IsNullOrWhiteSpace(entity))
            return Json(new ExcelImportReport { Success = false, Message = "بخش مقصد برای بارگذاری اکسل مشخص نشده است." });

        var info = _excelService.GetEntityInfo(entity);
        if (info == null)
            return Json(new ExcelImportReport { EntityKey = entity, Success = false, Message = $"بخش «{entity}» پشتیبانی نمی‌شود." });

        if (!await _excelService.AuthorizeEntityAsync(entity))
        {
            return Json(new ExcelImportReport
            {
                EntityKey = info.Key,
                EntityTitle = info.Title,
                Success = false,
                Message = "شما مجوز دسترسی به این بخش را ندارید."
            });
        }

        var (excelStream, prepError) = await PrepareUploadedExcelStreamAsync(file);
        if (excelStream == null)
        {
            return Json(new ExcelImportReport
            {
                EntityKey = info.Key,
                EntityTitle = info.Title,
                Success = false,
                Message = prepError ?? "لطفاً یک فایل اکسل معتبر (.xlsx یا .csv) انتخاب کنید."
            });
        }

        try
        {
            await using (excelStream)
            {
                var report = await _excelService.ImportEntityAsync(entity, excelStream);
                return Json(report);
            }
        }
        catch (Exception ex)
        {
            return Json(new ExcelImportReport
            {
                EntityKey = info.Key,
                EntityTitle = info.Title,
                Success = false,
                Message = $"خطا در خواندن فایل اکسل: {ex.InnerException?.Message ?? ex.Message}"
            });
        }
    }

    /// <summary>
    /// Exports any visible/report Admin table (computed reports, widgets, payment methods, etc.)
    /// into a styled Persian RTL Vazirmatn .xlsx workbook.
    /// </summary>
    [HttpPost]
    public virtual async Task<IActionResult> ExportClientTable([FromBody] ClientTableExportRequest? request)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.AccessAdminPanel))
            return Forbid();

        request ??= new ClientTableExportRequest();
        var bytes = _excelService.ExportClientTable(request);
        var baseName = string.IsNullOrWhiteSpace(request.FileName) ? "report" : Path.GetFileNameWithoutExtension(request.FileName);
        var safeBase = new string(baseName.Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-').ToArray());
        if (string.IsNullOrWhiteSpace(safeBase)) safeBase = "report";
        return File(bytes, MimeTypes.TextXlsx, $"{safeBase}.xlsx");
    }
}
