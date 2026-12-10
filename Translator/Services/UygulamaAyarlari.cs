using System.Text.Json;

namespace Translator.Services;

/// <summary>
/// Kişisel ayarlar. Repoya YÜKLENMEYEN "appsettings.local.json" dosyasından okunur
/// (.gitignore ile hariç tutulur). Dosya yoksa varsayılan ayarlar kullanılır.
/// Örnek içerik için depodaki "appsettings.example.json" dosyasına bakın.
/// </summary>
public sealed class UygulamaAyarlari
{
    public const string DosyaAdi = "appsettings.local.json";

    /// <summary>
    /// İsteğe bağlı. MyMemory'ye e-posta bildirilirse anonim günlük sınır (~5.000 karakter) yaklaşık 50.000 karaktere çıkar.
    /// </summary>
    public string? MyMemoryEposta { get; set; }

    /// <summary>
    /// İsteğe bağlı. Servis adresi (boşsa https://api.mymemory.translated.net/). Bağlantı hatası
    /// davranışını denemek için ulaşılamayan bir adres (ör. http://127.0.0.1:9/) yazılabilir.
    /// </summary>
    public string? ServisAdresi { get; set; }

    public static UygulamaAyarlari Yukle()
    {
        string dosya = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        if (!File.Exists(dosya))
        {
            return new UygulamaAyarlari();
        }

        try
        {
            return JsonSerializer.Deserialize<UygulamaAyarlari>(File.ReadAllText(dosya)) ?? new UygulamaAyarlari();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Bozuk ayar dosyası uygulamayı durdurmaz; varsayılanlarla devam edilir.
            return new UygulamaAyarlari();
        }
    }
}
