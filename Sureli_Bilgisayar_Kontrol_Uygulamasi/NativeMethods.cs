using System.Runtime.InteropServices;

namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Kritik Windows API P/Invoke tanımları.
/// - GetLastInputInfo: Kullanıcı son girdi zamanı (idle süresi hesabı)
/// - GetTickCount64: Sistem açılışından beri geçen ms (saat tespiti)
/// - LockWorkStation: Oturumu kilitle
/// - ExitWindowsEx: Oturumu kapat / yeniden başlat
/// - WTSGetActiveConsoleSessionId: Aktif konsol oturum ID
/// </summary>
internal static partial class NativeMethods
{
    private const string User32 = "user32.dll";
    private const string Kernel32 = "kernel32.dll";

    #region Last Input (Idle süresi)

    [StructLayout(LayoutKind.Sequential)]
    public struct LASTINPUTINFO
    {
        public uint cbSize;
        public uint dwTime;
    }

    /// <summary>
    /// Son kullanıcı girdisinden (klavye/fare) bu yana geçen süreyi verir.
    /// Idle süresi = GetTickCount64() - (dwTime); dwTime tick cinsinden.
    /// </summary>
    [LibraryImport(User32, SetLastError = false)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool GetLastInputInfo(ref LASTINPUTINFO plii);

    #endregion

    #region Tick count (saat tespiti)

    /// <summary>
    /// Sistem açılışından beri geçen milisaniye. Saat değişikliği tespitinde kullanılır.
    /// </summary>
    [LibraryImport(Kernel32, SetLastError = false)]
    public static partial ulong GetTickCount64();

    #endregion

    #region Oturum kilitle / kapat

    /// <summary>
    /// İş istasyonunu (oturumu) kilitler. Kullanıcı şifre ile tekrar girer.
    /// </summary>
    [LibraryImport(User32, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool LockWorkStation();

    /// <summary>
    /// Oturumu kapatır veya sistemi kapatır.
    /// EWX_LOGOFF = 0x00, EWX_SHUTDOWN = 0x01, EWX_REBOOT = 0x02, EWX_FORCE = 0x04
    /// </summary>
    [LibraryImport(User32, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool ExitWindowsEx(uint uFlags, uint dwReason);

    public const uint EWX_LOGOFF = 0x00;
    public const uint EWX_FORCE = 0x04;

    #endregion

    #region İsteğe bağlı: Oturum bilgisi (hedef kullanıcı kontrolü)

    [LibraryImport(Kernel32, SetLastError = false)]
    public static partial uint WTSGetActiveConsoleSessionId();

    #endregion
}
