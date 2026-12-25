using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace Application.ExportImport.Help;

/// <summary>
/// Central helper for Persian RTL Excel styling (Vazirmatn font, clean headers, 3-digit numbers,
/// deterministic Linux-safe column widths) and tolerant Persian/English cell parsing.
/// </summary>
public static class ExcelStyleHelper
{
    public const string DefaultFontName = "Vazirmatn";

    private static readonly Color HeaderBg = Color.FromArgb(30, 41, 59);       // Slate-800
    private static readonly Color HeaderAccent = Color.FromArgb(245, 115, 19); // DaiTech Orange
    private static readonly Color ZebraBg = Color.FromArgb(248, 250, 252);   // Slate-50
    private static readonly Color BorderColor = Color.FromArgb(226, 232, 240); // Slate-200
    private static readonly Color BodyText = Color.FromArgb(15, 23, 42);     // Slate-900

    private static readonly Regex IdColumnRegex = new(
        @"(^id$|productid|parentgroupedproductid|vendorid|warehouseid|guarantyid|orderid|customerid|categoryid|manufacturerid|storeid|languageid|downloadid|pictureid|templateid|sku|gtin|postal|zip|phone|mobile|national|code|شماره|شناسه|کد)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// Applies right-to-left Persian layout, Vazirmatn font, DaiTech header styling,
    /// zebra rows, clean borders, 3-digit numeric formatting, and deterministic column widths.
    /// Safe on headless Linux Docker containers (does not rely on GDI+/libgdiplus AutoFitColumns).
    /// </summary>
    public static void ApplyPersianVazirmatnStyle(ExcelWorksheet worksheet, bool hasHeader = true)
    {
        if (worksheet == null)
            return;

        worksheet.View.RightToLeft = true;
        worksheet.Cells.Style.Font.Name = DefaultFontName;
        worksheet.Cells.Style.Font.Size = 10;

        if (worksheet.Dimension == null)
            return;

        var startRow = worksheet.Dimension.Start.Row;
        var endRow = worksheet.Dimension.End.Row;
        var startCol = worksheet.Dimension.Start.Column;
        var endCol = worksheet.Dimension.End.Column;

        var allRange = worksheet.Cells[startRow, startCol, endRow, endCol];
        allRange.Style.Font.Name = DefaultFontName;
        allRange.Style.Font.Size = 10;
        allRange.Style.Font.Color.SetColor(BodyText);
        allRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        allRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

        // Subtle borders on all populated cells
        allRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
        allRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
        allRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        allRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        allRange.Style.Border.Top.Color.SetColor(BorderColor);
        allRange.Style.Border.Bottom.Color.SetColor(BorderColor);
        allRange.Style.Border.Left.Color.SetColor(BorderColor);
        allRange.Style.Border.Right.Color.SetColor(BorderColor);

        if (hasHeader)
        {
            var headerRange = worksheet.Cells[startRow, startCol, startRow, endCol];
            headerRange.Style.Font.Name = DefaultFontName;
            headerRange.Style.Font.Size = 11;
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Font.Color.SetColor(Color.White);
            headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
            headerRange.Style.Fill.BackgroundColor.SetColor(HeaderBg);
            headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            headerRange.Style.Border.Bottom.Style = ExcelBorderStyle.Medium;
            headerRange.Style.Border.Bottom.Color.SetColor(HeaderAccent);
            worksheet.Row(startRow).Height = 28;

            if (endRow >= startRow)
                worksheet.Cells[startRow, startCol, endRow, endCol].AutoFilter = true;

            try
            {
                worksheet.View.FreezePanes(startRow + 1, 1);
            }
            catch
            {
                // Ignore if already frozen
            }
        }

        var dataStartRow = hasHeader ? startRow + 1 : startRow;

        // Pre-identify ID/code columns so they don't get comma thousands separators
        var isIdCol = new bool[endCol + 1];
        if (hasHeader)
        {
            for (var c = startCol; c <= endCol; c++)
            {
                var headerText = Convert.ToString(worksheet.Cells[startRow, c].Value) ?? string.Empty;
                isIdCol[c] = IdColumnRegex.IsMatch(headerText);
            }
        }

        // Format data rows (zebra fill, 3-digit numbers, Persian booleans)
        for (var r = dataStartRow; r <= endRow; r++)
        {
            worksheet.Row(r).Height = 22;
            var isEvenDataRow = (r - dataStartRow) % 2 == 1;
            if (isEvenDataRow)
            {
                var rowRange = worksheet.Cells[r, startCol, r, endCol];
                rowRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                rowRange.Style.Fill.BackgroundColor.SetColor(ZebraBg);
            }

            for (var c = startCol; c <= endCol; c++)
            {
                var cell = worksheet.Cells[r, c];
                var val = cell.Value;
                if (val == null)
                    continue;

                if (val is bool b)
                {
                    cell.Value = b ? "بله" : "خیر";
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }
                else if (val is decimal or double or float)
                {
                    if (!isIdCol[c])
                    {
                        var d = Convert.ToDecimal(val, CultureInfo.InvariantCulture);
                        cell.Style.Numberformat.Format = d % 1m == 0m ? "#,##0" : "#,##0.####";
                    }
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }
                else if (val is int or long or short)
                {
                    if (!isIdCol[c])
                        cell.Style.Numberformat.Format = "#,##0";
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }
                else if (val is DateTime dt)
                {
                    cell.Value = FormatJalaliDateTime(dt);
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }
            }
        }

        // Deterministic column widths (safe without GDI+ fonts on Linux)
        for (var c = startCol; c <= endCol; c++)
        {
            var maxLen = 10;
            var sampleLimit = Math.Min(endRow, startRow + 250);
            for (var r = startRow; r <= sampleLimit; r++)
            {
                var txt = Convert.ToString(worksheet.Cells[r, c].Value) ?? string.Empty;
                if (txt.Length == 0)
                    continue;
                var firstLine = txt.Split('\n')[0];
                var effectiveLen = firstLine.Length;
                if (effectiveLen > maxLen)
                    maxLen = effectiveLen;
            }

            var width = Math.Clamp(maxLen * 1.25 + 4, 14, 46);
            worksheet.Column(c).Width = width;
        }
    }

    public static string FormatJalaliDateTime(DateTime dt)
    {
        if (dt == default || dt.Year < 1900)
            return string.Empty;

        try
        {
            var local = dt.Kind == DateTimeKind.Utc ? dt.AddHours(3.5) : dt;
            var pc = new PersianCalendar();
            var datePart = $"{pc.GetYear(local):0000}/{pc.GetMonth(local):00}/{pc.GetDayOfMonth(local):00}";
            if (local.Hour == 0 && local.Minute == 0 && local.Second == 0)
                return datePart;
            return $"{datePart} {local:HH:mm}";
        }
        catch
        {
            return dt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        }
    }

    public static string NormalizePersianText(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return input
            .Replace('\u064A', '\u06CC') // Arabic Yeh -> Persian Yeh
            .Replace('\u0643', '\u06A9') // Arabic Kaf -> Persian Kaf
            .Replace('\u06C0', '\u0647') // Heh with Yeh above -> Heh
            .Trim();
    }

    public static string NormalizeHeaderKey(string? header)
    {
        if (string.IsNullOrWhiteSpace(header))
            return string.Empty;

        var s = NormalizePersianText(ToEnglishDigits(header)).ToLowerInvariant();
        // Remove parenthetical unit/hint suffixes like "(ریال)" or "(SKU)" when generating secondary keys
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s)
        {
            if (char.IsLetterOrDigit(ch))
                sb.Append(ch);
        }
        return sb.ToString();
    }

