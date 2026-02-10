using System.Diagnostics;
using System.IO;

namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Basit dosya tabanlı log. Hata ve önemli olayları yazar.
/// </summary>
public static class AppLogger
{
    private static string _logDirectory = "";
    private static readonly object _lock = new();

    /// <summary>Log klasörünü ayarlar. Boş bırakılırsa uygulama dizini kullanılır.</summary>
    public static void SetLogDirectory(string? directory)
    {
        _logDirectory = string.IsNullOrWhiteSpace(directory)
            ? AppContext.BaseDirectory
            : directory;
        try
        {
            if (!Directory.Exists(_logDirectory))
                Directory.CreateDirectory(_logDirectory);
        }
        catch { /* ignore */ }
    }

    private static string LogPath()
    {
        var dir = string.IsNullOrEmpty(_logDirectory) ? AppContext.BaseDirectory : _logDirectory;
        var name = $"UsageLimiter_{DateTime.Now:yyyyMMdd}.log";
        return Path.Combine(dir, name);
    }

    public static void Log(string source, string message)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{source}] {message}";
        lock (_lock)
        {
            try
            {
                File.AppendAllText(LogPath(), line + Environment.NewLine);
            }
            catch { /* silent */ }
        }
        Debug.WriteLine(line);
    }

    public static void Log(string source, Exception ex)
    {
        Log(source, $"Hata: {ex.Message}");
        Log(source, ex.StackTrace ?? "");
    }
}
