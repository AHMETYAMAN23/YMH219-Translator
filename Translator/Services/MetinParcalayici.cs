using System.Text;
using System.Text.RegularExpressions;

namespace Translator.Services;

/// <summary>
/// Uzun metni, servisin istek başına kabul ettiği bayt sınırını aşmayacak parçalara böler.
/// Önce satırlara, sonra cümlelere, gerekirse kelimelere göre böler; satır yapısı korunur.
/// </summary>
public static class MetinParcalayici
{
    private static readonly Regex CumleSonu = new(@"(?<=[.!?…;:])\s+", RegexOptions.Compiled);

    /// <summary>
    /// Metni satırlara ve her satırı parçalara böler. Boş satırlar boş liste olarak korunur.
    /// </summary>
    public static IReadOnlyList<IReadOnlyList<string>> Bol(string metin, int maksimumBayt)
    {
        if (maksimumBayt < 16)
        {
            throw new ArgumentOutOfRangeException(nameof(maksimumBayt));
        }

        var satirlar = new List<IReadOnlyList<string>>();
        foreach (string satir in metin.Replace("\r\n", "\n").Split('\n'))
        {
            satirlar.Add(SatiriBol(satir.Trim(), maksimumBayt));
        }

        return satirlar;
    }

    private static IReadOnlyList<string> SatiriBol(string satir, int maksimumBayt)
    {
        var parcalar = new List<string>();
        if (satir.Length == 0)
        {
            return parcalar;
        }

        var birikim = new StringBuilder();
        foreach (string cumle in CumleSonu.Split(satir))
        {
            foreach (string kucukParca in UzunsaBol(cumle, maksimumBayt))
            {
                string aday = birikim.Length == 0 ? kucukParca : birikim + " " + kucukParca;
                if (Bayt(aday) <= maksimumBayt)
                {
                    birikim.Clear().Append(aday);
                }
                else
                {
                    parcalar.Add(birikim.ToString());
                    birikim.Clear().Append(kucukParca);
                }
            }
        }

        if (birikim.Length > 0)
        {
            parcalar.Add(birikim.ToString());
        }

        return parcalar;
    }

    /// <summary>Tek başına sınırı aşan cümleyi kelimelere, gerekirse karakterlere böler.</summary>
    private static IEnumerable<string> UzunsaBol(string cumle, int maksimumBayt)
    {
        if (Bayt(cumle) <= maksimumBayt)
        {
            yield return cumle;
            yield break;
        }

        var birikim = new StringBuilder();
        foreach (string kelime in cumle.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string kalan = kelime;
            while (Bayt(kalan) > maksimumBayt)
            {
                // Çok uzun tek "kelime" (ör. bağlantı): karakter karakter bölünür.
                int uzunluk = kalan.Length;
                while (uzunluk > 1 && Bayt(kalan[..uzunluk]) > maksimumBayt)
                {
                    uzunluk--;
                }

                if (birikim.Length > 0)
                {
                    yield return birikim.ToString();
                    birikim.Clear();
                }

                yield return kalan[..uzunluk];
                kalan = kalan[uzunluk..];
            }

            string aday = birikim.Length == 0 ? kalan : birikim + " " + kalan;
            if (Bayt(aday) <= maksimumBayt)
            {
                birikim.Clear().Append(aday);
            }
            else
            {
                yield return birikim.ToString();
                birikim.Clear().Append(kalan);
            }
        }

        if (birikim.Length > 0)
        {
            yield return birikim.ToString();
        }
    }

    private static int Bayt(string metin) => Encoding.UTF8.GetByteCount(metin);
}
