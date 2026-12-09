using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Venther.App.Helpers;
using Venther.App.Models;
using Venther.App.Services.Api.Dtos;
using Venther.App.Services.Interfaces;
using Device = Venther.App.Models.Device;

namespace Venther.App.ViewModels;

public partial class CompanyDevicesViewModel : BaseViewModel, IQueryAttributable
{
    private const int BatchSize = 15;
    private readonly IDeviceService _deviceService;
    private readonly IAlertService _alertService;
    private readonly ITelemetryHubService _telemetryHub;
    private readonly List<Device> _allDevices = new();
    private List<Device> _filteredSorted = new();
    private readonly HashSet<Guid> _criticalBoardIds = new();
    private CancellationTokenSource? _searchCts;
    private Guid _customerId;

    [ObservableProperty] private string searchText = string.Empty;
    [ObservableProperty] private string activeFilter = "Todos";
    [ObservableProperty] private bool isRefreshing;
    [ObservableProperty] private string allLabel = "Todos (0)";
    [ObservableProperty] private string criticalLabel = "Críticos (0)";
    [ObservableProperty] private string attentionLabel = "Atenção (0)";
    [ObservableProperty] private string normalLabel = "Normais (0)";
    [ObservableProperty] private string footerStatusText = "Mostrando 0 de 0 dispositivos";

    public ObservableCollection<Device> DisplayedDevices { get; } = new();

    public CompanyDevicesViewModel(
        IDeviceService deviceService,
        IAlertService alertService,
        ITelemetryHubService telemetryHub)
    {
        _deviceService = deviceService;
        _alertService = alertService;
        _telemetryHub = telemetryHub;
        Title = "Dispositivos";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("CustomerId", out var cid) && Guid.TryParse(cid?.ToString(), out var parsed))
        {
            _customerId = parsed;
        }
        if (query.TryGetValue("CompanyName", out var name) && name != null)
        {
            Title = name.ToString() ?? "Dispositivos";
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        _searchCts?.Cancel();
        _searchCts = new CancellationTokenSource();
        var token = _searchCts.Token;

        Task.Delay(250, token).ContinueWith(t =>
        {
            if (t.IsCompletedSuccessfully && !token.IsCancellationRequested)
            {
                MainThread.BeginInvokeOnMainThread(ApplyFilterAndResetPagination);
            }
        }, TaskScheduler.Default);
    }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            _telemetryHub.TelemetryUpdated -= OnTelemetryUpdated;
            _telemetryHub.FaultRaised -= OnFaultRaised;
            _telemetryHub.TelemetryUpdated += OnTelemetryUpdated;
            _telemetryHub.FaultRaised += OnFaultRaised;

            var result = await _deviceService.GetDevicesAsync(1, 100);
            IReadOnlyList<AlertItem>? alerts = null;
            try
            {
                var alertsRes = await _alertService.GetAlertsAsync(1, 100);
                alerts = alertsRes.Data?.Items;
            }
            catch
            {
                // Não bloqueia se falhar alertas
            }

            _criticalBoardIds.Clear();
            if (alerts != null)
            {
                foreach (var a in alerts.Where(x => !x.IsResolved))
                    _criticalBoardIds.Add(a.BoardId);
            }

            _allDevices.Clear();
            foreach (var d in result.Data.Items.Where(x => _customerId == Guid.Empty || x.CustomerId == _customerId))
            {
                if (Guid.TryParse(d.Id, out var g) && _criticalBoardIds.Contains(g))
                    d.Status = DeviceStatus.Critical;
                _allDevices.Add(d);
            }

            UpdateFilterCounts();
            ApplyFilterAndResetPagination();

            var ids = _allDevices
                .Select(d => Guid.TryParse(d.Id, out var g) ? g : Guid.Empty)
                .Where(g => g != Guid.Empty)
                .ToList();

