using System.Diagnostics;

namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

static class Program
{
    private const string WatchdogArg = "--watchdog";

    [STAThread]
    static void Main(string[] args)
    {
        // Watchdog modu: ana process sonlanınca uygulamayı yeniden başlat (kapatılmasını zorlaştırır)
        if (args.Length >= 1 && args[0].Equals(WatchdogArg, StringComparison.OrdinalIgnoreCase))
        {
            RunWatchdog(args);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.SetHighDpiMode(HighDpiMode.SystemAware);

        // İsteğe bağlı: ana uygulama başlarken watchdog process'i başlat
        StartWatchdogIfRequested();

        Application.Run(new Form1());
    }

    /// <summary>
    /// Watchdog: verilen PID sonlanana kadar bekle, sonra exe'yi yeniden başlat.
    /// Çağrı: --watchdog &lt;parentPid&gt;
    /// </summary>
    private static void RunWatchdog(string[] args)
    {
        if (args.Length < 2 || !int.TryParse(args[1], out int parentPid))
            return;

        try
        {
            var parent = Process.GetProcessById(parentPid);
            parent.WaitForExit();
        }
        catch
        {
            // Process zaten yok
        }

        // Yönetici parolası ile kapatıldıysa yeniden başlatma
        if (ConfigManager.ConsumeGracefulShutdownRequest())
            return;

        try
        {
            var exe = Application.ExecutablePath;
            if (string.IsNullOrEmpty(exe)) return;
            Process.Start(new ProcessStartInfo
            {
                FileName = exe,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            AppLogger.Log("Watchdog", ex);
        }
    }

    /// <summary>
    /// Ana uygulama process'ini izleyecek watchdog'u aynı exe ile --watchdog &lt;currentPid&gt; olarak başlatır.
    /// Böylece kullanıcı sadece ana uygulamayı kapatırsa watchdog yeniden başlatır.
    /// </summary>
    private static void StartWatchdogIfRequested()
    {
        try
        {
            var exe = Application.ExecutablePath;
            if (string.IsNullOrEmpty(exe)) return;
            int currentPid = Environment.ProcessId;
            Process.Start(new ProcessStartInfo
            {
                FileName = exe,
                Arguments = $"{WatchdogArg} {currentPid}",
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }
        catch
        {
            // Watchdog başlatılamazsa sessizce devam et
        }
    }
}
