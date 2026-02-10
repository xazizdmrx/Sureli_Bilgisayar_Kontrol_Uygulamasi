using System.Runtime.InteropServices;

namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Günlük süre limiti dolduğunda oturumu kilitle veya kapatır.
/// LockWorkStation / ExitWindowsEx kullanır.
/// </summary>
public static class SessionEnforcer
{
    /// <summary>
    /// Yapılandırmaya göre oturumu kilitle veya kapat.
    /// </summary>
    /// <param name="actionOnLimit">"Lock" veya "LogOff"</param>
    /// <returns>İşlem başarılı ise true.</returns>
    public static bool Enforce(string actionOnLimit)
    {
        var action = (actionOnLimit ?? "Lock").Trim();
        if (action.Equals("LogOff", StringComparison.OrdinalIgnoreCase))
            return LogOff();
        return LockWorkstation();
    }

    /// <summary>İş istasyonunu kilitler (LockWorkStation).</summary>
    public static bool LockWorkstation()
    {
        try
        {
            bool ok = NativeMethods.LockWorkStation();
            if (!ok)
                AppLogger.Log("SessionEnforcer", $"LockWorkStation başarısız: {Marshal.GetLastWin32Error()}");
            return ok;
        }
        catch (Exception ex)
        {
            AppLogger.Log("SessionEnforcer", ex);
            return false;
        }
    }

    /// <summary>Oturumu kapatır (ExitWindowsEx EWX_LOGOFF | EWX_FORCE).</summary>
    public static bool LogOff()
    {
        try
        {
            const uint flags = NativeMethods.EWX_LOGOFF | NativeMethods.EWX_FORCE;
            bool ok = NativeMethods.ExitWindowsEx(flags, 0);
            if (!ok)
                AppLogger.Log("SessionEnforcer", $"ExitWindowsEx başarısız: {Marshal.GetLastWin32Error()}");
            return ok;
        }
        catch (Exception ex)
        {
            AppLogger.Log("SessionEnforcer", ex);
            return false;
        }
    }
}