    public static string StripParenthetical(string? header)
    {
        if (string.IsNullOrWhiteSpace(header))
            return string.Empty;

        return Regex.Replace(header, @"\s*\([^)]*\)\s*", " ").Trim();
    }

    public static string ToEnglishDigits(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var sb = new StringBuilder(input.Length);
        foreach (var ch in input)
        {
            if (ch >= '\u06F0' && ch <= '\u06F9')
                sb.Append((char)('0' + (ch - '\u06F0')));
            else if (ch >= '\u0660' && ch <= '\u0669')
                sb.Append((char)('0' + (ch - '\u0660')));
            else if (ch == '\u066B')
                sb.Append('.');
            else if (ch == '\u066C')
                sb.Append(',');
            else
                sb.Append(ch);
        }
        return sb.ToString();
    }

    public static bool IsCellBlank(object? raw)
    {
        if (raw == null)
            return true;
        return string.IsNullOrWhiteSpace(Convert.ToString(raw, CultureInfo.InvariantCulture));
    }

    public static bool TryParseDecimal(object? raw, out decimal value)
    {
        value = 0m;
        if (raw == null)
            return false;
        if (raw is decimal d) { value = d; return true; }
        if (raw is double db) { value = Convert.ToDecimal(db); return true; }
        if (raw is float f) { value = Convert.ToDecimal(f); return true; }
        if (raw is int i) { value = i; return true; }
        if (raw is long l) { value = l; return true; }

        var s = ToEnglishDigits(Convert.ToString(raw, CultureInfo.InvariantCulture))
            .Replace("ریال", "", StringComparison.OrdinalIgnoreCase)
            .Replace("تومان", "", StringComparison.OrdinalIgnoreCase)
            .Replace(",", "")
            .Replace(" ", "")
            .Trim();
        if (string.IsNullOrEmpty(s))
            return false;

        return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
    }

