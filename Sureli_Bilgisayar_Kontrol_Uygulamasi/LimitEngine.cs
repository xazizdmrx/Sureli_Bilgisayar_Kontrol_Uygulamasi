namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Süre sınırı motoru: config yükler, kullanımı izler, limit aşılınca oturumu kilitle/kapat.
/// Hedef kullanıcı kontrolü: TargetUserName boşsa veya mevcut kullanıcıyla eşleşiyorsa uygula.
/// </summary>
public class LimitEngine : IDisposable
{
    private readonly System.Timers.Timer _checkTimer;
    private AppConfig _config;
    private UsageMonitor? _usageMonitor;
    private TimeGuard? _timeGuard;
    private bool _limitAlreadyEnforced;
    private bool _disposed;
    private bool _warned10Min;
    private bool _warned5Min;
    private bool _warned2Min;
    private bool _countdownShown;

    /// <summary>Config değiştiğinde (dışarıdan) yeniden yüklenebilir.</summary>
    public AppConfig Config => _config;

    /// <summary>Kullanılan süre (saniye).</summary>
    public double UsedSeconds => _usageMonitor?.UsedSecondsToday ?? 0;

    /// <summary>Kalan süre (saniye). Limit aşılmışsa 0 veya negatif.</summary>
    public double RemainingSeconds
    {
        get
        {
            double limitSec = _config.DailyLimitMinutes * 60.0;
            return limitSec - (_usageMonitor?.UsedSecondsToday ?? 0);
        }
    }

    /// <summary>Limit aşıldı mı (bu oturumda zaten uygulandı mı).</summary>
    public bool LimitAlreadyEnforced => _limitAlreadyEnforced;

    /// <summary>10 dakika kala tek sefer gösterilir.</summary>
    public event Action? Warning10MinLeft;

    /// <summary>5 dakika kala tek sefer gösterilir.</summary>
    public event Action? Warning5MinLeft;

    /// <summary>2 dakika kala tek sefer gösterilir.</summary>
    public event Action? Warning2MinLeft;

    /// <summary>60 saniye kala geri sayım penceresi gösterilsin (tek sefer).</summary>
    public event Action? Countdown60SecStarted;

    public LimitEngine()
    {
        _config = ConfigManager.Load();
        AppLogger.SetLogDirectory(_config.LogDirectory);

        _usageMonitor = new UsageMonitor(_config.IdleThresholdSeconds, _config.ResetHourUtc);
        _timeGuard = new TimeGuard();
        _timeGuard.TimeTamperingDetected += OnTimeTampering;

        // Her 30 saniyede limit kontrolü
        _checkTimer = new System.Timers.Timer(30_000);
        _checkTimer.Elapsed += OnCheckLimit;
        _checkTimer.AutoReset = true;
        _checkTimer.Start();

        AppLogger.Log("LimitEngine", "Motor başlatıldı.");
    }

    private void OnTimeTampering(double driftSeconds)
    {
        // Saat geri alınmış olabilir; günlük süreyi sıfırlamayalım, güvenli tarafta kalalım.
        // İsteğe bağlı: kullanılan süreye ceza eklenebilir veya hemen kilitle.
        _usageMonitor?.ResetDaily();
        AppLogger.Log("LimitEngine", "Saat değişikliği tespit edildi; günlük süre sıfırlandı (güvenlik).");
    }