            if (ids.Count > 0)
            {
                var snapshots = await _telemetryHub.SubscribeAsync(ids);
                foreach (var dto in snapshots)
                    ApplyTelemetry(dto);
            }
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }
    }

    public void Cleanup()
    {
        _telemetryHub.TelemetryUpdated -= OnTelemetryUpdated;
        _telemetryHub.FaultRaised -= OnFaultRaised;
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadAsync();
    }

    [RelayCommand]
    private void SelectFilter(string filter)
    {
        ActiveFilter = filter;
        ApplyFilterAndResetPagination();
    }

    [RelayCommand]
    private void LoadMore()
    {
        var currentCount = DisplayedDevices.Count;
        if (currentCount >= _filteredSorted.Count) return;

        foreach (var item in _filteredSorted.Skip(currentCount).Take(BatchSize))
            DisplayedDevices.Add(item);

        UpdateFooterStatus();
    }

    [RelayCommand]
    private Task DeviceTapped(Device? device)
    {
        if (device == null) return Task.CompletedTask;
        return Shell.Current.GoToAsync(Routes.DeviceDetail, new Dictionary<string, object>
        {
            ["DeviceId"] = device.Id
        });
    }

    [RelayCommand]
    private Task BackAsync() => Shell.Current.GoToAsync("..");

    private static int SeverityRank(DeviceStatus status) => status switch
    {
        DeviceStatus.Critical => 0,
        DeviceStatus.Attention => 1,
        DeviceStatus.Normal => 2,
        _ => 3
    };

    private static string NormalizeText(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        var formD = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);
        foreach (var ch in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
    }

    private void UpdateFilterCounts()
    {
        AllLabel = $"Todos ({_allDevices.Count})";
        CriticalLabel = $"Críticos ({_allDevices.Count(d => d.Status == DeviceStatus.Critical)})";
        AttentionLabel = $"Atenção ({_allDevices.Count(d => d.Status == DeviceStatus.Attention)})";
        NormalLabel = $"Normais ({_allDevices.Count(d => d.Status == DeviceStatus.Normal)})";
    }

    private void ApplyFilterAndResetPagination()
    {
        IEnumerable<Device> query = _allDevices;

        query = ActiveFilter switch
        {
            "Críticos" => query.Where(d => d.Status == DeviceStatus.Critical),
            "Atenção" => query.Where(d => d.Status == DeviceStatus.Attention),
            "Normais" => query.Where(d => d.Status == DeviceStatus.Normal),
            _ => query
        };

        var term = NormalizeText(SearchText);
        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(d =>
                NormalizeText(d.Name).Contains(term) ||
                NormalizeText(d.Location).Contains(term) ||
                NormalizeText(d.HardwareId).Contains(term));
        }

        _filteredSorted = query
            .OrderBy(d => SeverityRank(d.Status))
            .ThenBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        DisplayedDevices.Clear();
        foreach (var item in _filteredSorted.Take(BatchSize))
            DisplayedDevices.Add(item);

        UpdateFooterStatus();
    }

    private void UpdateFooterStatus()
    {
        FooterStatusText = $"Mostrando {DisplayedDevices.Count} de {_filteredSorted.Count} dispositivos";
    }

    private void OnTelemetryUpdated(BoardTelemetryDto dto)
    {
        MainThread.BeginInvokeOnMainThread(() => ApplyTelemetry(dto));
    }

    private void OnFaultRaised(FaultRaisedDto fault)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _criticalBoardIds.Add(fault.BoardId);
            var dev = _allDevices.FirstOrDefault(d => Guid.TryParse(d.Id, out var g) && g == fault.BoardId);
            if (dev == null) return;
            dev.Status = DeviceStatus.Critical;
            dev.LastReading = AlertCatalog.Resolve(fault.FailureCause).Title;
            UpdateFilterCounts();
        });
    }

    private void ApplyTelemetry(BoardTelemetryDto dto)
    {
        var dev = _allDevices.FirstOrDefault(d => Guid.TryParse(d.Id, out var g) && g == dto.BoardId);
        if (dev == null) return;

        if (dto.ActiveFault != null)
        {
            _criticalBoardIds.Add(dto.BoardId);
            dev.Status = DeviceStatus.Critical;
            dev.LastReading = AlertCatalog.Resolve(dto.ActiveFault.FailureCause).Title;
        }
        else if (_criticalBoardIds.Contains(dto.BoardId))
        {
            dev.Status = DeviceStatus.Critical;
        }
        else
        {
            dev.Status = dto.IsOnline ? DeviceStatus.Normal : DeviceStatus.Attention;
        }

        UpdateFilterCounts();
    }
}
