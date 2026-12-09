using Venther.App.ViewModels;

namespace Venther.App.Views.Home;

public partial class CompanyDevicesPage : ContentPage
{
    private readonly CompanyDevicesViewModel _vm;

    public CompanyDevicesPage(CompanyDevicesViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await _vm.LoadAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[COMPANY_DEVICES_APPEARING_ERROR] {ex.GetType().Name}: {ex.Message}");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _vm.Cleanup();
    }
}
