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

    /// <summary>Config dosyasının tam yolu.</summary>
    public static string ConfigPath
    {
        get
        {
            var programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            var dir = Path.Combine(programData, "SureliBilgisayarKontrol");
            if (!Directory.Exists(dir))
            {
                try { Directory.CreateDirectory(dir); } catch { /* ignore */ }
            }
            return Path.Combine(dir, "appsettings.json");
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
