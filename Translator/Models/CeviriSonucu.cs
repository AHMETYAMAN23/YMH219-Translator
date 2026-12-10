namespace Translator.Models;

/// <summary>
/// Servisten gelen alternatif çeviri (sözlük / çeviri belleği eşleşmesi).
/// </summary>
public sealed record AlternatifCeviri(string KaynakIfade, string Ceviri, int Kalite, double Eslesme, string Kaynakca)
{
    public string EslesmeMetni => $"%{Eslesme * 100:0}";
}

/// <summary>
/// Bir çeviri isteğinin sonucu.
/// </summary>
public sealed class CeviriSonucu
{
    public CeviriSonucu(
        string kaynakMetin,
        string cevrilenMetin,
        Dil kaynakDil,
        Dil hedefDil,
        Dil? algilananDil,
        double eslesmeOrani,
        IReadOnlyList<AlternatifCeviri> alternatifler,
        int parcaSayisi,
        TimeSpan sure)
    {
        KaynakMetin = kaynakMetin;
        CevrilenMetin = cevrilenMetin;
        KaynakDil = kaynakDil;
        HedefDil = hedefDil;
        AlgilananDil = algilananDil;
        EslesmeOrani = eslesmeOrani;
        Alternatifler = alternatifler;
        ParcaSayisi = parcaSayisi;
        Sure = sure;
        Zaman = DateTime.Now;
    }

    public string KaynakMetin { get; }

    public string CevrilenMetin { get; }

    /// <summary>Kullanıcının seçtiği kaynak dil ("Otomatik algıla" olabilir).</summary>
    public Dil KaynakDil { get; }

    public Dil HedefDil { get; }

    /// <summary>Kaynak "Otomatik algıla" ise servisin algıladığı dil (bilinmiyorsa null).</summary>
    public Dil? AlgilananDil { get; }

    /// <summary>Gerçek kaynak dil: otomatik seçildiyse algılanan dil.</summary>
    public Dil EtkinKaynakDil => KaynakDil.OtomatikMi && AlgilananDil is not null ? AlgilananDil : KaynakDil;

    /// <summary>Servisin verdiği eşleşme/güven oranı (0–1).</summary>
    public double EslesmeOrani { get; }

    public IReadOnlyList<AlternatifCeviri> Alternatifler { get; }

    /// <summary>Uzun metinler servis sınırı nedeniyle parçalara bölünerek çevrilir.</summary>
    public int ParcaSayisi { get; }

    public TimeSpan Sure { get; }

    public DateTime Zaman { get; }
}
