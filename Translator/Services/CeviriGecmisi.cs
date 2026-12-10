using System.Text;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Çeviri geçmişini bellekte tutar; arama, silme, JSON dosyasında saklama ve
/// .txt / .csv olarak dışa aktarma işlemlerini yapar.
/// </summary>
public sealed class CeviriGecmisi
{
    public const int MaksimumKayit = 500;

    private static readonly JsonSerializerOptions JsonAyarlari = new() { WriteIndented = true };

    private readonly List<GecmisKaydi> _kayitlar = new();

    /// <summary>Geçmiş değiştiğinde (ekleme, silme, temizleme, yükleme) tetiklenir.</summary>
    public event EventHandler? Degisti;

    /// <summary>Kayıtlar, en yenisi başta olacak şekilde.</summary>
    public IReadOnlyList<GecmisKaydi> Kayitlar => _kayitlar;

    /// <summary>Uygulamanın geçmişi otomatik sakladığı dosya.</summary>
    public static string VarsayilanDosya => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-Translator",
        "gecmis.json");

    public void Ekle(CeviriSonucu sonuc)
    {
        _kayitlar.Insert(0, GecmisKaydi.Olustur(sonuc));
        if (_kayitlar.Count > MaksimumKayit)
        {
            _kayitlar.RemoveRange(MaksimumKayit, _kayitlar.Count - MaksimumKayit);
        }

        Degisti?.Invoke(this, EventArgs.Empty);
    }

    public void Sil(GecmisKaydi kayit)
    {
        if (_kayitlar.Remove(kayit))
        {
            Degisti?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Kaynak metin, çeviri veya dil adında arama yapar.</summary>
    public IEnumerable<GecmisKaydi> Ara(string? aranan)
    {
        if (string.IsNullOrWhiteSpace(aranan))
        {
            return _kayitlar;
        }

        string a = aranan.Trim();
        return _kayitlar.Where(k =>
            k.KaynakMetin.Contains(a, StringComparison.CurrentCultureIgnoreCase) ||
            k.CevrilenMetin.Contains(a, StringComparison.CurrentCultureIgnoreCase) ||
            k.DilCifti.Contains(a, StringComparison.CurrentCultureIgnoreCase));
    }

    /// <summary>Geçmişi JSON dosyasına yazar (uygulama kapanıp açıldığında geri yüklenir).</summary>
    public void JsonKaydet(string dosya)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dosya))!);
            File.WriteAllText(dosya, JsonSerializer.Serialize(_kayitlar, JsonAyarlari), Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new IOException("Çeviri geçmişi kaydedilemedi: " + ex.Message, ex);
        }
    }

    /// <summary>JSON dosyasından geçmişi yükler. Dosya yoksa geçmiş boş kalır.</summary>
    public void JsonYukle(string dosya)
    {
        if (!File.Exists(dosya))
        {
            return;
        }

        try
        {
            List<GecmisKaydi>? kayitlar = JsonSerializer.Deserialize<List<GecmisKaydi>>(File.ReadAllText(dosya, Encoding.UTF8));
            _kayitlar.Clear();
            if (kayitlar is not null)
            {
                _kayitlar.AddRange(kayitlar.Take(MaksimumKayit));
            }

            Degisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new IOException("Kayıtlı çeviri geçmişi okunamadı: " + ex.Message, ex);
        }
    }

    /// <summary>
    /// Geçmişi kullanıcının seçtiği dosyaya aktarır: .csv (Excel, ; ayraçlı) veya .txt (okunabilir liste).
    /// </summary>
    public void DisaAktar(string dosya)
    {
        if (_kayitlar.Count == 0)
        {
            throw new InvalidOperationException("Kaydedilecek çeviri geçmişi yok.");
        }

        try
        {
            bool csv = string.Equals(Path.GetExtension(dosya), ".csv", StringComparison.OrdinalIgnoreCase);
            using var yazici = new StreamWriter(dosya, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            if (csv)
            {
                yazici.WriteLine("Zaman;Kaynak dil;Hedef dil;Metin;Çeviri");
                foreach (GecmisKaydi k in _kayitlar)
                {
                    yazici.WriteLine(string.Join(';',
                        k.Zaman.ToString("yyyy-MM-dd HH:mm:ss"), CsvHucre(k.KaynakAd), CsvHucre(k.HedefAd),
                        CsvHucre(k.KaynakMetin), CsvHucre(k.CevrilenMetin)));
                }
            }
            else
            {
                yazici.WriteLine("YMH219 - Çok Dilli Sözlük ve Çeviri - Çeviri Geçmişi");
                yazici.WriteLine($"Kayıt zamanı: {DateTime.Now:dd.MM.yyyy HH:mm:ss}   Kayıt sayısı: {_kayitlar.Count}");
                yazici.WriteLine(new string('-', 70));
                foreach (GecmisKaydi k in _kayitlar)
                {
                    yazici.WriteLine($"[{k.Zaman:dd.MM.yyyy HH:mm:ss}] {k.DilCifti}");
                    yazici.WriteLine($"  Metin : {k.KaynakMetin.ReplaceLineEndings(" ")}");
                    yazici.WriteLine($"  Çeviri: {k.CevrilenMetin.ReplaceLineEndings(" ")}");
                    yazici.WriteLine();
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new IOException("Dosya yazılamadı: " + ex.Message, ex);
        }
    }

    private static string CsvHucre(string deger)
    {
        string tekSatir = deger.ReplaceLineEndings(" ");
        return tekSatir.Contains(';') || tekSatir.Contains('"')
            ? "\"" + tekSatir.Replace("\"", "\"\"") + "\""
            : tekSatir;
    }
}
