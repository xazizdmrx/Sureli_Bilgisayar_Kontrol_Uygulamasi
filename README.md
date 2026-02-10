# Süre Sınırlayıcı – Ebeveyn Kontrolü

Windows 10/11 üzerinde çalışan, **günlük bilgisayar kullanım süresini** sınırlayan, ücretsiz ve **internet gerektirmeyen** bir ebeveyn kontrolü uygulaması.

---

## 1. Genel Mimari

```
┌─────────────────────────────────────────────────────────────────┐
│                        Form1 (WinForms)                          │
│  • System Tray (NotifyIcon) – arka planda çalışır                │
│  • Ayarlar paneli (uygulama parolası ile korumalı)               │
│  • Kullanılan süre / limit göstergesi                            │
└────────────────────────────┬────────────────────────────────────┘
                              │
┌─────────────────────────────▼────────────────────────────────────┐
│                      LimitEngine                                  │
│  • Config yükleme (ConfigManager)                                │
│  • Periyodik limit kontrolü (≈30 sn)                             │
│  • Limit aşımında SessionEnforcer çağrısı                         │
└──┬──────────────────┬──────────────────┬─────────────────────────┘
   │                  │                  │
   ▼                  ▼                  ▼
┌──────────────┐ ┌──────────────┐ ┌──────────────────┐
│ UsageMonitor │ │  TimeGuard   │ │ SessionEnforcer  │
│ • GetLastInput│ │ • GetTickCount│ │ • LockWorkStation│
│   Info (idle) │ │   64 vs saat │ │ • ExitWindowsEx  │
│ • Aktif süre  │ │ • Saat tespiti│ │ (Lock / LogOff)  │
└──────────────┘ └──────────────┘ └──────────────────┘
       │                  │
       └──────────┬───────┘
                  ▼
         ┌───────────────┐
         │ ConfigManager │  ← ProgramData\...\appsettings.json
         │ AppPassword   │  ← Parola ile koruma (hash .pwd)
         └───────────────┘
```

- **Tray uygulaması**: Pencere kapatılınca uygulama kapanmaz, system tray’de kalır.
- **Watchdog**: Ana process sonlanırsa aynı exe `--watchdog <pid>` ile tekrar başlatılır; böylece yalnızca ana uygulamayı kapatmak yeterli olmaz.
- **Config**: `ProgramData\SureliBilgisayarKontrol\appsettings.json`; değiştirmek için **uygulama parolası** gerekir (yönetici hesabı gerekmez).
- **Günlük sıfırlama**: `ResetHourUtc` saatine göre (örn. 0 = gece yarısı UTC) günlük kullanım sıfırlanır.

---

## 2. Kritik Windows API’leri

| API | DLL | Amaç |
|-----|-----|------|
| **GetLastInputInfo** | user32.dll | Son klavye/fare girdisinden beri geçen süre (idle). Aktif süre = toplam süre − idle. |
| **GetTickCount64** | kernel32.dll | Açılıştan beri geçen ms. Saat değişikliği tespiti için sistem saati ile karşılaştırılır. |
| **LockWorkStation** | user32.dll | Oturumu kilitler (kullanıcı şifre ile tekrar girer). |
| **ExitWindowsEx** | user32.dll | Oturumu kapatır (EWX_LOGOFF \| EWX_FORCE). |
| **WTSGetActiveConsoleSessionId** | kernel32.dll | (İsteğe bağlı) Aktif konsol oturum ID. |

Tüm P/Invoke tanımları `NativeMethods.cs` içindedir.

---

## 3. Çalışır Örnek Kod

Proje zaten çalışır durumda; özet:

- **Config**: `AppConfig.cs` + `Config\appsettings.json` (örnek); gerçek config `ConfigManager.ConfigPath` (ProgramData) üzerinden okunur/yazılır.
- **Süre ölçümü**: `UsageMonitor.cs` – `GetLastInputInfo` ile idle süresi, periyodik örnekleme ile sadece “aktif” süre birikimli sayılır.
- **Saat tespiti**: `TimeGuard.cs` – `GetTickCount64` ile gerçek geçen süre, `DateTime.UtcNow` ile karşılaştırılır; büyük sapmada tespit.
- **Limit aşımı**: `LimitEngine.OnCheckLimit` – `UsedSecondsToday >= DailyLimitMinutes*60` ise `SessionEnforcer.Enforce(ActionOnLimit)` (Lock veya LogOff).
- **Tray + ayarlar**: `Form1.cs` – tray, ayar alanları, “Windows ile başlat” (Registry Run), kaydet (uygulama parolası ile).

