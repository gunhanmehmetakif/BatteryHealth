# 🔋 BatteryHealth

Windows dizüstü bilgisayarınızın pil sağlığını (tasarlanan kapasite vs. mevcut tam şarj kapasitesi) iPhone tarzı yüzde (%) oranıyla hesaplayan, renkli ve çoklu dil destekli bir komut satırı (CLI) aracıdır.

---

## 🚀 Hızlı Kurulum

BatteryHealth aracını bilgisayarınıza tek bir komutla kurabilirsiniz. Kullandığınız terminal türüne göre aşağıdaki komutlardan uygun olanı kopyalayıp çalıştırmanız yeterlidir:

### 🟢 PowerShell İle Kurulum
PowerShell ekranında şu komutu çalıştırın:

```powershell
irm https://raw.githubusercontent.com/tlgakaan1/BatteryHealth/master/BatteryHealth/install.ps1 | iex
```

### 🔷 Komut İstemi (CMD) İle Kurulum
CMD ekranında şu komutu çalıştırın:

```cmd
powershell -c "irm https://raw.githubusercontent.com/tlgakaan1/BatteryHealth/master/BatteryHealth/install.ps1 | iex"
```

---

## 💻 Nasıl Kullanılır?

Kurulum tamamlandıktan sonra PATH'in güncellenmesi için mevcut terminalinizi kapatıp yeni bir CMD veya PowerShell penceresi açın. Yönetici yetkisi gerekmez.

```bash
batteryhealth
```

Argümansız çalıştırma pil raporunu bir kez gösterir ve programdan çıkar. Dil sistemden algılanır: Türkçe sistemlerde Türkçe, diğerlerinde İngilizce kullanılır.

```bash
batteryhealth -i
batteryhealth --lang tr
batteryhealth --json
batteryhealth --help
```

`-i` veya `--interactive` etkileşimli menüyü açar. Menüde `/start`, `/lang tr`, `/lang en`, `/help`, `/clear` ve `/exit` komutları kullanılabilir. `--lang tr|en` dili seçer; diğer seçeneklerle birlikte verilebilir. `-h` veya `--help` kullanım metnini gösterir.

`--json` çıktısı örneği:

```json
{
  "status": "Ok",
  "designCapacityMWh": 60000,
  "fullChargeCapacityMWh": 53240,
  "remainingCapacityMWh": 30830,
  "healthPercent": 88.7,
  "level": "Good",
  "cycleCount": 576,
  "state": "Discharging",
  "errorMessage": null
}
```

| Çıkış kodu | Anlamı |
| --- | --- |
| 0 | Başarılı |
| 1 | Pil bulunamadı |
| 2 | Pil verisi okunamadı |
| 3 | Geçersiz argüman |
