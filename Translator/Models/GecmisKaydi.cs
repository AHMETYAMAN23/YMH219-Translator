namespace Translator.Models;

/// <summary>
/// Çeviri geçmişindeki bir kayıt. JSON dosyasına yazılıp okunabilmesi için sade özelliklerden oluşur.
/// </summary>
public sealed class GecmisKaydi
{
    public DateTime Zaman { get; set; }

    public string KaynakKod { get; set; } = string.Empty;

    public string KaynakAd { get; set; } = string.Empty;

    public string HedefKod { get; set; } = string.Empty;

    public string HedefAd { get; set; } = string.Empty;

    public string KaynakMetin { get; set; } = string.Empty;

    public string CevrilenMetin { get; set; } = string.Empty;

    public string DilCifti => $"{KaynakAd} → {HedefAd}";

    public static GecmisKaydi Olustur(CeviriSonucu sonuc)
    {
        Dil kaynak = sonuc.EtkinKaynakDil;
        return new GecmisKaydi
        {
            Zaman = sonuc.Zaman,
            KaynakKod = kaynak.Kod,
            KaynakAd = kaynak.Ad,
            HedefKod = sonuc.HedefDil.Kod,
            HedefAd = sonuc.HedefDil.Ad,
            KaynakMetin = sonuc.KaynakMetin,
            CevrilenMetin = sonuc.CevrilenMetin,
        };
    }
}
