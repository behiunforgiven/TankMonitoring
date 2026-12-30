using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using ClosedXML.Excel;
using Microsoft.Win32;
using TankMonitor.Core;

namespace TankMonitor.Views;

/// <summary>Exports tabular reports directly to RTL Excel (.xlsx) or UTF-8 CSV.</summary>
public static class ReportExporter
{
    public static void ExportExcel(string title, string subtitle, string[] headers, IEnumerable<string[]> rows, Window? owner = null)
    {
        var list = rows.ToList();
        var safeTitle = string.Concat(title.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
        var stamp = Shamsi.Date(DateTime.Now).Replace('/', '-');
        var dlg = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV File (*.csv)|*.csv",
            DefaultExt = ".xlsx",
            FileName = $"{safeTitle}_{stamp}.xlsx",
        };
        if (dlg.ShowDialog(owner ?? Application.Current?.MainWindow) != true) return;

        try
        {
            if (dlg.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                SaveCsvToFile(dlg.FileName, headers, list);
            else
                SaveExcelToFile(dlg.FileName, title, subtitle, headers, list);

            var open = MessageBox.Show(
                $"فایل گزارش با موفقیت ذخیره شد:\n{dlg.FileName}\n\nآیا مایل به باز کردن فایل هستید؟",
                "خروجی Excel / CSV",
                MessageBoxButton.YesNo, MessageBoxImage.Information,
                MessageBoxResult.Yes, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (open == MessageBoxResult.Yes)
                Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطا در ذخیره فایل:\n{ex.Message}", "خروجی Excel",
                MessageBoxButton.OK, MessageBoxImage.Error,
                MessageBoxResult.OK, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }

    public static void SaveExcelToFile(string filePath, string title, string subtitle, string[] headers, IReadOnlyList<string[]> rows)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("گزارش");
        ws.RightToLeft = true;

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, Math.Max(1, headers.Length)).Merge();

        var now = DateTime.Now;
        ws.Cell(2, 1).Value = $"{subtitle}  —  زمان خروجی: {Shamsi.DayName(now)} {Shamsi.DateTime(now)}";
        ws.Cell(2, 1).Style.Font.FontColor = XLColor.SlateGray;
        ws.Range(2, 1, 2, Math.Max(1, headers.Length)).Merge();

        int headerRow = 4;
        for (int c = 0; c < headers.Length; c++)
        {
            var cell = ws.Cell(headerRow, c + 1);
            cell.Value = headers[c];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#EEF2F6");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#CBD5E1");
        }

        for (int r = 0; r < rows.Count; r++)
        {
            int excelRow = headerRow + 1 + r;
            var cells = rows[r];
            for (int c = 0; c < headers.Length; c++)
            {
                var cell = ws.Cell(excelRow, c + 1);
                cell.Value = c < cells.Length ? cells[c] : "";
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                cell.Style.Border.OutsideBorderColor = XLColor.FromHtml("#E2E8F0");
                if (r % 2 == 1) cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");
            }
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
    }

    public static void SaveCsvToFile(string filePath, string[] headers, IReadOnlyList<string[]> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", headers.Select(EscapeCsv)));
        foreach (var r in rows)
            sb.AppendLine(string.Join(",", r.Select(EscapeCsv)));
        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string EscapeCsv(string? s)
    {
        s ??= "";
        return s.Contains(',') || s.Contains('"') || s.Contains('\n')
            ? $"\"{s.Replace("\"", "\"\"")}\""
            : s;
    }
}
