using System.Text.Json;
using System.Text.Json.Serialization;
using BatteryHealth.Core;

public static class ReportJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string Serialize(BatteryReport report) => JsonSerializer.Serialize(new
    {
        report.Status,
        DesignCapacityMWh = report.DesignCapacity,
        FullChargeCapacityMWh = report.FullChargeCapacity,
        RemainingCapacityMWh = report.RemainingCapacity,
        HealthPercent = Math.Round(report.HealthPercent, 1),
        report.Level,
        report.CycleCount,
        report.State,
        report.ErrorMessage
    }, Options);
}
