using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace TankMonitor.Views;

public partial class ReportPreviewWindow : Window
{
    private readonly string _title;
    private readonly string _subtitle;
    private readonly string[] _headers;
    private readonly List<string[]> _rows;

    public ReportPreviewWindow(string title, string subtitle, string[] headers, List<string[]> rows)
    {
        InitializeComponent();
        _title = title;
        _subtitle = subtitle;
        _headers = headers;
        _rows = rows;
        Title = $"پیش‌نمایش — {title}";
        TitleText.Text = title;
        Viewer.Document = ReportPrinter.BuildFlowDocument(title, subtitle, headers, rows, 1122, 793);
    }

    private void SavePdf_Click(object sender, RoutedEventArgs e) =>
        ReportPrinter.ExportPdf(_title, _subtitle, _headers, _rows, this);

    private void Print_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dlg = new PrintDialog();
            try { dlg.PrintTicket.PageOrientation = PageOrientation.Landscape; }
            catch { /* printer driver may not support setting orientation programmatically */ }

            if (dlg.ShowDialog() != true) return;

            double w = dlg.PrintableAreaWidth > 0 ? dlg.PrintableAreaWidth : 1122;
            double h = dlg.PrintableAreaHeight > 0 ? dlg.PrintableAreaHeight : 793;
            var printDoc = ReportPrinter.BuildFlowDocument(_title, _subtitle, _headers, _rows, w, h);
            dlg.PrintDocument(((IDocumentPaginatorSource)printDoc).DocumentPaginator, _title);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"خطا در چاپ گزارش:\n{ex.Message}", "چاپ گزارش",
                MessageBoxButton.OK, MessageBoxImage.Error,
                MessageBoxResult.OK, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
