using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using Microsoft.Win32;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TankMonitor.Core;

namespace TankMonitor.Views;

/// <summary>Builds RTL Persian print previews and exports crisp offline PDFs using QuestPDF.</summary>
public static class ReportPrinter
{
    private static readonly object FontLock = new();
    private static bool _pdfInitialized;
    private static string _pdfFontFamily = "Tahoma";

    private static void EnsurePdfInitialized()
    {
        if (_pdfInitialized) return;
        lock (FontLock)
        {
            if (_pdfInitialized) return;
            QuestPDF.Settings.License = LicenseType.Community;

            bool loaded = false;
            string[] fontFiles =
            [
                "DastkhatFaNum-Regular.ttf",
                "DastkhatFaNum-Medium.ttf",
                "DastkhatFaNum-SemiBold.ttf",
                "DastkhatFaNum-Bold.ttf",
            ];

            foreach (var name in fontFiles)
            {
                try
                {
                    if (Application.Current != null)
                    {
                        var res = Application.GetResourceStream(new Uri($"pack://application:,,,/Assets/Fonts/{name}"));
                        if (res != null)
                        {
                            using var s = res.Stream;
                            FontManager.RegisterFont(s);
                            loaded = true;
                            continue;
                        }
                    }

                    var diskPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts", name);
                    if (File.Exists(diskPath))
                    {
                        using var fs = File.OpenRead(diskPath);
                        FontManager.RegisterFont(fs);
                        loaded = true;
                    }
                }
                catch
                {
                    // Fallback to system font if a weight fails to register
                }
            }

            if (loaded) _pdfFontFamily = "Dastkhat FaNum";
            _pdfInitialized = true;
        }
    }

    /// <summary>Opens the interactive Print Preview window (with Print and Save PDF buttons).</summary>
    public static void Print(string title, string subtitle, string[] headers, IEnumerable<string[]> rows)
    {
        var list = rows.ToList();
        var win = new ReportPreviewWindow(title, subtitle, headers, list);
        if (Application.Current?.MainWindow is { IsVisible: true } owner)
            win.Owner = owner;
        win.ShowDialog();
    }

