using System.Runtime.InteropServices;

namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Kullanıcının aktif kullanım süresini ölçer.
/// GetLastInputInfo ile idle süresini hesaplar; idle sayılan süre "aktif" sayılmaz.
/// </summary>
public class UsageMonitor : IDisposable
{
    private readonly System.Timers.Timer _timer;
    private readonly int _idleThresholdMs;
    private readonly int _resetHourUtc;
    private DateTime _lastResetDate;
    private ulong _lastTickAtReset;
    private double _accumulatedSecondsToday;
    private bool _disposed;

    /// <summary>Bugün kullanılan toplam aktif süre (saniye).</summary>
    public double UsedSecondsToday => _accumulatedSecondsToday;

    /// <summary>Son ölçümde kullanıcı idle mı?</summary>
    public bool IsUserIdle { get; private set; }

    public UsageMonitor(int idleThresholdSeconds, int resetHourUtc)
    {
        _idleThresholdMs = Math.Max(1000, idleThresholdSeconds * 1000);
        _resetHourUtc = Math.Clamp(resetHourUtc, 0, 23);
        _lastResetDate = GetResetDate(DateTime.UtcNow, _resetHourUtc);
        _lastTickAtReset = NativeMethods.GetTickCount64();
        _accumulatedSecondsToday = 0;

        // Her 10 saniyede bir örnekle; idle değilse aradaki süreyi ekle
        _timer = new System.Timers.Timer(10_000);
        _timer.Elapsed += OnTick;
        _timer.AutoReset = true;
        _timer.Start();
    }

    private static DateTime GetResetDate(DateTime utcNow, int resetHourUtc)
    {
        var d = utcNow.Date;
        if (utcNow.Hour < resetHourUtc)
            d = d.AddDays(-1);
        return d.AddHours(resetHourUtc);
    }

    private void OnTick(object? sender, System.Timers.ElapsedEventArgs e)
    {
        try
        {
            var plii = new NativeMethods.LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf<NativeMethods.LASTINPUTINFO>() };
            if (!NativeMethods.GetLastInputInfo(ref plii))
                return;

            ulong tick = NativeMethods.GetTickCount64();
            ulong idleMs = tick - plii.dwTime;
            IsUserIdle = idleMs >= (ulong)_idleThresholdMs;

            var nowUtc = DateTime.UtcNow;
            var resetDate = GetResetDate(nowUtc, _resetHourUtc);
            if (resetDate != _lastResetDate)
            {
                _lastResetDate = resetDate;
                _lastTickAtReset = tick;
                _accumulatedSecondsToday = 0;
            }

            if (!IsUserIdle)
            {
                double elapsedSec = (tick - _lastTickAtReset) / 1000.0;
                _accumulatedSecondsToday += elapsedSec;
            }

            _lastTickAtReset = tick;
        }
        catch (Exception ex)
        {
            AppLogger.Log("UsageMonitor", ex);
        }
    }

    /// <summary>Günlük sıfırlama saatine göre bugünün başlangıç tarihini döndürür.</summary>
    public void SetResetHour(int resetHourUtc)
    {
        _lastResetDate = GetResetDate(DateTime.UtcNow, resetHourUtc);
        _lastTickAtReset = NativeMethods.GetTickCount64();
    }

    /// <summary>Manuel sıfırlama (test veya gün değişimi).</summary>
    public void ResetDaily()
    {
        _accumulatedSecondsToday = 0;
        _lastTickAtReset = NativeMethods.GetTickCount64();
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