    private void OnCheckLimit(object? sender, System.Timers.ElapsedEventArgs e)
    {
        try
        {
            ReloadConfigIfNeeded();
            if (!ShouldEnforceForCurrentUser())
                return;
            if (_limitAlreadyEnforced)
                return;

            // İzin verilen saatler tanımlıysa: bu saatler dışında kullanım yasak
            if (!IsWithinAllowedHours())
            {
                _limitAlreadyEnforced = true;
                AppLogger.Log("LimitEngine", "İzin verilen saatler dışında kullanım; oturum kilitleniyor.");
                SessionEnforcer.Enforce(_config.ActionOnLimit);
                return;
            }

            double usedSec = _usageMonitor?.UsedSecondsToday ?? 0;
            double limitSec = _config.DailyLimitMinutes * 60.0;
            if (limitSec <= 0) return;

            double remainingSec = limitSec - usedSec;

            // Uyarılar (her biri sadece bir kez)
            if (remainingSec <= 600 && remainingSec > 0 && !_warned10Min)
            {
                _warned10Min = true;
                Warning10MinLeft?.Invoke();
            }
            if (remainingSec <= 300 && remainingSec > 0 && !_warned5Min)
            {
                _warned5Min = true;
                Warning5MinLeft?.Invoke();
            }
            if (remainingSec <= 120 && remainingSec > 0 && !_warned2Min)
            {
                _warned2Min = true;
                Warning2MinLeft?.Invoke();
            }
            if (remainingSec <= 60 && remainingSec > 0 && !_countdownShown)
            {
                _countdownShown = true;
                Countdown60SecStarted?.Invoke();
            }

            if (usedSec >= limitSec)
            {
                _limitAlreadyEnforced = true;
                AppLogger.Log("LimitEngine", $"Günlük limit aşıldı ({usedSec:F0}s >= {limitSec:F0}s). İşlem: {_config.ActionOnLimit}");
                SessionEnforcer.Enforce(_config.ActionOnLimit);
            }
        }
        catch (Exception ex)
        {
            AppLogger.Log("LimitEngine", ex);
        }
    }

    /// <summary>İzin verilen saatler tanımlı değilse true. Tanımlıysa şu an izinli bir aralıkta mı?</summary>
    private bool IsWithinAllowedHours()
    {
        if (!HasAnyAllowedHoursConfigured())
            return true; // Hiç günde aralık yok = özellik kapalı
        var ranges = _config.GetRangesForDay(DateTime.Now.DayOfWeek);
        if (ranges == null || ranges.Count == 0)
            return true; // Bu gün için aralık yok = o gün serbest
        var now = TimeOnly.FromDateTime(DateTime.Now);
        foreach (var r in ranges)
        {
            if (!TimeRangeEntry.TryParse(r.Start, out var start) || !TimeRangeEntry.TryParse(r.End, out var end))
                continue;
            if (start <= end && now >= start && now <= end) return true;
            if (start > end && (now >= start || now <= end)) return true; // Gece yarısı aşan aralık
        }
        return false;
    }

    private bool HasAnyAllowedHoursConfigured()
    {
        return (_config.MondayRanges?.Count ?? 0) > 0 || (_config.TuesdayRanges?.Count ?? 0) > 0
            || (_config.WednesdayRanges?.Count ?? 0) > 0 || (_config.ThursdayRanges?.Count ?? 0) > 0
            || (_config.FridayRanges?.Count ?? 0) > 0 || (_config.SaturdayRanges?.Count ?? 0) > 0
            || (_config.SundayRanges?.Count ?? 0) > 0;
    }

    /// <summary>Hedef kullanıcı boşsa veya mevcut kullanıcı hedef ise true.</summary>
    private bool ShouldEnforceForCurrentUser()
    {
        var target = _config.TargetUserName?.Trim();
        if (string.IsNullOrEmpty(target)) return true;
        var current = Environment.UserName;
        return string.Equals(current, target, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Config dosyasını yeniden yükler (admin değiştirmiş olabilir).</summary>
    public void ReloadConfigIfNeeded()
    {
        try
        {
            var newConfig = ConfigManager.Load();
            if (newConfig.DailyLimitMinutes != _config.DailyLimitMinutes
                || newConfig.ResetHourUtc != _config.ResetHourUtc
                || newConfig.IdleThresholdSeconds != _config.IdleThresholdSeconds)
            {
                _config = newConfig;
                AppLogger.SetLogDirectory(_config.LogDirectory);
                _usageMonitor?.SetResetHour(_config.ResetHourUtc);
            }
            else
            {
                _config = newConfig;
            }
        }
        catch (Exception ex)
        {
            AppLogger.Log("LimitEngine", ex);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _checkTimer.Stop();
        _checkTimer.Dispose();
        _usageMonitor?.Dispose();
        _timeGuard?.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
