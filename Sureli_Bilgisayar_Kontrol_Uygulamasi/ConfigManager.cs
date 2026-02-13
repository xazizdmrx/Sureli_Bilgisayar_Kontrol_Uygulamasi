using System.IO;
using System.Text.Json;

namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Config dosyasını okur/yazar. Yazma için uygulama parolası gerekir (AppPassword).
/// Config yolu: ProgramData\SureliBilgisayarKontrol\appsettings.json
/// </summary>
public static class ConfigManager
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>Config ve parola dosyalarının bulunduğu klasör (yol arayüzde gösterilmez).</summary>
    public static string DataDirectory
    {
        get
        {
            var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            return Path.Combine(programData, "SureliBilgisayarKontrol");
        }
    }

    /// <summary>Config dosyasının tam yolu.</summary>
    public static string ConfigPath
    {
        get
        {
            var dir = DataDirectory;
            if (!Directory.Exists(dir))
            {
                try { Directory.CreateDirectory(dir); } catch { /* ignore */ }
            }
            return Path.Combine(dir, "appsettings.json");
        }
    }

    /// <summary>Yönetici parolası ile kapatıldığında yazılır; watchdog yeniden başlatmaz.</summary>
    public static void RequestGracefulShutdown()
    {
        try
        {
            var dir = DataDirectory;
            if (!Directory.Exists(dir)) try { Directory.CreateDirectory(dir); } catch { return; }
            var path = Path.Combine(dir, ".graceful_exit");
            File.WriteAllText(path, "1");
        }
        catch { /* ignore */ }
    }

    /// <summary>Graceful shutdown isteği var mı kontrol eder; varsa dosyayı siler ve true döner.</summary>
    public static bool ConsumeGracefulShutdownRequest()
    {
        try
        {
            var path = Path.Combine(DataDirectory, ".graceful_exit");
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        }
        catch { return false; }
    }

    /// <summary>Config + parola klasörünü ve içeriğini siler (kaldırma için).</summary>
    public static bool DeleteAllData()
    {
        try
        {
            var dir = DataDirectory;
            if (!Directory.Exists(dir)) return true;
            foreach (var f in Directory.GetFiles(dir))
                try { File.Delete(f); } catch { }
            try { Directory.Delete(dir); } catch { return false; }
            return true;
        }
        catch (Exception ex)
        {
            AppLogger.Log("ConfigManager", ex);
            return false;
        }
    }

    /// <summary>Config dosyasını okur. Yoksa varsayılan döner.</summary>
    public static AppConfig Load()
    {
        var path = ConfigPath;
        if (!File.Exists(path))
            return new AppConfig();

        try
        {
            var json = File.ReadAllText(path);
            var config = JsonSerializer.Deserialize<AppConfig>(json, JsonOptions);
            return config ?? new AppConfig();
        }
        catch (Exception ex)
        {
            AppLogger.Log("ConfigManager", ex);
            return new AppConfig();
        }
    }

    /// <summary>Config dosyasına yazar. Parola koruması form tarafında doğrulanır.</summary>
    /// <returns>Başarılı ise true.</returns>
    public static bool Save(AppConfig config)
    {
        try
        {
            var path = ConfigPath;
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            var json = JsonSerializer.Serialize(config, JsonOptions);
            File.WriteAllText(path, json);
            return true;
        }
        catch (Exception ex)
        {
            AppLogger.Log("ConfigManager", ex);
            return false;
        }
    }
}
