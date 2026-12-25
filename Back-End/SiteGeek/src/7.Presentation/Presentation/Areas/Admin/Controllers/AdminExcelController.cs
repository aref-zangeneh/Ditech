using Application.ExportImport;
using Application.Security;
using Framework.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    /// Imports/updates any writable Admin entity from an uploaded .xlsx file.
    /// Missing columns are cleanly skipped; returns a complete per-row ExcelImportReport JSON.
    /// </summary>
    [HttpPost]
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

        if (file == null || file.Length == 0)
        {
            return Json(new ExcelImportReport
            {
                EntityKey = info.Key,
                EntityTitle = info.Title,
                Success = false,
                Message = "لطفاً یک فایل اکسل معتبر (.xlsx) انتخاب کنید."
            });
        }

        var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        if (ext != ".xlsx")
        {
            return Json(new ExcelImportReport
            {
                EntityKey = info.Key,
                EntityTitle = info.Title,
                Success = false,
                Message = "فرمت فایل باید اکسل (.xlsx) باشد."
            });
        }

        try
        {
            await using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            ms.Position = 0;

            var report = await _excelService.ImportEntityAsync(entity, ms);
            return Json(report);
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
