namespace Translator;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _iptal?.Dispose();
            _okuyucu.Dispose();
            (_servis as IDisposable)?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        menuStrip = new MenuStrip();
        mnuDosya = new ToolStripMenuItem();
        mnuGecmisKaydet = new ToolStripMenuItem();
        mnuAyrac1 = new ToolStripSeparator();
        mnuCikis = new ToolStripMenuItem();
        mnuDiller = new ToolStripMenuItem();
        mnuHizliCiftler = new ToolStripMenuItem();
        mnuAyrac2 = new ToolStripSeparator();
        mnuDilDegistir = new ToolStripMenuItem();
        mnuYardim = new ToolStripMenuItem();
        mnuHakkinda = new ToolStripMenuItem();
        lblKaynakDil = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new Button();
        lblHedefDil = new Label();
        cmbHedef = new ComboBox();
        btnCevir = new Button();
        btnIptal = new Button();
        txtKaynak = new TextBox();
        lblKarakter = new Label();
        btnTemizle = new Button();
        txtHedef = new TextBox();
        lblBilgi = new Label();
        btnKopyala = new Button();
        btnSesliOku = new Button();
        btnSesDurdur = new Button();
        pnlMesaj = new Panel();
        lblMesaj = new Label();
        grpAlternatif = new GroupBox();
        lvAlternatif = new ListView();
        colAltCeviri = new ColumnHeader();
        colAltKaynak = new ColumnHeader();
        colAltEslesme = new ColumnHeader();
        colAltTur = new ColumnHeader();
        grpGecmis = new GroupBox();
        txtAra = new TextBox();
        lblGecmisSayi = new Label();
        lvGecmis = new ListView();
        colGecSaat = new ColumnHeader();
        colGecDiller = new ColumnHeader();
        colGecMetin = new ColumnHeader();
        colGecCeviri = new ColumnHeader();
        btnGecmisKaydet = new Button();
        btnGecmisSil = new Button();
        btnGecmisTemizle = new Button();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        prgIstek = new ToolStripProgressBar();
        lblServis = new ToolStripStatusLabel();
        menuStrip.SuspendLayout();
        pnlMesaj.SuspendLayout();
        grpAlternatif.SuspendLayout();
        grpGecmis.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip
        //
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuDiller, mnuYardim });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1060, 24);
        menuStrip.TabIndex = 0;
        //
        // mnuDosya
        //
        mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuGecmisKaydet, mnuAyrac1, mnuCikis });
        mnuDosya.Name = "mnuDosya";
        mnuDosya.Text = "&Dosya";
        //
        // mnuGecmisKaydet
        //
        mnuGecmisKaydet.Name = "mnuGecmisKaydet";
        mnuGecmisKaydet.ShortcutKeys = Keys.Control | Keys.S;
        mnuGecmisKaydet.Text = "Geçmişi Dosyaya &Kaydet...";
        mnuGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // mnuCikis
        //
        mnuCikis.Name = "mnuCikis";
        mnuCikis.Text = "Çı&kış";
        mnuCikis.Click += mnuCikis_Click;
        //
        // mnuDiller
        //
        mnuDiller.DropDownItems.AddRange(new ToolStripItem[] { mnuHizliCiftler, mnuAyrac2, mnuDilDegistir });
        mnuDiller.Name = "mnuDiller";
        mnuDiller.Text = "D&iller";
        //
        // mnuHizliCiftler
        //
        mnuHizliCiftler.Name = "mnuHizliCiftler";
        mnuHizliCiftler.Text = "Hızlı dil seçimi";
        //
        // mnuDilDegistir
        //
        mnuDilDegistir.Name = "mnuDilDegistir";
        mnuDilDegistir.ShortcutKeys = Keys.Control | Keys.D;
        mnuDilDegistir.Text = "Kaynak ve Hedef Dili &Değiştir";
        mnuDilDegistir.Click += btnDegistir_Click;
        //
        // mnuYardim
        //
        mnuYardim.DropDownItems.AddRange(new ToolStripItem[] { mnuHakkinda });
        mnuYardim.Name = "mnuYardim";
        mnuYardim.Text = "&Yardım";
        //
        // mnuHakkinda
        //
        mnuHakkinda.Name = "mnuHakkinda";
        mnuHakkinda.Text = "&Hakkında";
        mnuHakkinda.Click += mnuHakkinda_Click;
        //
        // lblKaynakDil
        //
        lblKaynakDil.AutoSize = true;
        lblKaynakDil.Location = new Point(12, 32);
        lblKaynakDil.Name = "lblKaynakDil";
        lblKaynakDil.Size = new Size(64, 15);
        lblKaynakDil.TabIndex = 1;
        lblKaynakDil.Text = "Kaynak dil";
        //
        // cmbKaynak
        //
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Font = new Font("Segoe UI", 11.25F);
        cmbKaynak.Location = new Point(12, 50);
        cmbKaynak.MaxDropDownItems = 16;
        cmbKaynak.Name = "cmbKaynak";
        cmbKaynak.Size = new Size(300, 28);
        cmbKaynak.TabIndex = 2;
        cmbKaynak.SelectedIndexChanged += Dil_SelectedIndexChanged;
        //
        // btnDegistir
        //
        btnDegistir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDegistir.Location = new Point(320, 48);
        btnDegistir.Name = "btnDegistir";
        btnDegistir.Size = new Size(48, 32);
        btnDegistir.TabIndex = 3;
        btnDegistir.Text = "⇄";
        btnDegistir.UseVisualStyleBackColor = true;
        btnDegistir.Click += btnDegistir_Click;
        //
        // lblHedefDil
        //
        lblHedefDil.AutoSize = true;
        lblHedefDil.Location = new Point(376, 32);
        lblHedefDil.Name = "lblHedefDil";
        lblHedefDil.Size = new Size(56, 15);
        lblHedefDil.TabIndex = 4;
        lblHedefDil.Text = "Hedef dil";
        //
        // cmbHedef
        //
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Font = new Font("Segoe UI", 11.25F);
        cmbHedef.Location = new Point(376, 50);
        cmbHedef.MaxDropDownItems = 16;
        cmbHedef.Name = "cmbHedef";
        cmbHedef.Size = new Size(300, 28);
        cmbHedef.TabIndex = 5;
        cmbHedef.SelectedIndexChanged += Dil_SelectedIndexChanged;
        //
        // btnCevir
        //
        btnCevir.BackColor = Color.FromArgb(37, 99, 235);
        btnCevir.FlatAppearance.BorderSize = 0;
        btnCevir.FlatStyle = FlatStyle.Flat;
        btnCevir.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
        btnCevir.ForeColor = Color.White;
        btnCevir.Location = new Point(700, 42);
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(200, 38);
        btnCevir.TabIndex = 6;
        btnCevir.Text = "Çevir  (Ctrl+Enter)";
        btnCevir.UseVisualStyleBackColor = false;
        btnCevir.Click += btnCevir_Click;
        //
        // btnIptal
        //
        btnIptal.Enabled = false;
        btnIptal.Location = new Point(908, 42);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(140, 38);
        btnIptal.TabIndex = 7;
        btnIptal.Text = "İsteği İptal Et";
        btnIptal.UseVisualStyleBackColor = true;
        btnIptal.Click += btnIptal_Click;
        //
        // txtKaynak
        //
        txtKaynak.Font = new Font("Segoe UI", 12F);
        txtKaynak.Location = new Point(12, 90);
        txtKaynak.MaxLength = 2000;
        txtKaynak.Multiline = true;
        txtKaynak.Name = "txtKaynak";
        txtKaynak.PlaceholderText = "Çevrilecek metni buraya yazın...";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.Size = new Size(510, 240);
        txtKaynak.TabIndex = 8;
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        txtKaynak.KeyDown += txtKaynak_KeyDown;
        //
        // lblKarakter
        //
        lblKarakter.ForeColor = Color.DimGray;
        lblKarakter.Location = new Point(12, 338);
        lblKarakter.Name = "lblKarakter";
        lblKarakter.Size = new Size(200, 20);
        lblKarakter.TabIndex = 9;
        lblKarakter.Text = "0 / 2000 karakter";
        //
        // btnTemizle
        //
        btnTemizle.Location = new Point(422, 334);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(100, 28);
        btnTemizle.TabIndex = 10;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // txtHedef
        //
        txtHedef.BackColor = Color.FromArgb(244, 247, 252);
        txtHedef.Font = new Font("Segoe UI", 12F);
        txtHedef.Location = new Point(538, 90);
        txtHedef.Multiline = true;
        txtHedef.Name = "txtHedef";
        txtHedef.PlaceholderText = "Çeviri burada görünecek.";
        txtHedef.ReadOnly = true;
        txtHedef.ScrollBars = ScrollBars.Vertical;
        txtHedef.Size = new Size(510, 240);
        txtHedef.TabIndex = 11;
        //
        // lblBilgi
        //
        lblBilgi.AutoEllipsis = true;
        lblBilgi.ForeColor = Color.DimGray;
        lblBilgi.Location = new Point(538, 338);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(192, 20);
        lblBilgi.TabIndex = 12;
        //
        // btnKopyala
        //
        btnKopyala.Enabled = false;
        btnKopyala.Location = new Point(734, 334);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(90, 28);
        btnKopyala.TabIndex = 13;
        btnKopyala.Text = "Kopyala";
        btnKopyala.UseVisualStyleBackColor = true;
        btnKopyala.Click += btnKopyala_Click;
        //
        // btnSesliOku
        //
        btnSesliOku.Enabled = false;
        btnSesliOku.Location = new Point(830, 334);
        btnSesliOku.Name = "btnSesliOku";
        btnSesliOku.Size = new Size(118, 28);
        btnSesliOku.TabIndex = 14;
        btnSesliOku.Text = "🔊 Sesli Oku";
        btnSesliOku.UseVisualStyleBackColor = true;
        btnSesliOku.Click += btnSesliOku_Click;
        //
        // btnSesDurdur
        //
        btnSesDurdur.Enabled = false;
        btnSesDurdur.Location = new Point(954, 334);
        btnSesDurdur.Name = "btnSesDurdur";
        btnSesDurdur.Size = new Size(94, 28);
        btnSesDurdur.TabIndex = 15;
        btnSesDurdur.Text = "■ Durdur";
        btnSesDurdur.UseVisualStyleBackColor = true;
        btnSesDurdur.Click += btnSesDurdur_Click;
        //
        // pnlMesaj
        //
        pnlMesaj.BackColor = Color.FromArgb(235, 240, 248);
        pnlMesaj.Controls.Add(lblMesaj);
        pnlMesaj.Location = new Point(12, 368);
        pnlMesaj.Name = "pnlMesaj";
        pnlMesaj.Size = new Size(1036, 42);
        pnlMesaj.TabIndex = 16;
        //
        // lblMesaj
        //
        lblMesaj.AutoEllipsis = true;
        lblMesaj.Dock = DockStyle.Fill;
        lblMesaj.Font = new Font("Segoe UI", 9.75F);
        lblMesaj.ForeColor = Color.FromArgb(55, 65, 81);
        lblMesaj.Name = "lblMesaj";
        lblMesaj.Padding = new Padding(10, 0, 10, 0);
        lblMesaj.TabIndex = 0;
        lblMesaj.Text = "İpucu: Kaynak ve hedef dili seçin, metni yazın ve Çevir'e basın.";
        lblMesaj.TextAlign = ContentAlignment.MiddleLeft;
        //
        // grpAlternatif
        //
        grpAlternatif.Controls.Add(lvAlternatif);
        grpAlternatif.Location = new Point(12, 418);
        grpAlternatif.Name = "grpAlternatif";
        grpAlternatif.Size = new Size(510, 262);
        grpAlternatif.TabIndex = 17;
        grpAlternatif.TabStop = false;
        grpAlternatif.Text = "Sözlük / alternatif çeviriler (çift tıklayınca kullanılır)";
        //
        // lvAlternatif
        //
        lvAlternatif.Columns.AddRange(new ColumnHeader[] { colAltCeviri, colAltKaynak, colAltEslesme, colAltTur });
        lvAlternatif.FullRowSelect = true;
        lvAlternatif.GridLines = true;
        lvAlternatif.Location = new Point(10, 22);
        lvAlternatif.MultiSelect = false;
        lvAlternatif.Name = "lvAlternatif";
        lvAlternatif.ShowItemToolTips = true;
        lvAlternatif.Size = new Size(490, 230);
        lvAlternatif.TabIndex = 0;
        lvAlternatif.UseCompatibleStateImageBehavior = false;
        lvAlternatif.View = View.Details;
        lvAlternatif.DoubleClick += lvAlternatif_DoubleClick;
        //
        // colAltCeviri
        //
        colAltCeviri.Text = "Çeviri";
        colAltCeviri.Width = 170;
        //
        // colAltKaynak
        //
        colAltKaynak.Text = "Kaynak ifade";
        colAltKaynak.Width = 150;
        //
        // colAltEslesme
        //
        colAltEslesme.Text = "Eşleşme";
        colAltEslesme.TextAlign = HorizontalAlignment.Right;
        colAltEslesme.Width = 62;
        //
        // colAltTur
        //
        colAltTur.Text = "Kaynak";
        colAltTur.Width = 100;
        //
        // grpGecmis
        //
        grpGecmis.Controls.Add(txtAra);
        grpGecmis.Controls.Add(lblGecmisSayi);
        grpGecmis.Controls.Add(lvGecmis);
        grpGecmis.Controls.Add(btnGecmisKaydet);
        grpGecmis.Controls.Add(btnGecmisSil);
        grpGecmis.Controls.Add(btnGecmisTemizle);
        grpGecmis.Location = new Point(538, 418);
        grpGecmis.Name = "grpGecmis";
        grpGecmis.Size = new Size(510, 262);
        grpGecmis.TabIndex = 18;
        grpGecmis.TabStop = false;
        grpGecmis.Text = "Çeviri geçmişi (çift tıklayınca geri yüklenir)";
        //
        // txtAra
        //
        txtAra.Location = new Point(10, 22);
        txtAra.Name = "txtAra";
        txtAra.PlaceholderText = "Geçmişte ara...";
        txtAra.Size = new Size(300, 23);
        txtAra.TabIndex = 0;
        txtAra.TextChanged += txtAra_TextChanged;
        //
        // lblGecmisSayi
        //
        lblGecmisSayi.ForeColor = Color.DimGray;
        lblGecmisSayi.Location = new Point(320, 25);
        lblGecmisSayi.Name = "lblGecmisSayi";
        lblGecmisSayi.Size = new Size(180, 18);
        lblGecmisSayi.TabIndex = 1;
        lblGecmisSayi.Text = "0 kayıt";
        lblGecmisSayi.TextAlign = ContentAlignment.MiddleRight;
        //
        // lvGecmis
        //
        lvGecmis.Columns.AddRange(new ColumnHeader[] { colGecSaat, colGecDiller, colGecMetin, colGecCeviri });
        lvGecmis.FullRowSelect = true;
        lvGecmis.GridLines = true;
        lvGecmis.Location = new Point(10, 52);
        lvGecmis.MultiSelect = false;
        lvGecmis.Name = "lvGecmis";
        lvGecmis.ShowItemToolTips = true;
        lvGecmis.Size = new Size(490, 166);
        lvGecmis.TabIndex = 2;
        lvGecmis.UseCompatibleStateImageBehavior = false;
        lvGecmis.View = View.Details;
        lvGecmis.SelectedIndexChanged += lvGecmis_SelectedIndexChanged;
        lvGecmis.DoubleClick += lvGecmis_DoubleClick;
        //
        // colGecSaat
        //
        colGecSaat.Text = "Zaman";
        colGecSaat.Width = 82;
        //
        // colGecDiller
        //
        colGecDiller.Text = "Diller";
        colGecDiller.Width = 70;
        //
        // colGecMetin
        //
        colGecMetin.Text = "Metin";
        colGecMetin.Width = 160;
        //
        // colGecCeviri
        //
        colGecCeviri.Text = "Çeviri";
        colGecCeviri.Width = 160;
        //
        // btnGecmisKaydet
        //
        btnGecmisKaydet.Location = new Point(10, 224);
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisKaydet.Size = new Size(170, 30);
        btnGecmisKaydet.TabIndex = 3;
        btnGecmisKaydet.Text = "Dosyaya Kaydet...";
        btnGecmisKaydet.UseVisualStyleBackColor = true;
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // btnGecmisSil
        //
        btnGecmisSil.Enabled = false;
        btnGecmisSil.Location = new Point(250, 224);
        btnGecmisSil.Name = "btnGecmisSil";
        btnGecmisSil.Size = new Size(120, 30);
        btnGecmisSil.TabIndex = 4;
        btnGecmisSil.Text = "Seçileni Sil";
        btnGecmisSil.UseVisualStyleBackColor = true;
        btnGecmisSil.Click += btnGecmisSil_Click;
        //
        // btnGecmisTemizle
        //
        btnGecmisTemizle.Location = new Point(376, 224);
        btnGecmisTemizle.Name = "btnGecmisTemizle";
        btnGecmisTemizle.Size = new Size(124, 30);
        btnGecmisTemizle.TabIndex = 5;
        btnGecmisTemizle.Text = "Tümünü Temizle";
        btnGecmisTemizle.UseVisualStyleBackColor = true;
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, prgIstek, lblServis });
        statusStrip.Location = new Point(0, 690);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1060, 22);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 19;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(760, 17);
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // prgIstek
        //
        prgIstek.MarqueeAnimationSpeed = 30;
        prgIstek.Name = "prgIstek";
        prgIstek.Size = new Size(120, 16);
        prgIstek.Style = ProgressBarStyle.Marquee;
        prgIstek.Visible = false;
        //
        // lblServis
        //
        lblServis.Name = "lblServis";
        lblServis.Size = new Size(160, 17);
        lblServis.Text = "Servis: -";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1060, 712);
        Controls.Add(grpGecmis);
        Controls.Add(grpAlternatif);
        Controls.Add(pnlMesaj);
        Controls.Add(btnSesDurdur);
        Controls.Add(btnSesliOku);
        Controls.Add(btnKopyala);
        Controls.Add(lblBilgi);
        Controls.Add(txtHedef);
        Controls.Add(btnTemizle);
        Controls.Add(lblKarakter);
        Controls.Add(txtKaynak);
        Controls.Add(btnIptal);
        Controls.Add(btnCevir);
        Controls.Add(cmbHedef);
        Controls.Add(lblHedefDil);
        Controls.Add(btnDegistir);
        Controls.Add(cmbKaynak);
        Controls.Add(lblKaynakDil);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MainMenuStrip = menuStrip;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — Çok Dilli Sözlük ve Çeviri";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        pnlMesaj.ResumeLayout(false);
        grpAlternatif.ResumeLayout(false);
        grpGecmis.ResumeLayout(false);
        grpGecmis.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuDosya;
    private ToolStripMenuItem mnuGecmisKaydet;
    private ToolStripSeparator mnuAyrac1;
    private ToolStripMenuItem mnuCikis;
    private ToolStripMenuItem mnuDiller;
    private ToolStripMenuItem mnuHizliCiftler;
    private ToolStripSeparator mnuAyrac2;
    private ToolStripMenuItem mnuDilDegistir;
    private ToolStripMenuItem mnuYardim;
    private ToolStripMenuItem mnuHakkinda;
    private Label lblKaynakDil;
    private ComboBox cmbKaynak;
    private Button btnDegistir;
    private Label lblHedefDil;
    private ComboBox cmbHedef;
    private Button btnCevir;
    private Button btnIptal;
    private TextBox txtKaynak;
    private Label lblKarakter;
    private Button btnTemizle;
    private TextBox txtHedef;
    private Label lblBilgi;
    private Button btnKopyala;
    private Button btnSesliOku;
    private Button btnSesDurdur;
    private Panel pnlMesaj;
    private Label lblMesaj;
    private GroupBox grpAlternatif;
    private ListView lvAlternatif;
    private ColumnHeader colAltCeviri;
    private ColumnHeader colAltKaynak;
    private ColumnHeader colAltEslesme;
    private ColumnHeader colAltTur;
    private GroupBox grpGecmis;
    private TextBox txtAra;
    private Label lblGecmisSayi;
    private ListView lvGecmis;
    private ColumnHeader colGecSaat;
    private ColumnHeader colGecDiller;
    private ColumnHeader colGecMetin;
    private ColumnHeader colGecCeviri;
    private Button btnGecmisKaydet;
    private Button btnGecmisSil;
    private Button btnGecmisTemizle;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
    private ToolStripProgressBar prgIstek;
    private ToolStripStatusLabel lblServis;
}
