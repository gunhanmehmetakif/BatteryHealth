using System.Management;
using System.Runtime.Versioning;
using Windows.Devices.Power;
using Windows.System.Power;

namespace BatteryHealth.Core;

[SupportedOSPlatform("windows10.0.19041.0")]
public sealed class WindowsBatteryReader : IBatteryReader
{
    public BatteryReport Read()
    {
        try
        {
            var report = Battery.AggregateBattery.GetReport();
            bool batteryPresent = report.Status != BatteryStatus.NotPresent;
            ChargeState state = report.Status switch
            {
                BatteryStatus.Charging => ChargeState.Charging,
                BatteryStatus.Discharging => ChargeState.Discharging,
                BatteryStatus.Idle => ChargeState.Idle,
                _ => ChargeState.Unknown
            };

            int? cycleCount = null;
            try
            {
                using var searcher = new ManagementObjectSearcher(@"root\wmi", "SELECT CycleCount FROM BatteryCycleCount");
                using var results = searcher.Get();
                foreach (ManagementObject item in results)
                {
                    using (item)
                    {
                        int value = Convert.ToInt32(item["CycleCount"]);
                        if (value > 0 && (cycleCount is null || value > cycleCount))
                            cycleCount = value;
                    }
                }
            }
            catch (Exception)
            {
                cycleCount = null;
            }

            return BatteryReportMapper.FromRaw(report.DesignCapacityInMilliwattHours,
                report.FullChargeCapacityInMilliwattHours, report.RemainingCapacityInMilliwattHours,
                state, batteryPresent, cycleCount);
        }
        catch (Exception ex)
        {
            return BatteryReport.Failed(ex.Message);
        }
    }
}
