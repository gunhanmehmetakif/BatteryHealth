using BatteryHealth;

internal class Program
{
    private static void Main(string[] args)
    {
        // Pil sağlığı hesaplama sınıfımız
        BatteryService batteryService = new BatteryService();

        Console.WriteLine("Windows Battery Health aracına hoş geldiniz!");
        Console.WriteLine("Çıkış yapmak için /exit yazabilirsiniz.");
        Console.WriteLine("Yardım için /help yazabilirsiniz.");
        Console.WriteLine("-------------------------------------------");

        while (true)
        {
            Console.Write("> ");

            string komut = Console.ReadLine().Trim().ToLower();

            switch (komut)
            {
                case "/start":
                    Console.WriteLine("\nWindows pil verileri okunuyor...");

                    // Servisten 'BatteryInfo' paketini istiyoruz
                    BatteryInfo battery = batteryService.GetBatteryData();

                    // Pil bulunamadıysa kırmızı renkte hata veriyoruz
                    if (!battery.IsBatteryFound)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Hata: Cihazda pil bulunamadı veya veriler okunamadı!\n");
                        Console.ResetColor();
                        break;
                    }

                    // Ekran çıktısını hazırlıyoruz
                    Console.WriteLine("===========================================");
                    Console.WriteLine($"Fabrika Tasarım Kapasitesi : {battery.DesignCapacity} mWh");
                    Console.WriteLine($"Mevcut Tam Şarj Kapasitesi : {battery.FullChargedCapacity} mWh");

                    // iPhone stili renkli pil sağlığı çıktısı
                    double saglik = Math.Round(battery.HealthPercentage, 1);
                    Console.Write("PİL SAĞLIĞI                : %");

                    if (saglik >= 80)
                    {
                        Console.ForegroundColor = ConsoleColor.Green; // %80 ve üzeri Yeşil
                    }
                    else if (saglik >= 60)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow; // %60-%79 Sarı
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red; // %60 altı Kırmızı
                    }

                    Console.WriteLine(saglik);
                    Console.ResetColor(); // Konsol rengini eski haline getir

                    Console.WriteLine("===========================================\n");
                    break;

                case "/exit":
                    Console.WriteLine("Programdan çıkılıyor. İyi günler!");
                    return; // 'return' kodun çalışmasını bitirdiği için altındaki 'break;' çıkarıldı (Ulaşılmaz kod uyarısını önler)

                case "/help":
                    Console.WriteLine("Kullanılabilir komutlar:");
                    Console.WriteLine("  /start - Pil durumu hesaplar");
                    Console.WriteLine("  /clear - Ekranı temizler");
                    Console.WriteLine("  /exit  - Programdan çıkar");
                    break;

                case "/clear":
                    Console.Clear();
                    break;

                default:
                    Console.WriteLine("Geçersiz bir komut girdiniz. Kullanılabilir komutları görmek için /help yazabilirsiniz.");
                    break;
            }
        }
    }
}