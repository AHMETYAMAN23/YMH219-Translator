namespace Translator.Services;

/// <summary>
/// Çeviri hatasının türü; arayüz bu türe göre farklı ipucu gösterir.
/// </summary>
public enum CeviriHataTuru
{
    GecersizGirdi,
    BaglantiYok,
    ZamanAsimi,
    KotaDoldu,
    ServisHatasi,
    GecersizYanit,
}

/// <summary>
/// Kullanıcıya gösterilebilecek, Türkçe mesajlı çeviri hatası.
/// </summary>
public sealed class CeviriException : Exception
{
    public CeviriException(CeviriHataTuru tur, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        Tur = tur;
    }

    public CeviriHataTuru Tur { get; }

    /// <summary>Hata türüne göre kullanıcıya önerilen çözüm.</summary>
    public string Ipucu => Tur switch
    {
        CeviriHataTuru.BaglantiYok => "İnternet bağlantınızı kontrol edip tekrar deneyin.",
        CeviriHataTuru.ZamanAsimi => "Servis yavaş yanıt veriyor; biraz sonra tekrar deneyin.",
        CeviriHataTuru.KotaDoldu => "Ücretsiz günlük çeviri sınırı doldu; yarın tekrar deneyin veya README'deki e-posta ayarını kullanın.",
        CeviriHataTuru.GecersizGirdi => "Metni ve seçili dilleri kontrol edin.",
        _ => "Bir süre sonra tekrar deneyin.",
    };
}
