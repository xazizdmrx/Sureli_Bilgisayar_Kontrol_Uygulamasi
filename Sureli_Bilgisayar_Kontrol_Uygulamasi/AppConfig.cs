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

    /// <summary>Pazartesi için en fazla 5 izin verilen saat aralığı (Start/End "HH:mm"). Boş = o gün kısıtlama yok veya tüm gün kapalı (tanıma göre).</summary>
    public List<TimeRangeEntry> MondayRanges { get; set; } = new();
    public List<TimeRangeEntry> TuesdayRanges { get; set; } = new();
    public List<TimeRangeEntry> WednesdayRanges { get; set; } = new();
    public List<TimeRangeEntry> ThursdayRanges { get; set; } = new();
    public List<TimeRangeEntry> FridayRanges { get; set; } = new();
    public List<TimeRangeEntry> SaturdayRanges { get; set; } = new();
    public List<TimeRangeEntry> SundayRanges { get; set; } = new();

    /// <summary>Belirtilen güne ait aralık listesini döndürür. dayOfWeek: 0=Pazar, 1=Pazartesi, ... 6=Cumartesi.</summary>
    public List<TimeRangeEntry> GetRangesForDay(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => MondayRanges,
            DayOfWeek.Tuesday => TuesdayRanges,
            DayOfWeek.Wednesday => WednesdayRanges,
            DayOfWeek.Thursday => ThursdayRanges,
            DayOfWeek.Friday => FridayRanges,
            DayOfWeek.Saturday => SaturdayRanges,
            DayOfWeek.Sunday => SundayRanges,
            _ => SundayRanges
        };
    }
}
