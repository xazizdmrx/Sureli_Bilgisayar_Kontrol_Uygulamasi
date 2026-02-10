namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Uygulama yapılandırması. Config dosyası (JSON) ile doldurulur.
/// Sadece yönetici hesabı bu dosyayı değiştirebilir.
/// </summary>
public class AppConfig
{
    /// <summary>Günlük izin verilen kullanım süresi (dakika).</summary>
    public int DailyLimitMinutes { get; set; } = 120;

    /// <summary>Süre dolunca: "Lock" = oturumu kilitle, "LogOff" = oturumu kapat.</summary>
    public string ActionOnLimit { get; set; } = "Lock";

    /// <summary>İzlenecek kullanıcı adı. Boş ise oturum açan kullanıcı kullanılır.</summary>
    public string? TargetUserName { get; set; }

    /// <summary>Günlük süre sıfırlanma saati (0-23). Örn: 0 = gece yarısı.</summary>
    public int ResetHourUtc { get; set; } = 0;

    /// <summary>Idle sayılacak süre (saniye). Bu süre boyunca girdi yoksa "aktif" sayılmaz.</summary>
    public int IdleThresholdSeconds { get; set; } = 60;

    /// <summary>Log dosyasının yazılacağı klasör. Boş = uygulama dizini.</summary>
    public string? LogDirectory { get; set; }
}
