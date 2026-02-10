namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Sistem saati ile oynanıp oynanmadığını tespit eder.
/// GetTickCount64 (donanım uptime) ile sistem saatini karşılaştırır;
/// büyük sapma = saat değiştirilmiş demektir.
/// </summary>
public class TimeGuard : IDisposable
{
    private readonly System.Timers.Timer _timer;
    private ulong _baseTick;
    private DateTime _baseUtc;
    private bool _disposed;

    /// <summary>Saat tespit edildiğinde tetiklenir (parametre: sapma saniye).</summary>
    public event Action<double>? TimeTamperingDetected;

    /// <summary>Son kontrolde tespit edilen sapma (saniye). 0 = normal.</summary>
    public double LastDetectedDriftSeconds { get; private set; }

    /// <summary>Tolerans (saniye). Bu kadar sapmaya izin verilir (NTP/senk vb.).</summary>
    public double ToleranceSeconds { get; set; } = 120;

    public TimeGuard()
    {
        _baseTick = NativeMethods.GetTickCount64();
        _baseUtc = DateTime.UtcNow;

        _timer = new System.Timers.Timer(60_000); // Her dakika kontrol
        _timer.Elapsed += OnCheck;
        _timer.AutoReset = true;
        _timer.Start();
    }

    private void OnCheck(object? sender, System.Timers.ElapsedEventArgs e)
    {
        try
        {
            ulong tick = NativeMethods.GetTickCount64();
            var nowUtc = DateTime.UtcNow;

            double elapsedTickSec = (tick - _baseTick) / 1000.0;
            double elapsedUtcSec = (nowUtc - _baseUtc).TotalSeconds;
            double drift = Math.Abs(elapsedUtcSec - elapsedTickSec);

            if (drift > ToleranceSeconds)
            {
                LastDetectedDriftSeconds = drift;
                AppLogger.Log("TimeGuard", $"Saat sapması tespit edildi: {drift:F0} saniye.");
                TimeTamperingDetected?.Invoke(drift);
                // Bazı güncelle; bir sonraki kontrol için
                _baseTick = tick;
                _baseUtc = nowUtc;
            }
        }
        catch (Exception ex)
        {
            AppLogger.Log("TimeGuard", ex);
        }
    }

    /// <summary>Bazı şu anki değerlere sıfırlar (uygulama başında veya tespit sonrası).</summary>
    public void ResetBaseline()
    {
        _baseTick = NativeMethods.GetTickCount64();
        _baseUtc = DateTime.UtcNow;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _timer.Stop();
        _timer.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
