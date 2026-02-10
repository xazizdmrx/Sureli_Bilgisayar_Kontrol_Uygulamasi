using System.Security.Cryptography;
using System.Text;

namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>
/// Config değiştirmek için gereken uygulama parolası.
/// Parola hash'lenerek saklanır; yönetici hesabı gerekmez.
/// </summary>
public static class AppPassword
{
    private const int SaltLength = 16;
    private const int HashLength = 32;
    private const int Iterations = 350000;

    /// <summary>Parola dosyasının tam yolu (config ile aynı klasör).</summary>
    public static string PasswordFilePath
    {
        get
        {
            var dir = Path.GetDirectoryName(ConfigManager.ConfigPath);
            return Path.Combine(dir ?? "", ".pwd");
        }
    }

    /// <summary>Parola tanımlı mı?</summary>
    public static bool IsSet()
    {
        var path = PasswordFilePath;
        return File.Exists(path) && new FileInfo(path).Length > 0;
    }

    /// <summary>Yeni parola belirler (ilk kurulum). Salt + PBKDF2 hash yazar.</summary>
    /// <returns>Klasör yazılamıyorsa false.</returns>
    public static bool Set(string password)
    {
        if (string.IsNullOrEmpty(password)) return false;
        var dir = Path.GetDirectoryName(PasswordFilePath);
        if (string.IsNullOrEmpty(dir)) return false;
        try
        {
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }
        catch { return false; }

        try
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltLength);
            byte[] hash = DeriveKey(password, salt);
            byte[] data = new byte[SaltLength + HashLength];
            Buffer.BlockCopy(salt, 0, data, 0, SaltLength);
            Buffer.BlockCopy(hash, 0, data, SaltLength, HashLength);
            File.WriteAllBytes(PasswordFilePath, data);
            return true;
        }
        catch (Exception ex)
        {
            AppLogger.Log("AppPassword", ex);
            return false;
        }
    }

    /// <summary>Girilen parolanın doğruluğunu kontrol eder.</summary>
    public static bool Verify(string password)
    {
        if (string.IsNullOrEmpty(password) || !IsSet()) return false;
        try
        {
            byte[] data = File.ReadAllBytes(PasswordFilePath);
            if (data.Length != SaltLength + HashLength) return false;
            byte[] salt = new byte[SaltLength];
            byte[] storedHash = new byte[HashLength];
            Buffer.BlockCopy(data, 0, salt, 0, SaltLength);
            Buffer.BlockCopy(data, SaltLength, storedHash, 0, HashLength);
            byte[] computed = DeriveKey(password, salt);
            return CryptographicOperations.FixedTimeEquals(storedHash, computed);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Mevcut parola ile yeni parola belirler.</summary>
    public static bool Change(string currentPassword, string newPassword)
    {
        if (!Verify(currentPassword) || string.IsNullOrEmpty(newPassword)) return false;
        return Set(newPassword);
    }

    private static byte[] DeriveKey(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashLength);
    }
}