---

## 4. Derleme ve Kurulum

### Gereksinimler

- Windows 10/11
- .NET 8+ (veya projenin hedeflediği .NET sürümü)
- Visual Studio 2022 veya `dotnet` CLI

### Derleme

```powershell
cd Sureli_Bilgisayar_Kontrol_Uygulamasi
dotnet build -c Release
```

Çıktı: `bin\Release\net10.0-windows\win-x64\` (veya hedeflediğiniz RID) altında `.exe`.

Tek dosya yayımlama (isteğe bağlı):

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

### Kurulum Adımları

1. Uygulamayı çalıştırın (ilk kurulumda config klasörü yoksa yönetici ile bir kez açmanız gerekebilir).
2. **Ayarlar** bölümünden günlük limit, limit aşılınca “Kilitle”/“Oturumu kapat”, hedef kullanıcı, sıfırlama saati, idle eşiği ayarlayıp **Kaydet**’e tıklayın. İlk kayıtta **uygulama parolası** belirlemeniz istenecek; bu parola olmadan ayar değiştirilemez (yönetici hesabı açık olsa bile).
3. **“Windows ile başlat”** ile HKCU `Run` anahtarına ekleyin.
4. **“Parolayı değiştir”** ile parolayı istediğiniz zaman güncelleyebilirsiniz (mevcut parolayı bilmek gerekir).

Config ve parola konumu:  
`%ProgramData%\SureliBilgisayarKontrol\` (appsettings.json + .pwd)

---

## 5. Güvenlik Açıkları ve Önlemler

| Risk | Açıklama | Önlem |
|------|----------|--------|
| **Config dosyası değiştirilmesi** | Çocuk config’i düzenleyerek limiti artırabilir. | Ayarları kaydetmek için **uygulama parolası** gerekir; parola hash’i `.pwd` dosyasında (PBKDF2). Yönetici hesabı açık olsa bile parola bilinmeden ayar değiştirilemez. |
| **Sistem saati geri alınması** | Saat geri alınarak “gün” veya süre sıfırlanmaya çalışılabilir. | TimeGuard: GetTickCount64 ile gerçek geçen süre karşılaştırılır; sapma tespit edilince günlük süre sıfırlanır (veya ceza uygulanabilir). |
| **Görev Yöneticisi ile sonlandırma** | Ana process kapatılabilir. | Watchdog: ana process bitince uygulama tekrar başlatılır; iki process’i birden kapatmak gerekir. |
| **Oturum kilidi / kapatma atlanması** | Başka bir yazılımla engellenmeye çalışılabilir. | LockWorkStation / ExitWindowsEx standart Windows API’leri; yetkisiz yazılımla tamamen engellemek zor; tam koruma için Windows Service veya daha düşük seviye çözüm gerekir. |
| **Log dosyası silinmesi** | Denetim izi kaybedilir. | Log dizini ProgramData veya admin klasörüne alınabilir; ACL ile sadece admin yazma/silme. |
| **Parola bilmeden “Kaydet”** | Kullanıcı ayar değiştirmek isteyebilir. | Kaydet öncesi parola penceresi; doğru parola girilmeden config yazılmaz. Parola ilk kurulumda belirlenir. |

**Öneriler:**

- Uygulama parolasını güçlü ve sadece ebeveynin bildiği bir parola yapın.
- İsteğe bağlı: Config ve log klasörüne ACL ile sadece belirli hesapların yazmasına izin verin.
- Mümkünse uygulamayı bir **Windows Service** olarak çalıştırmayı düşünün; böylece kullanıcı oturumundan bağımsız ve Task Manager’dan kapatılması daha zor olur.

---

## Config Örneği (appsettings.json)

```json
{
  "DailyLimitMinutes": 120,
  "ActionOnLimit": "Lock",
  "TargetUserName": null,
  "ResetHourUtc": 0,
  "IdleThresholdSeconds": 60,
  "LogDirectory": null
}
```

- **ActionOnLimit**: `"Lock"` = oturumu kilitle, `"LogOff"` = oturumu kapat.
- **TargetUserName**: `null` veya boş = tüm oturumlar; dolu = sadece bu kullanıcı adı için limit uygulanır.
- **ResetHourUtc**: Günlük sürenin sıfırlandığı saat (0–23, UTC).

Kod profesyonel, sade ve yorumludur; detaylar ilgili `.cs` dosyalarındaki açıklamalarda bulunur.
