public class BatteryInfo
{
    public double DesignCapacity { get; set; }
    public double FullChargedCapacity { get; set; }
    public double HealthPercentage { get; set; }
    public bool IsBatteryFound { get; set; }

    // Metodumuzu sınıfın İÇİNE, yani son süslü parantezden önceye aldık.
    public double CalculateHealth()
    {
        if (DesignCapacity <= 0)
        {
            return 0;
        }

        return (FullChargedCapacity / DesignCapacity) * 100;
    }
}