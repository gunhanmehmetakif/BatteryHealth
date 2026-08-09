using BatteryHealth;

internal class Program
{
    private static void Main(string[] args)
    {
        BatteryService batteryService = new BatteryService();
        LanguageService lang = new LanguageService(); // Dil servisimizi oluşturuyoruz

        Console.WriteLine(lang.GetText("Welcome"));
        Console.WriteLine(lang.GetText("HelpHint"));
        Console.WriteLine(lang.GetText("ExitHint"));
        Console.WriteLine("-------------------------------------------");

        while (true)
        {
            Console.Write("> ");

            string komut = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

            if (komut == "")
                Console.WriteLine(lang.GetText("null"));
            
            switch (komut)
            {
                case "/start":
                    Console.WriteLine(lang.GetText("ReadingData"));

                    BatteryInfo battery = batteryService.GetBatteryData();

                    if (!battery.IsBatteryFound)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(lang.GetText("ErrorNoBattery"));
                        Console.ResetColor();
                        break;
                    }

                    Console.WriteLine("===========================================");
                    Console.WriteLine($"{lang.GetText("DesignCapacity")}: {battery.DesignCapacity} mWh");
                    Console.WriteLine($"{lang.GetText("FullCapacity")}: {battery.FullChargedCapacity} mWh");

                    double saglik = Math.Round(battery.HealthPercentage, 1);
                    Console.Write(lang.GetText("BatteryHealth"));

                    if (saglik >= 80)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else if (saglik >= 60)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }

                    Console.WriteLine(saglik);
                    Console.ResetColor();

                    Console.WriteLine("===========================================\n");
                    break;

                case "/lang tr":
                    lang.CurrentLanguage = Language.TR;
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(lang.GetText("LangSuccess"));
                    Console.ResetColor();
                    break;

                case "/lang en":
                    lang.CurrentLanguage = Language.EN;
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(lang.GetText("LangSuccess"));
                    Console.ResetColor();
                    break;

                case "/help":
                    Console.WriteLine(lang.GetText("HelpTitle"));
                    Console.WriteLine(lang.GetText("HelpStart"));
                    Console.WriteLine(lang.GetText("HelpLang"));
                    Console.WriteLine(lang.GetText("HelpClear"));
                    Console.WriteLine(lang.GetText("HelpExit"));
                    break;

                case "/clear":
                    Console.Clear();
                    break;

                case "/exit":
                    Console.WriteLine(lang.GetText("Exiting"));
                    return;

                default:
                    Console.WriteLine(lang.GetText("InvalidCmd"));
                    break;
            }
        }
    }
}