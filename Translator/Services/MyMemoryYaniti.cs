using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Translator.Services;

/// <summary>
/// MyMemory API'sinin JSON cevabının bu uygulamada kullanılan kısmı.
/// Örnek: {"responseData":{"translatedText":"Merhaba","match":0.99},"responseStatus":200,"matches":[...]}
/// Bazı alanlar servis tarafından bazen sayı, bazen metin olarak gönderildiği için JsonElement kullanılır.
/// </summary>
internal sealed class MyMemoryYaniti
{
    [JsonPropertyName("responseData")]
    public YanitVerisi? Veri { get; set; }

    [JsonPropertyName("responseStatus")]
    public JsonElement Durum { get; set; }

    [JsonPropertyName("responseDetails")]
    public JsonElement Ayrinti { get; set; }

    [JsonPropertyName("quotaFinished")]
    public JsonElement KotaBitti { get; set; }

    [JsonPropertyName("matches")]
    public List<EslesmeVerisi>? Eslesmeler { get; set; }

    public int DurumKodu => (int)JsonYardimci.Sayi(Durum, 0);

    public string AyrintiMetni => JsonYardimci.Metin(Ayrinti);

    public bool KotaDolduMu => KotaBitti.ValueKind == JsonValueKind.True;
}

internal sealed class YanitVerisi
{
    [JsonPropertyName("translatedText")]
    public string? CevrilenMetin { get; set; }

    [JsonPropertyName("match")]
    public JsonElement Eslesme { get; set; }

    [JsonPropertyName("detectedLanguage")]
    public string? AlgilananDil { get; set; }
}

internal sealed class EslesmeVerisi
{
    [JsonPropertyName("segment")]
    public string? KaynakIfade { get; set; }

    [JsonPropertyName("translation")]
    public string? Ceviri { get; set; }

    [JsonPropertyName("quality")]
    public JsonElement Kalite { get; set; }

    [JsonPropertyName("match")]
    public JsonElement Eslesme { get; set; }

    [JsonPropertyName("created-by")]
    public JsonElement Olusturan { get; set; }
}

/// <summary>
/// Türü değişebilen JSON alanlarını güvenle okumak için yardımcılar.
/// </summary>
internal static class JsonYardimci
{
    public static double Sayi(JsonElement eleman, double varsayilan = 0)
    {
        return eleman.ValueKind switch
        {
            JsonValueKind.Number => eleman.GetDouble(),
            JsonValueKind.String when double.TryParse(eleman.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double deger) => deger,
            _ => varsayilan,
        };
    }

    public static string Metin(JsonElement eleman)
    {
        return eleman.ValueKind switch
        {
            JsonValueKind.String => eleman.GetString() ?? string.Empty,
            JsonValueKind.Number => eleman.GetRawText(),
            _ => string.Empty,
        };
    }
}
