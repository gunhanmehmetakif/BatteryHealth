$installDir = "$env:LOCALAPPDATA\BatteryHealth"

if (!(Test-Path $installDir)) {
    New-Item -ItemType Directory -Path $installDir | Out-Null
}

$exeUrl = "https://github.com/tlgakaan1/BatteryHealth/releases/latest/download/BatteryHealth.exe"
$outputFile = "$installDir\batteryhealth.exe"

Write-Host "Windows Battery Health aracı indiriliyor..." -ForegroundColor Cyan

Invoke-WebRequest -Uri $exeUrl -OutFile $outputFile

$userPath = [Environment]::GetEnvironmentVariable("PATH", "User")
if ($userPath -notlike "*$installDir*") {
    [Environment]::SetEnvironmentVariable("PATH", "$userPath;$installDir", "User")
    Write-Host "Sistem PATH yolu başarıyla güncellendi." -ForegroundColor Green
}

Write-Host "`nKurulum tamamlandı! Yeni bir Terminal veya CMD açıp 'batteryhealth' yazarak çalıştırabilirsiniz." -ForegroundColor Green
