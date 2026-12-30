using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using TankMonitor.Core;

namespace TankMonitor.Views;

/// <summary>Prints a simple RTL table. Choose "Microsoft Print to PDF" in the dialog to save a PDF.</summary>
public static class ReportPrinter
{
    public static void Print(string title, string subtitle, string[] headers, IEnumerable<string[]> rows)
    {
        var dlg = new PrintDialog();
        if (dlg.ShowDialog() != true) return;

        var doc = new FlowDocument
        {
            FlowDirection = FlowDirection.RightToLeft,
            FontFamily = (FontFamily)Application.Current.FindResource("AppFont"),
            FontSize = 12,
            PagePadding = new Thickness(40),
            PageWidth = dlg.PrintableAreaWidth,
            PageHeight = dlg.PrintableAreaHeight,
            ColumnWidth = double.PositiveInfinity,
        };
        doc.Blocks.Add(new Paragraph(new Bold(new Run(title))) { FontSize = 20, Margin = new Thickness(0) });
        var now = DateTime.Now;
        doc.Blocks.Add(new Paragraph(new Run($"{subtitle} — چاپ: {Shamsi.DayName(now)} {Shamsi.DateTime(now)}"))
            { Foreground = Brushes.DimGray });

        var table = new Table { CellSpacing = 0, BorderBrush = Brushes.Gray, BorderThickness = new Thickness(0.5) };
        foreach (var _ in headers) table.Columns.Add(new TableColumn());
        var group = new TableRowGroup();
        group.Rows.Add(Row(headers, true));
        int count = 0;
        foreach (var r in rows) { group.Rows.Add(Row(r, false)); count++; }
        table.RowGroups.Add(group);
        doc.Blocks.Add(table);
        if (count == 0) doc.Blocks.Add(new Paragraph(new Run("داده‌ای برای این بازه وجود ندارد.")));

        dlg.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, title);
    }

    private static TableRow Row(string[] cells, bool header)
    {
        var row = new TableRow();
        if (header) row.Background = new SolidColorBrush(Color.FromRgb(0xEE, 0xF1, 0xF5));
        foreach (var c in cells)
        {
            Inline text = header ? new Bold(new Run(c)) : new Run(c);
            row.Cells.Add(new TableCell(new Paragraph(text) { Margin = new Thickness(4, 2, 4, 2) })
            {
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(0.5),
            });
        }
        return row;
    }
}
