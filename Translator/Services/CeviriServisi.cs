using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Çeviri servisinin arayüzü. Form yalnızca bu arayüzü bilir; böylece başka bir çeviri
/// API'sine geçmek veya test için sahte bir servis kullanmak kolaylaşır.
/// </summary>
public interface ICeviriServisi
{
    string ServisAdi { get; }

    int MaksimumKarakter { get; }

    Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default);
}

/// <summary>
/// MyMemory (https://mymemory.translated.net) ücretsiz ve anahtarsız çeviri API'si ile çeviri yapar.
/// HttpClient ile asenkron GET isteği gönderir, JSON cevabını System.Text.Json ile çözümler,
/// ağ/servis hatalarını anlaşılır <see cref="CeviriException"/>'a çevirir.
/// </summary>
public sealed class CeviriServisi : ICeviriServisi, IDisposable
{
    public const string VarsayilanAdres = "https://api.mymemory.translated.net/";

    /// <summary>MyMemory tek istekte en fazla 500 bayt kabul eder; güvenlik payı bırakılır.</summary>
    private const int ParcaBaytSiniri = 450;

    private static readonly JsonSerializerOptions JsonAyarlari = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _http;
    private readonly bool _httpBizim;
    private readonly string? _eposta;
    private readonly bool _agDenetimi;

    /// <param name="eposta">İsteğe bağlı: MyMemory'ye bildirilen e-posta günlük sınırı artırır (yerel ayar dosyasından okunur).</param>
    /// <param name="adres">Servis adresi (test için değiştirilebilir).</param>
    /// <param name="zamanAsimi">İstek zaman aşımı (varsayılan 15 sn).</param>
    /// <param name="http">Dışarıdan verilen HttpClient (verilmezse servis kendi nesnesini oluşturur).</param>
    public CeviriServisi(string? eposta = null, string adres = VarsayilanAdres, TimeSpan? zamanAsimi = null, HttpClient? http = null)
    {
        _eposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim();
        _httpBizim = http is null;
        _http = http ?? new HttpClient();
        _http.BaseAddress ??= new Uri(adres);
        _http.Timeout = zamanAsimi ?? TimeSpan.FromSeconds(15);
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
        _agDenetimi = adres == VarsayilanAdres;
    }

    public string ServisAdi => "MyMemory (ücretsiz, anahtarsız)";

    public int MaksimumKarakter => 2000;

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        Dogrula(metin, kaynak, hedef);

        if (_agDenetimi && !NetworkInterface.GetIsNetworkAvailable())
        {
            throw new CeviriException(CeviriHataTuru.BaglantiYok,
                "Bilgisayar herhangi bir ağa bağlı değil. Çeviri için internet bağlantısı gereklidir.");
        }

        var kronometre = Stopwatch.StartNew();
        string dilCifti = $"{kaynak.Kod}|{hedef.Kod}";
        IReadOnlyList<IReadOnlyList<string>> satirlar = MetinParcalayici.Bol(metin, ParcaBaytSiniri);

        var cevrilenSatirlar = new List<string>(satirlar.Count);
        var eslesmeler = new List<double>();
        IReadOnlyList<AlternatifCeviri> alternatifler = Array.Empty<AlternatifCeviri>();
        string? algilananKod = null;
        int parcaSayisi = 0;

        foreach (IReadOnlyList<string> satir in satirlar)
        {
            var cevrilenParcalar = new List<string>(satir.Count);
            foreach (string parca in satir)
            {
                iptal.ThrowIfCancellationRequested();
                MyMemoryYaniti yanit = await IstekGonderAsync(parca, dilCifti, iptal).ConfigureAwait(false);

                cevrilenParcalar.Add(WebUtility.HtmlDecode(yanit.Veri!.CevrilenMetin!).Trim());
                eslesmeler.Add(JsonYardimci.Sayi(yanit.Veri.Eslesme));
                algilananKod ??= yanit.Veri.AlgilananDil;
                parcaSayisi++;

                // Alternatifler (sözlük) yalnızca tek parçalık kısa metinlerde anlamlıdır.
                if (parcaSayisi == 1)
                {
                    alternatifler = AlternatifleriAl(yanit);
                }
            }

            cevrilenSatirlar.Add(string.Join(" ", cevrilenParcalar));
        }

        kronometre.Stop();

