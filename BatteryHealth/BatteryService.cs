using System.Management;

namespace BatteryHealth;

public class BatteryService
{
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]

    public BatteryInfo GetBatteryData()
    {
        BatteryInfo info = new BatteryInfo();

        try
        {
            
            ManagementObjectSearcher searcherDesign = new ManagementObjectSearcher(@"root\wmi", "SELECT DesignedCapacity FROM BatteryStaticData");
            ManagementObjectSearcher searcherFull = new ManagementObjectSearcher(@"root\wmi", "SELECT FullChargedCapacity FROM BatteryFullChargedCapacity");

            foreach (ManagementObject queryObj in searcherDesign.Get())
            {
                info.DesignCapacity = Convert.ToDouble(queryObj["DesignedCapacity"]);
            }

            foreach (ManagementObject queryObj in searcherFull.Get())
            {
                info.FullChargedCapacity = Convert.ToDouble(queryObj["FullChargedCapacity"]);
            }

            // Pil bulunamadıysa işareti koy ve döndür
            if (info.DesignCapacity == 0)
            {
                info.IsBatteryFound = false;
                return info;
            }

            // Pil bulundu ve hesaplama yapıldı
            info.IsBatteryFound = true;
            info.HealthPercentage = (info.FullChargedCapacity / info.DesignCapacity) * 100;

            return info; 
        }
        catch (Exception)
        {
            info.IsBatteryFound = false;
            return info;
        }
    }
}