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

Kurulum tamamlandıktan sonra, sistem yolunun (PATH) güncellenmesi için **mevcut terminalinizi kapatıp yeni bir CMD veya PowerShell penceresi açın.**

Ardından terminalinizin her yerinden sadece şu komutu yazarak aracı çalıştırabilirsiniz:

```bash
batteryhealth
```

---

## 🌐 Dil Desteği

Uygulama varsayılan olarak sistem dilinizi algılar. Dilerseniz parametre vererek dili manuel olarak da değiştirebilirsiniz:
Uygulama açıldıktan sonra menü üzerinden etkileşimli olarak `/lang tr` veya `/lang en` komutlarıyla dil seçiminizi yapabilirsiniz.