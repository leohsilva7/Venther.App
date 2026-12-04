using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Venther.App.Helpers;
using Venther.App.Models;
using Venther.App.Services.Interfaces;

namespace Venther.App.ViewModels;

public partial class AlertDetailViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IDialogService _dialogService;
    private AlertItem? _alert;

    [ObservableProperty] private string alertTitle = "Detalhes do Alerta";
    [ObservableProperty] private string severityText = "Crítico";
    [ObservableProperty] private string deviceInfo = string.Empty;
    [ObservableProperty] private string occurrenceText = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private string recommendedAction = string.Empty;
    [ObservableProperty] private bool canAcknowledge = true;

    public AlertDetailViewModel(IDialogService dialogService)
    {
        _dialogService = dialogService;
        Title = "Detalhes do Alerta";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Alert", out var obj) && obj is AlertItem item)
        {
            _alert = item;
            var catalog = AlertCatalog.Resolve(string.IsNullOrWhiteSpace(item.RawCode) ? item.Title : item.RawCode);

            AlertTitle = string.IsNullOrWhiteSpace(item.Title) ? catalog.Title : item.Title;
            Description = string.IsNullOrWhiteSpace(item.Description) ? catalog.Description : item.Description;
            RecommendedAction = string.IsNullOrWhiteSpace(item.RecommendedAction) ? catalog.RecommendedAction : item.RecommendedAction;
            DeviceInfo = string.IsNullOrWhiteSpace(item.DeviceInfo) ? item.BoardId.ToString() : item.DeviceInfo;

            SeverityText = item.IsResolved
                ? "Resolvido"
                : item.Severity == AlertSeverity.Critical ? "Crítico" : "Aviso";

            var countLabel = item.OccurrenceCount > 1 ? $"{item.OccurrenceCount}x ocorrências • " : string.Empty;
            OccurrenceText = $"{countLabel}Última em {item.Date:dd/MM/yyyy HH:mm}";
            CanAcknowledge = !item.IsResolved;
        }
    }

    [RelayCommand]
    private async Task AcknowledgeAsync()
    {
        if (_alert == null) return;
        _alert.IsResolved = true;
        CanAcknowledge = false;
        SeverityText = "Resolvido";
        await _dialogService.ShowAlertAsync("Alerta Reconhecido", "O alerta foi marcado como reconhecido nesta sessão.", "OK", DialogType.Success);
    }

    [RelayCommand]
    private async Task ViewDeviceAsync()
    {
        if (_alert == null || _alert.BoardId == Guid.Empty)
            return;

        await Shell.Current.GoToAsync(Routes.DeviceDetail, new Dictionary<string, object>
        {
            ["DeviceId"] = _alert.BoardId.ToString()
        });
    }

    [RelayCommand]
    private Task BackAsync() => Shell.Current.GoToAsync("..");
}
