using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using TankMonitor.Core;

namespace TankMonitor.Views;

public sealed record ChartPoint(DateTime Time, double Value);

public partial class TankChartControl : UserControl
{
    public static readonly DependencyProperty PointsProperty =
        DependencyProperty.Register(nameof(Points), typeof(IReadOnlyList<ChartPoint>), typeof(TankChartControl),
            new PropertyMetadata(null, OnChartChanged));

    public static readonly DependencyProperty StrokeBrushProperty =
        DependencyProperty.Register(nameof(StrokeBrush), typeof(Brush), typeof(TankChartControl),
            new PropertyMetadata(new SolidColorBrush(Color.FromRgb(0x25, 0x63, 0xEB)), OnChartChanged));

    public static readonly DependencyProperty UnitProperty =
        DependencyProperty.Register(nameof(Unit), typeof(string), typeof(TankChartControl),
            new PropertyMetadata("لیتر", OnChartChanged));

    public IReadOnlyList<ChartPoint>? Points
    {
        get => (IReadOnlyList<ChartPoint>?)GetValue(PointsProperty);
        set => SetValue(PointsProperty, value);
    }

    public Brush StrokeBrush
    {
        get => (Brush)GetValue(StrokeBrushProperty);
        set => SetValue(StrokeBrushProperty, value);
    }

    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    private readonly List<(double X, double Y, ChartPoint Data)> _plotted = [];
    private Line? _hoverLine;
    private Ellipse? _hoverDot;

    public TankChartControl() => InitializeComponent();

    private static void OnChartChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((TankChartControl)d).Redraw();

    private void Chart_SizeChanged(object sender, SizeChangedEventArgs e) => Redraw();

