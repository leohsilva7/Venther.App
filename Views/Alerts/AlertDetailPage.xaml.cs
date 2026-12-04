using Venther.App.ViewModels;

namespace Venther.App.Views.Alerts;

public partial class AlertDetailPage : ContentPage
{
    public AlertDetailPage(AlertDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
