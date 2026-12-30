using System.Windows;
using TankMonitor.Data;
using TankMonitor.ViewModels;

namespace TankMonitor.Views;

public partial class DeliveriesView : System.Windows.Controls.UserControl
{
    public DeliveriesView()
    {
        InitializeComponent();
        IsVisibleChanged += (_, e) =>
        {
            if ((bool)e.NewValue && DataContext is DeliveriesViewModel vm)
                vm.RefreshCommand.Execute(null);
        };
    }

    private void EditableCell_LostFocus(object sender, RoutedEventArgs e)
    {
        if (DataContext is DeliveriesViewModel vm && sender is FrameworkElement { DataContext: DeliveryRow row })
            vm.SaveRow(row);
    }
}
