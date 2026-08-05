namespace BatteryHealth;

public class BatteryInfo
{
    public double DesignCapacity { get; set; }
    public double FullChargedCapacity { get; set; }
    public double HealthPercentage { get; set; }
    public bool IsBatteryFound { get; set; }
}