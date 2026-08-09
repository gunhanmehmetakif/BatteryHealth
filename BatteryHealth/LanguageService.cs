
namespace BatteryHealth
{
    public class LanguageService
    {
       public Language CurrentLanguage { get; set; } = Language.TR; // Varsayılan dil Türkçe

        public string GetText(string key)
        {
            if (CurrentLanguage == Language.TR)
            {
                return key switch
                {
                    "Welcome" => "Windows Battery Health aracına hoş geldiniz!",
                    "HelpHint" => "Yardım için /help, dil değiştirmek için /lang tr veya /lang en yazabilirsiniz.",
                    "ExitHint" => "Çıkış yapmak için /exit yazabilirsiniz.",
                    "Prompt" => "> ",
                    "ReadingData" => "\nWindows pil verileri okunuyor...",
                    "ErrorNoBattery" => "Hata: Cihazda pil bulunamadı veya veriler okunamadı!\n",
                    "DesignCapacity" => "Fabrika Tasarım Kapasitesi ",
                    "FullCapacity" => "Mevcut Tam Şarj Kapasitesi ",
                    "BatteryHealth" => "PİL SAĞLIĞI                : %",
                    "Exiting" => "Programdan çıkılıyor. İyi günler!",
                    "InvalidCmd" => "Geçersiz bir komut girdiniz. Komutları görmek için /help yazabilirsiniz.",
                    "HelpTitle" => "Kullanılabilir komutlar:",
                    "HelpStart" => "  /start   - Pil durumu hesaplar",
                    "HelpLang" => "  /lang    - Dili değiştirir (/lang tr veya /lang en)",
                    "HelpClear" => "  /clear   - Ekranı temizler",
                    "HelpExit" => "  /exit    - Programdan çıkar",
                    "LangSuccess" => "Dil Türkçe olarak ayarlandı.\n",
                    "null" => "lütfen bir giriş komut kullanın",
                    _ => key
                };
            }
            else
            { //English
                return key switch
                {
                    "Welcome" => "Welcome to Windows Battery Health tool!",
                    "HelpHint" => "Type /help for assistance, /lang tr or /lang en to change language.",
                    "ExitHint" => "Type /exit to leave the program.",
                    "Prompt" => "> ",
                    "ReadingData" => "\nReading Windows battery data...",
                    "ErrorNoBattery" => "Error: Battery not found or data could not be read!\n",
                    "DesignCapacity" => "Factory Design Capacity    ",
                    "FullCapacity" => "Current Full Charge Cap.   ",
                    "BatteryHealth" => "BATTERY HEALTH             : %",
                    "Exiting" => "Exiting application. Have a nice day!",
                    "InvalidCmd" => "Invalid command. Type /help to see available commands.",
                    "HelpTitle" => "Available commands:",
                    "HelpStart" => "  /start   - Calculates battery health",
                    "HelpLang" => "  /lang    - Changes language (/lang tr or /lang en)",
                    "HelpClear" => "  /clear   - Clears the console screen",
                    "HelpExit" => "  /exit    - Exits the application",
                    "LangSuccess" => "Language set to English.\n",
                    "null" => "please use an input command",
                    _ => key
                };
                
            }
        }
    }
}
