using BatteryHealth.Core;

internal class Program
{
    private static void Main(string[] args)
    {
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

                    IBatteryReader reader = new WindowsBatteryReader();
                    var r = reader.Read();

                    if (r.Status == ReadStatus.NoBattery)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(lang.GetText("ErrorNoBattery"));
                        Console.ResetColor();
                        break;
                    }

                    if (r.Status == ReadStatus.Error)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine(lang.GetText("ErrorRead") + r.ErrorMessage);
                        Console.ResetColor();
                        break;
                    }

                    Console.WriteLine("===========================================");
                    Console.WriteLine($"{lang.GetText("DesignCapacity")}: {r.DesignCapacity} mWh");
                    Console.WriteLine($"{lang.GetText("FullCapacity")}: {r.FullChargeCapacity} mWh");

                    double saglik = Math.Round(r.HealthPercent, 1);
                    Console.Write(lang.GetText("BatteryHealth"));

                    Console.ForegroundColor = r.Level switch
                    {
                        HealthLevel.Good => ConsoleColor.Green,
                        HealthLevel.Fair => ConsoleColor.Yellow,
                        _ => ConsoleColor.Red
                    };

                    Console.WriteLine(saglik);
                    Console.ResetColor();

                    if (r.CycleCount is int cycleCount)
                        Console.WriteLine($"{lang.GetText("CycleCount")}{cycleCount}");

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
