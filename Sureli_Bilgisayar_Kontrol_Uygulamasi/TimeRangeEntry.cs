namespace Sureli_Bilgisayar_Kontrol_Uygulamasi;

/// <summary>İzin verilen saat aralığı. Başlangıç ve bitiş "HH:mm" (24 saat).</summary>
public class TimeRangeEntry
{
    public string Start { get; set; } = "";
    public string End { get; set; } = "";

    /// <summary>Geçerli mi (dolu ve parse edilebiliyor).</summary>
    public bool IsValid => TryParse(Start, out _) && TryParse(End, out _);

    public static bool TryParse(string? value, out TimeOnly time)
    {
        time = default;
        if (string.IsNullOrWhiteSpace(value)) return false;
        return TimeOnly.TryParse(value.Trim(), out time);
    }
}
