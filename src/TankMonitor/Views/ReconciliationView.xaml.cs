namespace TankMonitor.Views;

public partial class ReconciliationView : System.Windows.Controls.UserControl
{
    public ReconciliationView()
    {
        InitializeComponent();
        IsVisibleChanged += (_, e) =>
        {
            if ((bool)e.NewValue && DataContext is ViewModels.ReconciliationViewModel vm)
                vm.RefreshHistoryCommand.Execute(null);
        };
    }
}