    /// <summary>Prompts for a file path and writes a direct RTL Persian PDF file.</summary>
    public static void ExportPdf(string title, string subtitle, string[] headers, IEnumerable<string[]> rows, Window? owner = null)
    {
        var list = rows.ToList();
        var safeTitle = string.Concat(title.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
        var stamp = Shamsi.Date(DateTime.Now).Replace('/', '-');
        var dlg = new SaveFileDialog
        {
            Filter = "PDF Document (*.pdf)|*.pdf",
            DefaultExt = ".pdf",
            FileName = $"{safeTitle}_{stamp}.pdf",
        };
        if (dlg.ShowDialog(owner ?? Application.Current?.MainWindow) != true) return;

        try
        {
            SavePdfToFile(dlg.FileName, title, subtitle, headers, list);
            var open = MessageBox.Show(
                $"فایل PDF با موفقیت ذخیره شد:\n{dlg.FileName}\n\nآیا مایل به باز کردن فایل هستید؟",
                "خروجی PDF",
                MessageBoxButton.YesNo, MessageBoxImage.Information,
                MessageBoxResult.Yes, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            if (open == MessageBoxResult.Yes)
            {
                Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطا در ساخت فایل PDF:\n{ex.Message}", "خروجی PDF",
                MessageBoxButton.OK, MessageBoxImage.Error,
                MessageBoxResult.OK, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }

    /// <summary>Writes a formatted A4 Landscape RTL Persian PDF directly to <paramref name="filePath"/>.</summary>
    public static void SavePdfToFile(string filePath, string title, string subtitle, string[] headers, IReadOnlyList<string[]> rows)
    {
        EnsurePdfInitialized();
        var now = DateTime.Now;
        var printDate = $"زمان چاپ: {Shamsi.DayName(now)} {Shamsi.DateTime(now)}";

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.PageColor(QuestPDF.Helpers.Colors.White);
                page.DefaultTextStyle(x => x.FontFamily(_pdfFontFamily).FontSize(10).FontColor("#0F172A"));
                page.ContentFromRightToLeft();

                page.Header().PaddingBottom(12).Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text(title).FontSize(17).Bold().FontColor("#0F172A");
                            c.Item().PaddingTop(2).Text(subtitle).FontSize(10).FontColor("#475569");
                        });
                        row.AutoItem().AlignBottom().Text(printDate).FontSize(9).FontColor("#64748B");
                    });
                    col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#CBD5E1");
                });

                page.Content().Column(col =>
                {
                    if (rows.Count == 0)
                    {
                        col.Item().PaddingTop(20).AlignCenter()
                            .Text("داده‌ای برای این بازه زمانی وجود ندارد.").FontSize(12).FontColor("#64748B");
                        return;
                    }

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (var _ in headers)
                                columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            foreach (var h in headers)
                            {
                                header.Cell()
                                    .Background("#EEF2F6")
                                    .Border(0.5f).BorderColor("#CBD5E1")
                                    .PaddingVertical(6).PaddingHorizontal(4)
                                    .AlignCenter()
                                    .Text(h).FontSize(9.5f).SemiBold().FontColor("#1E293B");
                            }
                        });

                        for (int i = 0; i < rows.Count; i++)
                        {
                            var bg = i % 2 == 0 ? "#FFFFFF" : "#F8FAFC";
                            var cells = rows[i];
                            for (int c = 0; c < headers.Length; c++)
                            {
                                var val = c < cells.Length ? cells[c] : "";
                                table.Cell()
                                    .Background(bg)
                                    .Border(0.5f).BorderColor("#E2E8F0")
                                    .PaddingVertical(5).PaddingHorizontal(4)
                                    .AlignCenter()
                                    .Text(val).FontSize(9);
                            }
                        }
                    });
                });

                page.Footer().PaddingTop(8).AlignCenter().Text(text =>
                {
                    text.DefaultTextStyle(x => x.FontSize(9).FontColor("#64748B"));
                    text.Span("صفحه ");
                    text.CurrentPageNumber();
                    text.Span(" از ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf(filePath);
    }

    internal static FlowDocument BuildFlowDocument(string title, string subtitle, string[] headers, IReadOnlyList<string[]> rows, double pageWidth, double pageHeight)
    {
        const double padding = 36;
        double contentWidth = Math.Max(300, pageWidth - padding * 2);

        var font = Application.Current?.TryFindResource("AppFont") as FontFamily ?? new FontFamily("Tahoma");
        var doc = new FlowDocument
        {
            FlowDirection = FlowDirection.RightToLeft,
            FontFamily = font,
            FontSize = 11.5,
            PagePadding = new Thickness(padding),
            PageWidth = pageWidth,
            PageHeight = pageHeight,
            ColumnWidth = contentWidth,
            Background = Brushes.White,
            Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0x0F, 0x17, 0x2A)),
        };

        doc.Blocks.Add(new Paragraph(new Bold(new Run(title))) { FontSize = 19, Margin = new Thickness(0, 0, 0, 4) });
        var now = DateTime.Now;
        doc.Blocks.Add(new Paragraph(new Run($"{subtitle}  •  چاپ: {Shamsi.DayName(now)} {Shamsi.DateTime(now)}"))
        {
            Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0x64, 0x74, 0x8B)),
            FontSize = 11,
            Margin = new Thickness(0, 0, 0, 14),
        });

        var table = new Table
        {
            CellSpacing = 0,
            BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xCB, 0xD5, 0xE1)),
            BorderThickness = new Thickness(0.75),
        };
        double colW = contentWidth / Math.Max(1, headers.Length);
        foreach (var _ in headers)
            table.Columns.Add(new TableColumn { Width = new GridLength(colW) });

        var group = new TableRowGroup();
        group.Rows.Add(BuildRow(headers, true, false));
        for (int i = 0; i < rows.Count; i++)
            group.Rows.Add(BuildRow(rows[i], false, i % 2 == 1));
        table.RowGroups.Add(group);
        doc.Blocks.Add(table);

        if (rows.Count == 0)
        {
            doc.Blocks.Add(new Paragraph(new Run("داده‌ای برای این بازه زمانی وجود ندارد."))
            {
                Foreground = Brushes.DimGray,
                Margin = new Thickness(0, 14, 0, 0),
                TextAlignment = TextAlignment.Center,
            });
        }

        return doc;
    }

    private static TableRow BuildRow(string[] cells, bool header, bool alt)
    {
        var row = new TableRow();
        if (header) row.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xEE, 0xF2, 0xF6));
        else if (alt) row.Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xF8, 0xFA, 0xFC));

        foreach (var c in cells)
        {
            Inline text = header ? new Bold(new Run(c)) : new Run(c);
            row.Cells.Add(new TableCell(new Paragraph(text)
            {
                Margin = new Thickness(4, 4, 4, 4),
                TextAlignment = TextAlignment.Center,
            })
            {
                BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0xE2, 0xE8, 0xF0)),
                BorderThickness = new Thickness(0.5),
            });
        }
        return row;
    }
}
