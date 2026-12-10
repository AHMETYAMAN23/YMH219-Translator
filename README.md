# YMH219 – Çok Dilli Sözlük ve Çeviri Uygulaması (API)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Kullanıcının girdiği metni, bir çeviri web servisine (**MyMemory API**) bağlanarak 20 dil arasında çeviren bir Windows Forms uygulamasıdır. İstek **HttpClient** ile **asenkron** (async/await) gönderilir, böylece cevap beklenirken arayüz donmaz. Servisten dönen **JSON** cevabı `System.Text.Json` ile çözümlenir. Ağ veya servis hatalarında uygulama kapanmaz, pencerede anlaşılır bir hata mesajı gösterilir.

## Kullanılan Servis: MyMemory (ücretsiz, anahtarsız)

| | |
|---|---|
| Servis | [MyMemory Translated](https://mymemory.translated.net/doc/spec.php) – `GET https://api.mymemory.translated.net/get?q=METİN&langpair=en|tr` |
| Neden bu servis? | Ücretsiz, **API anahtarı gerektirmiyor**, JSON döndürüyor, `autodetect` ile kaynak dili otomatik algılayabiliyor ve çeviri belleğinden alternatif çeviriler veriyor. |
| Sınırlar | İstek başına en fazla 500 bayt (uygulama uzun metni otomatik böler), anonim kullanımda günde yaklaşık 5.000 karakter. |
| API anahtarı | Kullanılmadı, bu yüzden kaynak kodda veya depoda gizli bilgi **yok**. |

İsteğe bağlı yerel ayar: Günlük sınırı artırmak için MyMemory'ye bir e-posta adresi bildirilebilir. Bu kişisel bilgi koda yazılmaz. `Translator/appsettings.example.json` dosyası `Translator/appsettings.local.json` adıyla kopyalanıp doldurulur. Bu dosya **`.gitignore` ile repodan hariç tutulur** ve derlemede uygulamanın yanına kopyalanır.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | `net8.0-windows` |
| Windows Forms | TextBox, ComboBox, Button, ListView, MenuStrip, StatusStrip (Marquee ilerleme çubuğu) |
| `System.Net.Http.HttpClient` | Web API'ye asenkron GET isteği, 15 sn zaman aşımı, iptal (`CancellationToken`) |
| `System.Text.Json` | JSON cevabının `[JsonPropertyName]` ile işaretli sınıflara çözümlenmesi, geçmişin JSON olarak saklanması |
| async / await | İstek sürerken arayüz donmaz; kullanıcı isteği iptal edebilir |
| **NuGet: `System.Speech` 8.0.0** | Çevrilen metni sesli okuma (Windows'a yüklü seslerle) |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 (17.8+, ".NET masaüstü geliştirme" iş yükü) veya .NET 8 SDK, **internet bağlantısı**.

```bash
git clone https://github.com/AHMETYAMAN23/YMH219-Translator.git
```

`Translator.sln` dosyasını Visual Studio ile açıp **F5** ile çalıştırın ya da:

```bash
dotnet run --project Translator/Translator.csproj
```

## Kullanım

1. **Kaynak dil** ve **hedef dil** seçin (kaynakta "Otomatik algıla" da seçilebilir) veya **Diller → Hızlı dil seçimi** menüsünden hazır bir dil çifti seçin.
2. Metni sol kutuya yazın, **Çevir** butonuna basın veya **Ctrl+Enter** kısayolunu kullanın.
3. Çeviri sağ kutuda görünür. Altında eşleşme oranı ve (otomatik seçildiyse) algılanan dil yazar.
4. **⇄** butonu (veya **Ctrl+D**) dilleri ve metinleri yer değiştirir.
5. **Sözlük / alternatif çeviriler** listesinde servisin önerdiği diğer çeviriler bulunur; çift tıklanan alternatif kullanılır.
6. **Kopyala** butonu çeviriyi panoya alır, **🔊 Sesli Oku** butonu çeviriyi seslendirir.
7. **Çeviri geçmişi** otomatik tutulur ve uygulama yeniden açıldığında geri gelir. Geçmişte arama yapılabilir; çift tıklanan kayıt geri yüklenir; **Dosyaya Kaydet...** ile `.txt` veya `.csv` olarak kaydedilir.

## Özellikler

**Asgari gereksinimler**
- Kaynak ve hedef dil seçimi (ComboBox), metin girişi (TextBox).
- API'ye **asenkron** istek ve çevirinin arayüzde gösterilmesi. İstek sürerken buton "Çevriliyor..." olur, ilerleme çubuğu döner, **İsteği İptal Et** aktifleşir. Pencere donmaz.
- Kullanılan API (MyMemory, anahtarsız) README'de belirtildi.
- **Hata yönetimi:** internet yok / servise ulaşılamıyor, zaman aşımı, günlük kota doldu, servis hata kodu, bozuk JSON, boş metin, çok uzun metin, aynı kaynak-hedef dil gibi durumlarda kırmızı uyarı satırında anlaşılır bir mesaj ve çözüm önerisi gösterilir. Uygulama kapanmaz.
- Çeviri işlemi ayrı bir servis sınıfında: **`CeviriServisi`** (`ICeviriServisi` arayüzünü uygular).

**İsteğe bağlı geliştirmeler (hepsi yapıldı)**
- **Çeviri geçmişini tutma ve listeleme:** zaman, dil çifti, metin, çeviri; arama, seçili kaydı silme, tümünü temizleme, çift tıklayınca geri yükleme. Geçmiş `%LOCALAPPDATA%\YMH219-Translator\gecmis.json` dosyasında saklanır.
- **Geçmişi dosyaya kaydetme:** `.txt` (okunabilir liste) veya `.csv` (Excel).
- **Hazır dil listesi (menü):** 20 dil + "Otomatik algıla", **Diller → Hızlı dil seçimi** menüsünde 8 hazır dil çifti.
- **Çevrilen metni sesli okutma:** `System.Speech`. Hedef dile uygun ses yüklüyse o seçilir, yoksa kullanıcı uyarılır.

**Ek olarak**
- Uzun metinler (en fazla 2.000 karakter) servis sınırına uygun parçalara bölünerek çevrilir; satır yapısı korunur.
- Servisin çeviri belleğinden gelen **alternatif çeviriler** (sözlük görünümü).
- Karakter sayacı, panoya kopyalama, klavye kısayolları (Ctrl+Enter, Ctrl+D, Ctrl+S).

## Ekran Görüntüleri

Çeviri, alternatif çeviriler (sözlük) ve çeviri geçmişi:

![Çeviri ve geçmiş](docs/screenshots/01-ceviri-sozluk.png)

Servise ulaşılamadığında (çevrimdışı) gösterilen hata mesajı:

![Bağlantı hatası](docs/screenshots/02-baglanti-hatasi.png)

> İkinci görüntü için bilgisayarın internet bağlantısı kesilmedi. Yerel ayar dosyasında servis adresi geçici olarak ulaşılamayan bir adrese (`http://127.0.0.1:9/`) yönlendirildi. Uygulama bu durumda internet yokken aldığı hatanın aynısını (`HttpRequestException`) alır ve aynı mesajı gösterir. Bilgisayar hiçbir ağa bağlı değilse uygulama istek göndermeden "ağa bağlı değil" uyarısı verir.

## Proje Yapısı ve Sınıf Tasarımı

```
Translator/
├── Program.cs
├── MainForm.cs                    Arayüz: dil seçimi, asenkron çeviri, alternatifler, geçmiş, sesli okuma
├── appsettings.example.json       Yerel ayar örneği (gerçek ayar dosyası repoya yüklenmez)
├── Models/
│   ├── Dil.cs                     Dil (record) + DilListesi: hazır diller ve hızlı dil çiftleri
│   ├── CeviriSonucu.cs            Çeviri sonucu + AlternatifCeviri (record)
│   └── GecmisKaydi.cs             Geçmişteki bir kayıt (JSON'a yazılabilir)
└── Services/
    ├── CeviriServisi.cs           ICeviriServisi + MyMemory uygulaması: HttpClient, JSON, hata yönetimi
    ├── MyMemoryYaniti.cs          API'nin JSON cevabını karşılayan sınıflar ([JsonPropertyName])
    ├── MetinParcalayici.cs        Uzun metni 450 baytlık parçalara bölme
    ├── CeviriException.cs         Hata türü (enum) + Türkçe mesaj ve çözüm önerisi
    ├── CeviriGecmisi.cs           Geçmiş: ekle, sil, ara, JSON kaydet/yükle, .txt/.csv dışa aktar
    ├── SesliOkuyucu.cs            System.Speech ile sesli okuma
    └── UygulamaAyarlari.cs        .gitignore'daki appsettings.local.json dosyasından yerel ayarlar
```

- **Kapsülleme ve soyutlama:** Form, MyMemory'yi veya HttpClient'ı tanımaz. Yalnızca `ICeviriServisi.CevirAsync(...)` metodunu çağırır. Başka bir çeviri API'sine geçmek için yeni bir sınıfın bu arayüzü uygulaması yeterlidir; form, servisi yapıcı metotla alır.
- **Asenkron akış:** `await _servis.CevirAsync(...)` çağrısı sırasında arayüz iş parçacığı serbest kalır. Servis içinde `ConfigureAwait(false)` kullanılır. İptal için `CancellationTokenSource` kullanılır.
- **Hata yönetimi:** `HttpRequestException` → bağlantı yok, `TaskCanceledException` (kullanıcı iptal etmediyse) → zaman aşımı, HTTP 429 veya `quotaFinished` → kota doldu, `JsonException` → geçersiz cevap. Hepsi `CeviriException` olarak forma ulaşır ve formdaki uyarı satırında gösterilir.
- **JSON:** MyMemory bazı alanları bazen sayı, bazen metin olarak gönderdiği için (`"quality": "74"` veya `70`) bu alanlar `JsonElement` olarak okunur ve güvenli biçimde çevrilir. HTML karakter kodları (`&#39;`) `WebUtility.HtmlDecode` ile çözülür.
- **Kaynak yönetimi:** `HttpClient`, `SpeechSynthesizer` ve `CancellationTokenSource` `IDisposable` deseniyle serbest bırakılır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama **internet bağlantısı** gerektirir. Çevrimdışıyken yalnızca geçmişteki çeviriler görüntülenebilir.
- MyMemory'nin ücretsiz anonim kullanımında günlük yaklaşık 5.000 karakter sınırı vardır. Sınır dolunca uygulama bunu bildirir.
- Çeviri kalitesi servise bağlıdır. "Alternatif çeviriler" MyMemory'nin topluluk çeviri belleğinden geldiği için bazen alakasız veya biçimsiz öneriler içerebilir.
- Uzun metinler cümle sınırlarından bölünerek ayrı ayrı çevrildiği için, parçalar arasındaki bağlam kaybolabilir.
- Sesli okuma Windows'a yüklü seslere bağlıdır. Örneğin bilgisayarda Türkçe masaüstü sesi yoksa Türkçe metin İngilizce sesle (hatalı telaffuzla) okunur ve uygulama bunu uyarı olarak gösterir. Türkçe ses için Windows **Ayarlar → Zaman ve dil → Konuşma** bölümünden ses paketi eklenebilir.
- Geçmiş en fazla 500 kayıt tutar; daha eskileri silinir.

## Öğrenci Bilgileri

- **Ad Soyad:** Ahmet Yaman
- **Öğrenci No:** 250541014
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
