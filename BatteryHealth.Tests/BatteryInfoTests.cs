using Xunit;
using BatteryHealth; // Asıl projemizdeki sınıfları kullanabilmek için

namespace BatteryHealth.Tests
{
    public class BatteryInfoTests
    {
        [Fact]
        public void CalculateHealth_KapasitelerNormal_DogruYuzdeyiDonmeli()
        {
            // 1. ARRANGE (Hazırlık) - Pil nesnemizi oluşturup sahte veriler giriyoruz
            BatteryInfo info = new BatteryInfo();
            info.FullChargedCapacity = 40000;
            info.DesignCapacity = 50000;

            // 2. ACT (Eylem) - Sağlık hesaplama metodunu çalıştırıyoruz
            double sonuc = info.CalculateHealth();

            // 3. ASSERT (Doğrulama) - 40000/50000 = %80 çıkmasını bekliyoruz
            Assert.Equal(80, sonuc);
        }

        [Fact]
        public void CalculateHealth_DesignCapacitySifir_SifirDonmeli()
        {
            // 1. ARRANGE
            BatteryInfo info = new BatteryInfo();
            info.FullChargedCapacity = 40000;
            info.DesignCapacity = 0; // Sıfıra bölme hatasını engellemek için PDF'teki 0 kapasite testi

            // 2. ACT
            double sonuc = info.CalculateHealth();

            // 3. ASSERT
            Assert.Equal(0, sonuc);
        }
    }
}