    private void Redraw()
    {
        ChartCanvas.Children.Clear();
        _plotted.Clear();
        HoverTip.Visibility = Visibility.Collapsed;

        double w = ActualWidth;
        double h = ActualHeight;
        if (w < 80 || h < 80) return;

        var pts = Points;
        if (pts == null || pts.Count == 0)
        {
            EmptyText.Visibility = Visibility.Visible;
            return;
        }
        EmptyText.Visibility = Visibility.Collapsed;

        const double padLeft = 68, padRight = 24, padTop = 20, padBottom = 42;
        double plotW = Math.Max(10, w - padLeft - padRight);
        double plotH = Math.Max(10, h - padTop - padBottom);

        double minVal = pts.Min(p => p.Value);
        double maxVal = pts.Max(p => p.Value);
        if (Math.Abs(maxVal - minVal) < 0.001)
        {
            minVal = Math.Max(0, minVal - 10);
            maxVal = maxVal + 10;
        }
        else
        {
            double span = maxVal - minVal;
            minVal = Math.Max(0, minVal - span * 0.08);
            maxVal += span * 0.08;
        }

        long tMin = pts[0].Time.Ticks;
        long tMax = pts[^1].Time.Ticks;
        if (tMax <= tMin) tMax = tMin + TimeSpan.FromMinutes(1).Ticks;

        var font = TryFindResource("AppFont") as FontFamily ?? new FontFamily("Tahoma");
        var gridBrush = new SolidColorBrush(Color.FromRgb(0xE2, 0xE8, 0xF0));
        var labelBrush = new SolidColorBrush(Color.FromRgb(0x64, 0x74, 0x8B));

        // Horizontal gridlines & Y labels
        const int yTicks = 5;
        for (int i = 0; i <= yTicks; i++)
        {
            double frac = (double)i / yTicks;
            double y = padTop + plotH * (1 - frac);
            double val = minVal + (maxVal - minVal) * frac;

            ChartCanvas.Children.Add(new Line
            {
                X1 = padLeft, Y1 = y, X2 = padLeft + plotW, Y2 = y,
                Stroke = gridBrush, StrokeThickness = 1,
                StrokeDashArray = i == 0 ? null : new DoubleCollection { 4, 4 },
            });

            var lbl = new TextBlock
            {
                Text = maxVal >= 100 ? val.ToString("N0") : val.ToString("N1"),
                FontFamily = font, FontSize = 11, Foreground = labelBrush,
                Width = padLeft - 10, TextAlignment = TextAlignment.Right,
            };
            Canvas.SetLeft(lbl, 0);
            Canvas.SetTop(lbl, y - 8);
            ChartCanvas.Children.Add(lbl);
        }

        // X axis time ticks
        int xTicks = Math.Clamp((int)(plotW / 130), 2, 7);
        for (int i = 0; i <= xTicks; i++)
        {
            double frac = (double)i / xTicks;
            double x = padLeft + plotW * frac;
            var t = new DateTime(tMin + (long)((tMax - tMin) * frac));
            bool multiDay = (pts[^1].Time - pts[0].Time).TotalHours > 30;
            var lbl = new TextBlock
            {
                Text = multiDay ? Shamsi.Date(t) : t.ToString("HH:mm"),
                FontFamily = font, FontSize = 11, Foreground = labelBrush,
            };
            Canvas.SetLeft(lbl, Math.Clamp(x - 28, padLeft, w - 70));
            Canvas.SetTop(lbl, padTop + plotH + 10);
            ChartCanvas.Children.Add(lbl);
        }

        // Build polyline & filled area polygon
        var linePoints = new PointCollection(pts.Count);
        var areaPoints = new PointCollection(pts.Count + 2);
        foreach (var p in pts)
        {
            double x = padLeft + (double)(p.Time.Ticks - tMin) / (tMax - tMin) * plotW;
            double y = padTop + plotH * (1 - (p.Value - minVal) / (maxVal - minVal));
            linePoints.Add(new Point(x, y));
            areaPoints.Add(new Point(x, y));
            _plotted.Add((x, y, p));
        }
        areaPoints.Add(new Point(_plotted[^1].X, padTop + plotH));
        areaPoints.Add(new Point(_plotted[0].X, padTop + plotH));

        var strokeColor = (StrokeBrush as SolidColorBrush)?.Color ?? Color.FromRgb(0x25, 0x63, 0xEB);
        var areaFill = new LinearGradientBrush(
            Color.FromArgb(65, strokeColor.R, strokeColor.G, strokeColor.B),
            Color.FromArgb(4, strokeColor.R, strokeColor.G, strokeColor.B),
            90);

        ChartCanvas.Children.Add(new Polygon { Points = areaPoints, Fill = areaFill });
        ChartCanvas.Children.Add(new Polyline
        {
            Points = linePoints,
            Stroke = StrokeBrush,
            StrokeThickness = 2.5,
            StrokeLineJoin = PenLineJoin.Round,
        });

        // Subtle dots when point count is small
        if (_plotted.Count <= 60)
        {
            foreach (var (x, y, _) in _plotted)
            {
                var dot = new Ellipse
                {
                    Width = 6, Height = 6, Fill = Brushes.White,
                    Stroke = StrokeBrush, StrokeThickness = 2,
                };
                Canvas.SetLeft(dot, x - 3);
                Canvas.SetTop(dot, y - 3);
                ChartCanvas.Children.Add(dot);
            }
        }

        // Hover crosshair elements
        _hoverLine = new Line
        {
            Y1 = padTop, Y2 = padTop + plotH,
            Stroke = new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8)),
            StrokeThickness = 1, StrokeDashArray = new DoubleCollection { 3, 3 },
            Visibility = Visibility.Collapsed,
        };
        _hoverDot = new Ellipse
        {
            Width = 10, Height = 10, Fill = StrokeBrush,
            Stroke = Brushes.White, StrokeThickness = 2,
            Visibility = Visibility.Collapsed,
        };
        ChartCanvas.Children.Add(_hoverLine);
        ChartCanvas.Children.Add(_hoverDot);
    }

    private void Root_MouseMove(object sender, MouseEventArgs e)
    {
        if (_plotted.Count == 0 || _hoverLine == null || _hoverDot == null) return;
        var pos = e.GetPosition(ChartCanvas);

        // Find nearest point by X
        var nearest = _plotted[0];
        double bestDist = Math.Abs(pos.X - nearest.X);
        foreach (var item in _plotted)
        {
            double d = Math.Abs(pos.X - item.X);
            if (d < bestDist) { bestDist = d; nearest = item; }
        }

        _hoverLine.X1 = _hoverLine.X2 = nearest.X;
        _hoverLine.Visibility = Visibility.Visible;
        Canvas.SetLeft(_hoverDot, nearest.X - 5);
        Canvas.SetTop(_hoverDot, nearest.Y - 5);
        _hoverDot.Visibility = Visibility.Visible;

        TipTime.Text = $"{Shamsi.DateTime(nearest.Data.Time)}";
        TipValue.Text = $"{(nearest.Data.Value >= 100 ? nearest.Data.Value.ToString("N0") : nearest.Data.Value.ToString("N1"))} {Unit}";

        HoverTip.Visibility = Visibility.Visible;
        double tipX = nearest.X + 14;
        if (tipX + 150 > ActualWidth) tipX = Math.Max(8, nearest.X - 155);
        double tipY = Math.Clamp(nearest.Y - 26, 8, Math.Max(8, ActualHeight - 60));
        HoverTip.Margin = new Thickness(tipX, tipY, 0, 0);
    }

    private void Root_MouseLeave(object sender, MouseEventArgs e)
    {
        if (_hoverLine != null) _hoverLine.Visibility = Visibility.Collapsed;
        if (_hoverDot != null) _hoverDot.Visibility = Visibility.Collapsed;
        HoverTip.Visibility = Visibility.Collapsed;
    }
}
