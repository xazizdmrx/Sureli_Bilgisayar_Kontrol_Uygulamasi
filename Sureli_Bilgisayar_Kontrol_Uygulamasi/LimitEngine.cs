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

    /// <summary>Config değiştiğinde (dışarıdan) yeniden yüklenebilir.</summary>
    public AppConfig Config => _config;

    /// <summary>Kullanılan süre (saniye).</summary>
    public double UsedSeconds => _usageMonitor?.UsedSecondsToday ?? 0;

    /// <summary>Limit aşıldı mı (bu oturumda zaten uygulandı mı).</summary>
    public bool LimitAlreadyEnforced => _limitAlreadyEnforced;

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

            double usedSec = _usageMonitor?.UsedSecondsToday ?? 0;
            double limitSec = _config.DailyLimitMinutes * 60.0;
            if (limitSec <= 0) return;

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
