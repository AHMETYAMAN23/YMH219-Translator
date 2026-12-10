using System.Globalization;
using System.Speech.Synthesis;

namespace Translator.Services;

/// <summary>
/// Çevrilen metni Windows'un yüklü sesleriyle (System.Speech) sesli okur.
/// Hedef dile uygun bir ses yüklüyse onu seçer, yoksa varsayılan sesi kullanır.
/// </summary>
public sealed class SesliOkuyucu : IDisposable
{
    private SpeechSynthesizer? _sentezleyici;
    private string? _varsayilanSes;

    /// <summary>Okuma başladığında (true) veya bittiğinde/durdurulduğunda (false) tetiklenir.</summary>
    public event EventHandler<bool>? DurumDegisti;

    public bool OkuyorMu { get; private set; }

    /// <summary>
    /// Metni okumaya başlar. Hedef dil için yüklü ses yoksa, kullanılan sesi belirten bir uyarı döndürür.
    /// </summary>
    /// <exception cref="InvalidOperationException">Ses çıkışı veya yüklü ses yoksa.</exception>
    public string? Oku(string metin, string dilKodu)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            throw new InvalidOperationException("Okunacak çeviri yok.");
        }

        SpeechSynthesizer sentezleyici = Hazirla();
        Durdur();

        string anaDil = dilKodu.Split('-')[0];
        InstalledVoice? uygun = sentezleyici.GetInstalledVoices()
            .Where(v => v.Enabled)
            .FirstOrDefault(v => string.Equals(v.VoiceInfo.Culture.TwoLetterISOLanguageName, anaDil, StringComparison.OrdinalIgnoreCase));

        string? uyari = null;
        if (uygun is not null)
        {
            sentezleyici.SelectVoice(uygun.VoiceInfo.Name);
        }
        else
        {
            if (_varsayilanSes is not null)
            {
                sentezleyici.SelectVoice(_varsayilanSes);
            }

            string dilAdi = DilAdi(anaDil);
            uyari = $"Bilgisayarda {dilAdi} ses paketi yüklü değil; metin \"{sentezleyici.Voice.Name}\" sesiyle okunuyor (telaffuz hatalı olabilir).";
        }

        try
        {
            sentezleyici.SetOutputToDefaultAudioDevice();
            OkuyorMu = true;
            DurumDegisti?.Invoke(this, true);
            sentezleyici.SpeakAsync(metin);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            OkuyorMu = false;
            DurumDegisti?.Invoke(this, false);
            throw new InvalidOperationException("Ses çıkışına erişilemedi. Hoparlör/kulaklık bağlı mı?", ex);
        }

        return uyari;
    }

    public void Durdur()
    {
        if (_sentezleyici is not null && OkuyorMu)
        {
            _sentezleyici.SpeakAsyncCancelAll();
        }
    }

    private SpeechSynthesizer Hazirla()
    {
        if (_sentezleyici is not null)
        {
            return _sentezleyici;
        }

        try
        {
            var sentezleyici = new SpeechSynthesizer();
            if (sentezleyici.GetInstalledVoices().Count == 0)
            {
                sentezleyici.Dispose();
                throw new InvalidOperationException("Bilgisayarda yüklü metin okuma (TTS) sesi bulunamadı.");
            }

            sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;
            _varsayilanSes = sentezleyici.Voice.Name;
            _sentezleyici = sentezleyici;
            return sentezleyici;
        }
        catch (PlatformNotSupportedException ex)
        {
            throw new InvalidOperationException("Sesli okuma bu sistemde desteklenmiyor.", ex);
        }
    }

    private void Sentezleyici_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
    {
        OkuyorMu = false;
        DurumDegisti?.Invoke(this, false);
    }

    private static string DilAdi(string kod)
    {
        try
        {
            return CultureInfo.GetCultureInfo(kod).DisplayName;
        }
        catch (CultureNotFoundException)
        {
            return kod;
        }
    }

    public void Dispose()
    {
        if (_sentezleyici is not null)
        {
            _sentezleyici.SpeakCompleted -= Sentezleyici_SpeakCompleted;
            _sentezleyici.SpeakAsyncCancelAll();
            _sentezleyici.Dispose();
            _sentezleyici = null;
        }
    }
}
