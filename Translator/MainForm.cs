using Translator.Models;
using Translator.Services;

namespace Translator;

/// <summary>
/// Ana pencere: dil seçimi, metin girişi, asenkron çeviri, alternatif çeviriler,
/// çeviri geçmişi ve sesli okuma. Çeviri işinin kendisi <see cref="ICeviriServisi"/>'ndedir.
/// </summary>
public partial class MainForm : Form
{
    private static readonly Color MesajNormalArka = Color.FromArgb(235, 240, 248);
    private static readonly Color MesajNormalYazi = Color.FromArgb(55, 65, 81);
    private static readonly Color MesajHataArka = Color.FromArgb(254, 226, 226);
    private static readonly Color MesajHataYazi = Color.FromArgb(153, 27, 27);
    private static readonly Color MesajBasariArka = Color.FromArgb(220, 252, 231);
    private static readonly Color MesajBasariYazi = Color.FromArgb(22, 101, 52);
    private static readonly Color CevirRenk = Color.FromArgb(37, 99, 235);
    private static readonly Color PasifRenk = Color.FromArgb(148, 163, 184);

    private readonly ICeviriServisi _servis;
    private readonly CeviriGecmisi _gecmis = new();
    private readonly SesliOkuyucu _okuyucu = new();

    private CancellationTokenSource? _iptal;
    private CeviriSonucu? _sonSonuc;
    private bool _cevriliyor;

    /// <summary>Varsayılan olarak MyMemory servisi kullanılır.</summary>
    public MainForm()
        : this(VarsayilanServisiOlustur())
    {
    }

    /// <summary>Servis dışarıdan verilebilir (ör. farklı bir API veya test için).</summary>
    public MainForm(ICeviriServisi servis)
    {
        _servis = servis;
        InitializeComponent();

        cmbKaynak.Items.AddRange(DilListesi.KaynakDiller.Cast<object>().ToArray());
        cmbHedef.Items.AddRange(DilListesi.Diller.Cast<object>().ToArray());
        cmbKaynak.SelectedItem = DilListesi.Ingilizce;
        cmbHedef.SelectedItem = DilListesi.Turkce;
        txtKaynak.MaxLength = _servis.MaksimumKarakter;
        lblServis.Text = "Servis: " + _servis.ServisAdi;

        HizliDilMenusunuOlustur();
        _gecmis.Degisti += Gecmis_Degisti;
        _okuyucu.DurumDegisti += Okuyucu_DurumDegisti;
        txtKaynak_TextChanged(this, EventArgs.Empty);
    }

    private static ICeviriServisi VarsayilanServisiOlustur()
    {
        UygulamaAyarlari ayarlar = UygulamaAyarlari.Yukle();
        string adres = Uri.TryCreate(ayarlar.ServisAdresi, UriKind.Absolute, out Uri? uri)
            ? uri.ToString()
            : CeviriServisi.VarsayilanAdres;
        return new CeviriServisi(ayarlar.MyMemoryEposta, adres);
    }

    private Dil? KaynakDil => cmbKaynak.SelectedItem as Dil;

    private Dil? HedefDil => cmbHedef.SelectedItem as Dil;

    // ---------------------------------------------------------------- Açılış / kapanış

