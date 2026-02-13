# Süre Sınırlayıcı - Uygulama parolasını siler
# Parola dosyası (.pwd) silindiğinde uygulama parola istemez; Çıkış yapabilir, ayarlardan yeni parola belirleyebilirsiniz.
# Yönetici olarak çalıştırmanız gerekebilir (ProgramData yazma izni için).

$programData = [Environment]::GetFolderPath('CommonApplicationData')
$pwdPath = Join-Path $programData "SureliBilgisayarKontrol\.pwd"

if (-not (Test-Path $pwdPath)) {
    Write-Host "Parola dosyasi bulunamadi (zaten silinmis veya hic parola belirlenmemis)." -ForegroundColor Yellow
    Write-Host "Konum: $pwdPath"
    exit 0
}

try {
    Remove-Item -LiteralPath $pwdPath -Force
    Write-Host "Uygulama parolasi basariyla silindi." -ForegroundColor Green
    Write-Host "Uygulamayi artik parola girmeden kapatabilir; ayarlardan yeni parola belirleyebilirsiniz."
} catch {
    Write-Host "Silinemedi: $_" -ForegroundColor Red
    Write-Host "PowerShell'i 'Yonetici olarak calistir' ile acip betigi tekrar deneyin."
    exit 1
}
