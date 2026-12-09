using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Venther.App.Models;

public partial class CompanyGroup : ObservableObject
{
    public Guid CustomerId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public List<Device> Devices { get; set; } = new();

    [ObservableProperty] private int totalCount;
    [ObservableProperty] private int normalCount;
    [ObservableProperty] private int attentionCount;
    [ObservableProperty] private int criticalCount;
    [ObservableProperty] private DeviceStatus worstStatus = DeviceStatus.Normal;
    [ObservableProperty] private string worstStatusText = "Normal";

    public void Recalculate()
    {
        TotalCount = Devices.Count;
        NormalCount = Devices.Count(d => d.Status == DeviceStatus.Normal);
        AttentionCount = Devices.Count(d => d.Status == DeviceStatus.Attention);
        CriticalCount = Devices.Count(d => d.Status == DeviceStatus.Critical);

        if (CriticalCount > 0)
        {
            WorstStatus = DeviceStatus.Critical;
            WorstStatusText = "Crítico";
        }
        else if (AttentionCount > 0)
        {
            WorstStatus = DeviceStatus.Attention;
            WorstStatusText = "Atenção";
        }
        else
        {
            WorstStatus = DeviceStatus.Normal;
            WorstStatusText = "Normal";
        }
    }
}