    private void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            _gecmis.JsonYukle(CeviriGecmisi.VarsayilanDosya);
        }
        catch (IOException ex)
        {
            MesajGoster(ex.Message, MesajTuru.Hata);
        }

        GecmisiListele();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        _okuyucu.Durdur();
    }

    // ---------------------------------------------------------------- Çeviri

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        await CevirAsync();
    }

    private void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnCevir.PerformClick();
        }
    }

    /// <summary>
    /// Çeviriyi servis üzerinden asenkron yapar. İstek sürerken arayüz donmaz:
    /// kullanıcı yazmaya devam edebilir veya isteği iptal edebilir.
    /// </summary>
    private async Task CevirAsync()
    {
        if (_cevriliyor || KaynakDil is not { } kaynak || HedefDil is not { } hedef)
        {
            return;
        }

        string metin = txtKaynak.Text;
        _iptal?.Dispose();
        _iptal = new CancellationTokenSource();

        CeviriDurumu(true);
        MesajGoster($"{kaynak.Ad} → {hedef.Ad} çevriliyor... (istek sürerken pencere kullanılabilir)", MesajTuru.Normal);

        try
        {
            CeviriSonucu sonuc = await _servis.CevirAsync(metin, kaynak, hedef, _iptal.Token);
            SonucuGoster(sonuc);
            _gecmis.Ekle(sonuc);
            GecmisiKaydet();
        }
        catch (CeviriException ex)
        {
            MesajGoster($"{ex.Message}  {ex.Ipucu}", MesajTuru.Hata);
            lblDurum.Text = "Çeviri yapılamadı";
            if (ex.Tur == CeviriHataTuru.GecersizGirdi)
            {
                txtKaynak.Focus();
            }
        }
        catch (OperationCanceledException)
        {
            MesajGoster("Çeviri isteği iptal edildi.", MesajTuru.Normal);
            lblDurum.Text = "İptal edildi";
        }
        finally
        {
            CeviriDurumu(false);
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        _iptal?.Cancel();
    }

    private void SonucuGoster(CeviriSonucu sonuc)
    {
        _sonSonuc = sonuc;
        txtHedef.Text = sonuc.CevrilenMetin;

        string algilanan = sonuc.KaynakDil.OtomatikMi
            ? $" • algılanan: {sonuc.AlgilananDil?.Ad ?? "bilinmiyor"}"
            : string.Empty;
        lblBilgi.Text = $"Eşleşme %{sonuc.EslesmeOrani * 100:0}{algilanan}";

        lvAlternatif.BeginUpdate();
        lvAlternatif.Items.Clear();
        foreach (AlternatifCeviri alt in sonuc.Alternatifler)
        {
            lvAlternatif.Items.Add(new ListViewItem(new[] { alt.Ceviri, alt.KaynakIfade, alt.EslesmeMetni, alt.Kaynakca })
            {
                Tag = alt,
                ToolTipText = $"{alt.KaynakIfade} → {alt.Ceviri}",
            });
        }

        lvAlternatif.EndUpdate();

        string parca = sonuc.ParcaSayisi > 1 ? $" Uzun metin {sonuc.ParcaSayisi} parçada çevrildi." : string.Empty;
        string alternatif = sonuc.Alternatifler.Count > 0 ? $" {sonuc.Alternatifler.Count} alternatif bulundu." : string.Empty;
        MesajGoster($"Çeviri tamamlandı ({sonuc.EtkinKaynakDil.Ad} → {sonuc.HedefDil.Ad}, {sonuc.Sure.TotalSeconds:0.0} sn).{parca}{alternatif}", MesajTuru.Basari);
        lblDurum.Text = $"Son çeviri: {sonuc.Zaman:HH:mm:ss}";
    }

    private void CeviriDurumu(bool cevriliyor)
    {
        _cevriliyor = cevriliyor;
        btnCevir.Enabled = !cevriliyor;
        btnCevir.BackColor = cevriliyor ? PasifRenk : CevirRenk;
        btnCevir.Text = cevriliyor ? "Çevriliyor..." : "Çevir  (Ctrl+Enter)";
        btnIptal.Enabled = cevriliyor;
        prgIstek.Visible = cevriliyor;
        if (cevriliyor)
        {
            lblDurum.Text = "İstek gönderildi, cevap bekleniyor...";
        }

        ButonlariGuncelle();
    }

    // ---------------------------------------------------------------- Dil seçimi

    private void HizliDilMenusunuOlustur()
    {
        foreach ((Dil kaynak, Dil hedef) in DilListesi.HizliCiftler)
        {
            var oge = new ToolStripMenuItem($"{kaynak.Ad} → {hedef.Ad}") { Tag = (kaynak, hedef) };
            oge.Click += HizliCift_Click;
            mnuHizliCiftler.DropDownItems.Add(oge);
        }
    }

    private void HizliCift_Click(object? sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem { Tag: ValueTuple<Dil, Dil> cift })
        {
            cmbKaynak.SelectedItem = cift.Item1;
            cmbHedef.SelectedItem = cift.Item2;
            MesajGoster($"Dil çifti seçildi: {cift.Item1.Ad} → {cift.Item2.Ad}", MesajTuru.Normal);
        }
    }

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        if (_cevriliyor || KaynakDil is not { } kaynak || HedefDil is not { } hedef)
        {
            return;
        }

        Dil? yeniHedef = kaynak.OtomatikMi ? _sonSonuc?.AlgilananDil : kaynak;
        if (yeniHedef is null)
        {
            MesajGoster("Kaynak dil \"Otomatik algıla\" iken diller değiştirilemez; önce bir çeviri yapın veya kaynak dili seçin.", MesajTuru.Hata);
            return;
        }

        cmbKaynak.SelectedItem = hedef;
        cmbHedef.SelectedItem = yeniHedef;

        // Çeviri varsa metinler de yer değiştirir (ters yönde çeviri için kolaylık).
        if (txtHedef.TextLength > 0)
        {
            string eskiCeviri = txtHedef.Text;
            txtHedef.Text = txtKaynak.Text;
            txtKaynak.Text = eskiCeviri;
        }
    }

    private void Dil_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ButonlariGuncelle();
    }

    // ---------------------------------------------------------------- Metin alanları

    private void txtKaynak_TextChanged(object? sender, EventArgs e)
    {
        int uzunluk = txtKaynak.TextLength;
        lblKarakter.Text = $"{uzunluk} / {_servis.MaksimumKarakter} karakter";
        lblKarakter.ForeColor = uzunluk >= _servis.MaksimumKarakter ? Color.Firebrick : Color.DimGray;
        ButonlariGuncelle();
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        _okuyucu.Durdur();
        txtKaynak.Clear();
        txtHedef.Clear();
        lblBilgi.Text = string.Empty;
        lvAlternatif.Items.Clear();
        _sonSonuc = null;
        MesajGoster("Metin alanları temizlendi.", MesajTuru.Normal);
        txtKaynak.Focus();
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtHedef.TextLength == 0)
        {
            return;
        }

        try
        {
            Clipboard.SetText(txtHedef.Text);
            lblDurum.Text = "Çeviri panoya kopyalandı";
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            MesajGoster("Pano şu an başka bir uygulama tarafından kullanılıyor; tekrar deneyin.", MesajTuru.Hata);
        }
    }

    private void lvAlternatif_DoubleClick(object? sender, EventArgs e)
    {
        if (lvAlternatif.SelectedItems.Count == 1 && lvAlternatif.SelectedItems[0].Tag is AlternatifCeviri alt)
        {
            txtHedef.Text = alt.Ceviri;
            lblDurum.Text = "Alternatif çeviri seçildi";
        }
    }

    // ---------------------------------------------------------------- Sesli okuma

    private void btnSesliOku_Click(object? sender, EventArgs e)
    {
        if (txtHedef.TextLength == 0 || HedefDil is not { } hedef)
        {
            return;
        }

        try
        {
            string? uyari = _okuyucu.Oku(txtHedef.Text, hedef.Kod);
            MesajGoster(uyari ?? $"Çeviri sesli okunuyor ({hedef.Ad}).", uyari is null ? MesajTuru.Normal : MesajTuru.Hata);
        }
        catch (InvalidOperationException ex)
        {
            MesajGoster(ex.Message, MesajTuru.Hata);
        }
    }

    private void btnSesDurdur_Click(object? sender, EventArgs e)
    {
        _okuyucu.Durdur();
    }

    private void Okuyucu_DurumDegisti(object? sender, bool okuyor)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(() => Okuyucu_DurumDegisti(sender, okuyor));
            return;
        }

        lblDurum.Text = okuyor ? "Sesli okunuyor..." : "Hazır";
        ButonlariGuncelle();
    }

    // ---------------------------------------------------------------- Geçmiş

    private void Gecmis_Degisti(object? sender, EventArgs e)
    {
        GecmisiListele();
    }

    private void txtAra_TextChanged(object? sender, EventArgs e)
    {
        GecmisiListele();
    }

    private void GecmisiListele()
    {
        List<GecmisKaydi> kayitlar = _gecmis.Ara(txtAra.Text).ToList();

        lvGecmis.BeginUpdate();
        lvGecmis.Items.Clear();
        foreach (GecmisKaydi kayit in kayitlar)
        {
            string zaman = kayit.Zaman.Date == DateTime.Today ? kayit.Zaman.ToString("HH:mm:ss") : kayit.Zaman.ToString("dd.MM HH:mm");
            lvGecmis.Items.Add(new ListViewItem(new[]
            {
                zaman,
                $"{kayit.KaynakKod} → {kayit.HedefKod}",
                kayit.KaynakMetin.ReplaceLineEndings(" "),
                kayit.CevrilenMetin.ReplaceLineEndings(" "),
            })
            {
                Tag = kayit,
                ToolTipText = $"{kayit.DilCifti}\n{kayit.KaynakMetin}\n→ {kayit.CevrilenMetin}",
            });
        }

        lvGecmis.EndUpdate();

        lblGecmisSayi.Text = string.IsNullOrWhiteSpace(txtAra.Text)
            ? $"{_gecmis.Kayitlar.Count} kayıt"
            : $"{kayitlar.Count} / {_gecmis.Kayitlar.Count} kayıt";
        ButonlariGuncelle();
    }

    private void lvGecmis_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ButonlariGuncelle();
    }

    private void lvGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (_cevriliyor || SeciliGecmisKaydi() is not { } kayit)
        {
            return;
        }

        cmbKaynak.SelectedItem = DilListesi.Bul(kayit.KaynakKod) ?? DilListesi.Otomatik;
        cmbHedef.SelectedItem = DilListesi.Bul(kayit.HedefKod) ?? DilListesi.Turkce;
        txtKaynak.Text = kayit.KaynakMetin;
        txtHedef.Text = kayit.CevrilenMetin;
        lvAlternatif.Items.Clear();
        lblBilgi.Text = $"Geçmişten: {kayit.Zaman:dd.MM.yyyy HH:mm}";
        MesajGoster("Geçmişteki çeviri geri yüklendi.", MesajTuru.Normal);
    }

    private void btnGecmisSil_Click(object? sender, EventArgs e)
    {
        if (SeciliGecmisKaydi() is { } kayit)
        {
            _gecmis.Sil(kayit);
            GecmisiKaydet();
        }
    }

    private void btnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Kayitlar.Count == 0)
        {
            return;
        }

        DialogResult cevap = MessageBox.Show(this,
            $"{_gecmis.Kayitlar.Count} kayıtlık çeviri geçmişi silinsin mi?",
            "Geçmişi temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap == DialogResult.Yes)
        {
            _gecmis.Temizle();
            GecmisiKaydet();
        }
    }

    private void btnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Kayitlar.Count == 0)
        {
            MesajGoster("Kaydedilecek çeviri geçmişi yok.", MesajTuru.Hata);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Çeviri geçmişini kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt|CSV dosyası (Excel) (*.csv)|*.csv",
            FileName = $"ceviri-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _gecmis.DisaAktar(dialog.FileName);
            MesajGoster($"Geçmiş kaydedildi: {dialog.FileName}", MesajTuru.Basari);
        }
        catch (Exception ex) when (ex is IOException or InvalidOperationException)
        {
            MesajGoster(ex.Message, MesajTuru.Hata);
        }
    }

    /// <summary>Geçmiş her değişiklikte yerel dosyaya yazılır; uygulama yeniden açıldığında geri yüklenir.</summary>
    private void GecmisiKaydet()
    {
        try
        {
            _gecmis.JsonKaydet(CeviriGecmisi.VarsayilanDosya);
        }
        catch (IOException ex)
        {
            lblDurum.Text = ex.Message;
        }
    }

    private GecmisKaydi? SeciliGecmisKaydi()
    {
        return lvGecmis.SelectedItems.Count == 1 ? lvGecmis.SelectedItems[0].Tag as GecmisKaydi : null;
    }

    // ---------------------------------------------------------------- Menü

    private void mnuCikis_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void mnuHakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this,
            "YMH219 Nesne Tabanlı Programlama — Çok Dilli Sözlük ve Çeviri\n\n" +
            $"Çeviri servisi: {_servis.ServisAdi}\nhttps://mymemory.translated.net\n\n" +
            "HttpClient + async/await + System.Text.Json + System.Speech",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ---------------------------------------------------------------- Yardımcılar

    private enum MesajTuru
    {
        Normal,
        Basari,
        Hata,
    }

    private void MesajGoster(string mesaj, MesajTuru tur)
    {
        (Color arka, Color yazi, string onEk) = tur switch
        {
            MesajTuru.Hata => (MesajHataArka, MesajHataYazi, "⚠ "),
            MesajTuru.Basari => (MesajBasariArka, MesajBasariYazi, "✓ "),
            _ => (MesajNormalArka, MesajNormalYazi, string.Empty),
        };

        pnlMesaj.BackColor = arka;
        lblMesaj.ForeColor = yazi;
        lblMesaj.Text = onEk + mesaj;
    }

    private void ButonlariGuncelle()
    {
        bool cevirilebilir = !_cevriliyor && txtKaynak.TextLength > 0 && KaynakDil is not null && HedefDil is not null;
        btnCevir.Enabled = cevirilebilir;
        btnCevir.BackColor = cevirilebilir ? CevirRenk : PasifRenk;

        bool ceviriVar = txtHedef.TextLength > 0;
        btnKopyala.Enabled = ceviriVar;
        btnSesliOku.Enabled = ceviriVar && !_okuyucu.OkuyorMu;
        btnSesDurdur.Enabled = _okuyucu.OkuyorMu;
        btnDegistir.Enabled = !_cevriliyor;
        btnGecmisSil.Enabled = lvGecmis.SelectedItems.Count == 1;
        btnGecmisTemizle.Enabled = _gecmis.Kayitlar.Count > 0;
        btnGecmisKaydet.Enabled = _gecmis.Kayitlar.Count > 0;
    }
}
