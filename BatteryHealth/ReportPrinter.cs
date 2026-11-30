using BatteryHealth.Core;

public sealed class ReportPrinter(LanguageService language)
{
    public void Print(BatteryReport report)
    {
        if (report.Status == ReadStatus.NoBattery)
        {
            PrintError(language.GetText("ErrorNoBattery"));
            return;
        }

        if (report.Status == ReadStatus.Error)
        {
            PrintError(language.GetText("ErrorRead") + report.ErrorMessage);
            return;
        }

        Console.WriteLine("===========================================");
        Console.WriteLine($"{language.GetText("DesignCapacity")}: {report.DesignCapacity.ToString("N0", language.Culture)} mWh");
        Console.WriteLine($"{language.GetText("FullCapacity")}: {report.FullChargeCapacity.ToString("N0", language.Culture)} mWh");
        Console.Write(language.GetText("BatteryHealth"));
        Console.ForegroundColor = report.Level switch
        {
            HealthLevel.Good => ConsoleColor.Green,
            HealthLevel.Fair => ConsoleColor.Yellow,
            _ => ConsoleColor.Red
        };
        Console.WriteLine(FormatPercent(report.HealthPercent));
        Console.ResetColor();

        if (report.CycleCount is int cycleCount)
            Console.WriteLine($"{language.GetText("CycleCount")}{cycleCount.ToString("N0", language.Culture)}");

        string stateKey = report.State switch
        {
            ChargeState.Charging => "StateCharging",
            ChargeState.Discharging => "StateDischarging",
            ChargeState.Idle => "StateIdle",
            _ => "StateUnknown"
        };
        Console.WriteLine(language.GetText("State") + language.GetText(stateKey));
        Console.WriteLine("===========================================\n");
    }

    private string FormatPercent(double health)
    {
        string value = Math.Round(health, 1).ToString("N1", language.Culture);
        return language.CurrentLanguage == Language.TR ? $"%{value}" : $"{value}%";
    }

    private static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