    public static bool TryParseInt(object? raw, out int value)
    {
        value = 0;
        if (!TryParseDecimal(raw, out var dec))
            return false;
        if (dec < int.MinValue || dec > int.MaxValue || dec % 1m != 0m)
            return false;
        value = (int)dec;
        return true;
    }

    public static bool TryParseBool(object? raw, out bool value)
    {
        value = false;
        if (raw == null)
            return false;
        if (raw is bool b) { value = b; return true; }

        var s = NormalizePersianText(ToEnglishDigits(Convert.ToString(raw, CultureInfo.InvariantCulture))).ToLowerInvariant();
        switch (s)
        {
            case "true":
            case "1":
            case "yes":
            case "y":
            case "بله":
            case "بلی":
            case "آری":
            case "فعال":
            case "دارد":
            case "صحیح":
            case "تایید":
            case "تایید شده":
            case "منتشر شده":
                value = true;
                return true;
            case "false":
            case "0":
            case "no":
            case "n":
            case "خیر":
            case "نه":
            case "غیرفعال":
            case "ندارد":
            case "غلط":
            case "منتشر نشده":
                value = false;
                return true;
            default:
                return false;
        }
    }

    public static bool TryParseDateTime(object? raw, out DateTime? value)
    {
        value = null;
        if (IsCellBlank(raw))
            return true;

        if (raw is DateTime dt)
        {
            value = dt;
            return true;
        }

        if (raw is double oa && oa > 20000 && oa < 80000)
        {
            try
            {
                value = DateTime.FromOADate(oa);
                return true;
            }
            catch
            {
                return false;
            }
        }

        var s = ToEnglishDigits(Convert.ToString(raw, CultureInfo.InvariantCulture)).Trim();
        // Jalali yyyy/MM/dd [HH:mm[:ss]]
        var jMatch = Regex.Match(s, @"^(13\d{2}|14\d{2})[/\-](\d{1,2})[/\-](\d{1,2})(?:\s+(\d{1,2}):(\d{1,2})(?::(\d{1,2}))?)?$");
        if (jMatch.Success)
        {
            try
            {
                var pc = new PersianCalendar();
                var y = int.Parse(jMatch.Groups[1].Value, CultureInfo.InvariantCulture);
                var m = int.Parse(jMatch.Groups[2].Value, CultureInfo.InvariantCulture);
                var d = int.Parse(jMatch.Groups[3].Value, CultureInfo.InvariantCulture);
                var hh = jMatch.Groups[4].Success ? int.Parse(jMatch.Groups[4].Value, CultureInfo.InvariantCulture) : 0;
                var mm = jMatch.Groups[5].Success ? int.Parse(jMatch.Groups[5].Value, CultureInfo.InvariantCulture) : 0;
                var ss = jMatch.Groups[6].Success ? int.Parse(jMatch.Groups[6].Value, CultureInfo.InvariantCulture) : 0;
                value = pc.ToDateTime(y, m, d, hh, mm, ss, 0).AddHours(-3.5);
                return true;
            }
            catch
            {
                return false;
            }
        }

        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
        {
            value = parsed;
            return true;
        }

        return false;
    }
}