        return new CeviriSonucu(
            metin.Trim(),
            string.Join(Environment.NewLine, cevrilenSatirlar).Trim(),
            kaynak,
            hedef,
            kaynak.OtomatikMi ? DilListesi.Bul(algilananKod) : null,
            eslesmeler.Count == 0 ? 0 : eslesmeler.Average(),
            parcaSayisi == 1 ? alternatifler : Array.Empty<AlternatifCeviri>(),
            parcaSayisi,
            kronometre.Elapsed);
    }

    private void Dogrula(string metin, Dil kaynak, Dil hedef)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            throw new CeviriException(CeviriHataTuru.GecersizGirdi, "Çevrilecek bir metin girin.");
        }

        if (metin.Length > MaksimumKarakter)
        {
            throw new CeviriException(CeviriHataTuru.GecersizGirdi,
                $"Metin çok uzun ({metin.Length} karakter). En fazla {MaksimumKarakter} karakter çevrilebilir.");
        }

        if (hedef.OtomatikMi)
        {
            throw new CeviriException(CeviriHataTuru.GecersizGirdi, "Hedef dil olarak belirli bir dil seçin.");
        }

        if (kaynak.Kod == hedef.Kod)
        {
            throw new CeviriException(CeviriHataTuru.GecersizGirdi, "Kaynak ve hedef dil aynı. Farklı bir hedef dil seçin.");
        }
    }

    private async Task<MyMemoryYaniti> IstekGonderAsync(string parca, string dilCifti, CancellationToken iptal)
    {
        string adres = $"get?q={Uri.EscapeDataString(parca)}&langpair={Uri.EscapeDataString(dilCifti)}";
        if (_eposta is not null)
        {
            adres += "&de=" + Uri.EscapeDataString(_eposta);
        }

        HttpResponseMessage cevap;
        try
        {
            cevap = await _http.GetAsync(adres, HttpCompletionOption.ResponseHeadersRead, iptal).ConfigureAwait(false);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            // Kullanıcı iptal etmediyse TaskCanceledException zaman aşımı demektir.
            throw new CeviriException(CeviriHataTuru.ZamanAsimi,
                $"Çeviri servisi {_http.Timeout.TotalSeconds:0} saniye içinde yanıt vermedi (zaman aşımı).", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriException(CeviriHataTuru.BaglantiYok,
                "Çeviri servisine bağlanılamadı. İnternet bağlantısı olmayabilir veya servis şu an erişilemez durumda.", ex);
        }

        using (cevap)
        {
            if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
            {
                throw new CeviriException(CeviriHataTuru.KotaDoldu, "Çok fazla istek gönderildi veya günlük ücretsiz çeviri sınırı doldu.");
            }

            if (!cevap.IsSuccessStatusCode)
            {
                throw new CeviriException(CeviriHataTuru.ServisHatasi,
                    $"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode} {cevap.ReasonPhrase}).");
            }

            MyMemoryYaniti? yanit;
            try
            {
                await using Stream akis = await cevap.Content.ReadAsStreamAsync(iptal).ConfigureAwait(false);
                yanit = await JsonSerializer.DeserializeAsync<MyMemoryYaniti>(akis, JsonAyarlari, iptal).ConfigureAwait(false);
            }
            catch (JsonException ex)
            {
                throw new CeviriException(CeviriHataTuru.GecersizYanit, "Servisten gelen cevap çözümlenemedi (geçersiz JSON).", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriException(CeviriHataTuru.BaglantiYok, "Cevap alınırken bağlantı koptu.", ex);
            }

            return YanitiDenetle(yanit);
        }
    }

    private static MyMemoryYaniti YanitiDenetle(MyMemoryYaniti? yanit)
    {
        string? cevrilen = yanit?.Veri?.CevrilenMetin;
        if (yanit is null || cevrilen is null)
        {
            throw new CeviriException(CeviriHataTuru.GecersizYanit, "Servis cevabında çeviri bulunamadı.");
        }

        if (yanit.KotaDolduMu || cevrilen.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
        {
            throw new CeviriException(CeviriHataTuru.KotaDoldu, "MyMemory günlük ücretsiz çeviri sınırı doldu.");
        }

        if (yanit.DurumKodu != 200)
        {
            string ayrinti = string.IsNullOrWhiteSpace(yanit.AyrintiMetni) ? cevrilen : yanit.AyrintiMetni;
            throw new CeviriException(CeviriHataTuru.ServisHatasi, $"Çeviri servisi isteği reddetti: {ayrinti}");
        }

        return yanit;
    }

    private static IReadOnlyList<AlternatifCeviri> AlternatifleriAl(MyMemoryYaniti yanit)
    {
        if (yanit.Eslesmeler is null)
        {
            return Array.Empty<AlternatifCeviri>();
        }

        return yanit.Eslesmeler
            .Where(e => !string.IsNullOrWhiteSpace(e.Ceviri))
            .Select(e => new AlternatifCeviri(
                WebUtility.HtmlDecode(e.KaynakIfade ?? string.Empty).Trim(),
                WebUtility.HtmlDecode(e.Ceviri!).Trim(),
                (int)JsonYardimci.Sayi(e.Kalite),
                JsonYardimci.Sayi(e.Eslesme),
                JsonYardimci.Metin(e.Olusturan) is { Length: > 0 } olusturan && olusturan.StartsWith("MT", StringComparison.OrdinalIgnoreCase)
                    ? "Makine çevirisi"
                    : "Çeviri belleği"))
            .GroupBy(a => a.Ceviri, StringComparer.CurrentCultureIgnoreCase)
            .Select(g => g.OrderByDescending(a => a.Eslesme).First())
            .OrderByDescending(a => a.Eslesme)
            .ThenByDescending(a => a.Kalite)
            .Take(10)
            .ToList();
    }

    public void Dispose()
    {
        if (_httpBizim)
        {
            _http.Dispose();
        }
    }
}
