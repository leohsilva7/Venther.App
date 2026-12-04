using System;

namespace Venther.App.Models;

public class AlertItem
{
    public string Id { get; set; } = string.Empty;
    public Guid BoardId { get; set; }
    public string RawCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RecommendedAction { get; set; } = string.Empty;
    public string DeviceInfo { get; set; } = string.Empty;
    public AlertSeverity Severity { get; set; } = AlertSeverity.Warning;
    public DateTime Date { get; set; } = DateTime.Now;
    public bool IsResolved { get; set; }
    public int OccurrenceCount { get; set; } = 1;
    public string CountBadge => OccurrenceCount > 1 ? $"{OccurrenceCount}x" : string.Empty;
    public bool HasMultipleOccurrences => OccurrenceCount > 1;
}
