using System.ComponentModel;
using Venther.App.Helpers;
using Venther.App.ViewModels;

namespace Venther.App.Views.Devices;

public partial class DeviceDetailPage : ContentPage
{
    private readonly DeviceDetailViewModel _vm;
    private readonly TrendChartDrawable _drawable = new();

    public DeviceDetailPage(DeviceDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        TrendChart.Drawable = _drawable;
        _vm.PropertyChanged += OnVmPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await _vm.LoadCommand.ExecuteAsync(null);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DEVICE_DETAIL_APPEARING_ERROR] {ex.GetType().Name}: {ex.Message}");
        }
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        try
        {
            await _vm.CleanupAsync();
        }
        catch
        {
            // ignore cleanup errors on page teardown
        }
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DeviceDetailViewModel.TrendValues))
        {
            _drawable.Values = _vm.TrendValues;
            TrendChart.Invalidate();
        }
    }
}