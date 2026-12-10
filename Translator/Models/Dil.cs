namespace Translator.Models;

/// <summary>
/// Çeviride kullanılan bir dil: ISO kodu (ör. "tr") ve Türkçe adı (ör. "Türkçe").
/// </summary>
public sealed record Dil(string Kod, string Ad)
{
    /// <summary>Kaynak dilin servis tarafından algılanacağını belirten özel kod.</summary>
    public const string OtomatikKod = "autodetect";

    public bool OtomatikMi => Kod == OtomatikKod;

    /// <summary>ComboBox ve listelerde dilin adı görünür.</summary>
    public override string ToString() => Ad;
}

/// <summary>
/// Uygulamadaki hazır dil listesi ve sık kullanılan dil çiftleri.
/// </summary>
public static class DilListesi
{
    public static readonly Dil Otomatik = new(Dil.OtomatikKod, "Otomatik algıla");
    public static readonly Dil Turkce = new("tr", "Türkçe");
    public static readonly Dil Ingilizce = new("en", "İngilizce");
    public static readonly Dil Almanca = new("de", "Almanca");
    public static readonly Dil Fransizca = new("fr", "Fransızca");
    public static readonly Dil Ispanyolca = new("es", "İspanyolca");
    public static readonly Dil Arapca = new("ar", "Arapça");
    public static readonly Dil Rusca = new("ru", "Rusça");

    /// <summary>Hedef dil olarak seçilebilen diller (alfabetik).</summary>
    public static IReadOnlyList<Dil> Diller { get; } = new List<Dil>
    {
        Almanca,
        Arapca,
        new("az", "Azerbaycanca"),
        new("bg", "Bulgarca"),
        new("zh-CN", "Çince (Basitleştirilmiş)"),
        new("fa", "Farsça"),
        new("nl", "Felemenkçe"),
        Fransizca,
        new("ko", "Korece"),
        Ingilizce,
        Ispanyolca,
        new("sv", "İsveççe"),
        new("it", "İtalyanca"),
        new("ja", "Japonca"),
        new("pl", "Lehçe"),
        new("pt", "Portekizce"),
        Rusca,
        Turkce,
        new("uk", "Ukraynaca"),
        new("el", "Yunanca"),
    };

    /// <summary>Kaynak dil olarak seçilebilenler: "Otomatik algıla" + tüm diller.</summary>
    public static IReadOnlyList<Dil> KaynakDiller { get; } = new[] { Otomatik }.Concat(Diller).ToList();

    /// <summary>Menüdeki "hızlı seçim" dil çiftleri.</summary>
    public static IReadOnlyList<(Dil Kaynak, Dil Hedef)> HizliCiftler { get; } = new List<(Dil, Dil)>
    {
        (Ingilizce, Turkce),
        (Turkce, Ingilizce),
        (Almanca, Turkce),
        (Turkce, Almanca),
        (Fransizca, Turkce),
        (Ispanyolca, Turkce),
        (Arapca, Turkce),
        (Otomatik, Turkce),
    };

    /// <summary>Koduna göre dili bulur (büyük/küçük harf ve "en-GB" gibi bölge eki önemsiz).</summary>
    public static Dil? Bul(string? kod)
    {
        if (string.IsNullOrWhiteSpace(kod))
        {
            return null;
        }

        Dil? tam = KaynakDiller.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
        if (tam is not null)
        {
            return tam;
        }

        string anaKod = kod.Split('-')[0];
        return Diller.FirstOrDefault(d => string.Equals(d.Kod.Split('-')[0], anaKod, StringComparison.OrdinalIgnoreCase));
    }
}
