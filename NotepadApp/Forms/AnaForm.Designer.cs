namespace NotepadApp.Forms;

partial class AnaForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip = new MenuStrip();
        mnuDosya = new ToolStripMenuItem();
        mnuYeniNot = new ToolStripMenuItem();
        mnuKaydet = new ToolStripMenuItem();
        mnuAyirici1 = new ToolStripSeparator();
        mnuTxtDisaAktar = new ToolStripMenuItem();
        mnuJsonYedekle = new ToolStripMenuItem();
        mnuJsonIceAktar = new ToolStripMenuItem();
        mnuAyirici2 = new ToolStripSeparator();
        mnuVeriKlasoru = new ToolStripMenuItem();
        mnuAyirici3 = new ToolStripSeparator();
        mnuCikis = new ToolStripMenuItem();
        mnuDuzen = new ToolStripMenuItem();
        mnuKalin = new ToolStripMenuItem();
        mnuItalik = new ToolStripMenuItem();
        mnuAltiCizili = new ToolStripMenuItem();
        mnuAyirici4 = new ToolStripSeparator();
        mnuAra = new ToolStripMenuItem();
        mnuNotuSil = new ToolStripMenuItem();
        mnuAyarlar = new ToolStripMenuItem();
        mnuOtomatikKaydet = new ToolStripMenuItem();
        mnuYardim = new ToolStripMenuItem();
        mnuHakkinda = new ToolStripMenuItem();
        toolStrip = new ToolStrip();
        tsbYeni = new ToolStripButton();
        tsbKaydet = new ToolStripButton();
        tsbSil = new ToolStripButton();
        tsAyirici1 = new ToolStripSeparator();
        tsbKalin = new ToolStripButton();
        tsbItalik = new ToolStripButton();
        tsbAltiCizili = new ToolStripButton();
        tsAyirici2 = new ToolStripSeparator();
        tsbDisaAktar = new ToolStripButton();
        splitContainer = new SplitContainer();
        tlpSol = new TableLayoutPanel();
        lblNotlarim = new Label();
        txtAra = new TextBox();
        cmbKategoriFiltre = new ComboBox();
        lstNotlar = new ListBox();
        lblNotSayisi = new Label();
        tlpSag = new TableLayoutPanel();
        lblBaslik = new Label();
        txtBaslik = new TextBox();
        lblKategori = new Label();
        cmbKategori = new ComboBox();
        rtbIcerik = new RichTextBox();
        lblTarihBilgisi = new Label();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblIstatistik = new ToolStripStatusLabel();
        lblKayitDurumu = new ToolStripStatusLabel();
        lblDosyaYolu = new ToolStripStatusLabel();
        errorProvider = new ErrorProvider(components);
        menuStrip.SuspendLayout();
        toolStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        tlpSol.SuspendLayout();
        tlpSag.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // menuStrip
        //
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuDuzen, mnuAyarlar, mnuYardim });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(984, 24);
        menuStrip.TabIndex = 0;
        //
        // mnuDosya
        //
        mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuYeniNot, mnuKaydet, mnuAyirici1, mnuTxtDisaAktar, mnuJsonYedekle, mnuJsonIceAktar, mnuAyirici2, mnuVeriKlasoru, mnuAyirici3, mnuCikis });
        mnuDosya.Name = "mnuDosya";
        mnuDosya.Size = new Size(51, 20);
        mnuDosya.Text = "&Dosya";
        //
        // mnuYeniNot
        //
        mnuYeniNot.Name = "mnuYeniNot";
        mnuYeniNot.ShortcutKeys = Keys.Control | Keys.N;
        mnuYeniNot.Size = new Size(280, 22);
        mnuYeniNot.Text = "&Yeni Not";
        mnuYeniNot.Click += YeniNot_Click;
        //
        // mnuKaydet
        //
        mnuKaydet.Name = "mnuKaydet";
        mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
        mnuKaydet.Size = new Size(280, 22);
        mnuKaydet.Text = "&Kaydet";
        mnuKaydet.Click += Kaydet_Click;
        //
        // mnuAyirici1
        //
        mnuAyirici1.Name = "mnuAyirici1";
        mnuAyirici1.Size = new Size(277, 6);
        //
        // mnuTxtDisaAktar
        //
        mnuTxtDisaAktar.Name = "mnuTxtDisaAktar";
        mnuTxtDisaAktar.ShortcutKeys = Keys.Control | Keys.E;
        mnuTxtDisaAktar.Size = new Size(280, 22);
        mnuTxtDisaAktar.Text = "Notu .txt Olarak &Dışa Aktar...";
        mnuTxtDisaAktar.Click += TxtDisaAktar_Click;
        //
        // mnuJsonYedekle
        //
        mnuJsonYedekle.Name = "mnuJsonYedekle";
        mnuJsonYedekle.Size = new Size(280, 22);
        mnuJsonYedekle.Text = "Tüm Notların JSON &Yedeğini Al...";
        mnuJsonYedekle.Click += JsonYedekle_Click;
        //
        // mnuJsonIceAktar
        //
        mnuJsonIceAktar.Name = "mnuJsonIceAktar";
        mnuJsonIceAktar.Size = new Size(280, 22);
        mnuJsonIceAktar.Text = "JSON Yedeğinden &İçe Aktar...";
        mnuJsonIceAktar.Click += JsonIceAktar_Click;
        //
        // mnuAyirici2
        //
        mnuAyirici2.Name = "mnuAyirici2";
        mnuAyirici2.Size = new Size(277, 6);
        //
        // mnuVeriKlasoru
        //
        mnuVeriKlasoru.Name = "mnuVeriKlasoru";
        mnuVeriKlasoru.Size = new Size(280, 22);
        mnuVeriKlasoru.Text = "Veri &Klasörünü Aç";
        mnuVeriKlasoru.Click += VeriKlasorunuAc_Click;
        //
        // mnuAyirici3
        //
        mnuAyirici3.Name = "mnuAyirici3";
        mnuAyirici3.Size = new Size(277, 6);
        //
        // mnuCikis
        //
        mnuCikis.Name = "mnuCikis";
        mnuCikis.ShortcutKeys = Keys.Alt | Keys.F4;
        mnuCikis.Size = new Size(280, 22);
        mnuCikis.Text = "Çı&kış";
        mnuCikis.Click += Cikis_Click;
        //
        // mnuDuzen
        //
        mnuDuzen.DropDownItems.AddRange(new ToolStripItem[] { mnuKalin, mnuItalik, mnuAltiCizili, mnuAyirici4, mnuAra, mnuNotuSil });
        mnuDuzen.Name = "mnuDuzen";
        mnuDuzen.Size = new Size(51, 20);
        mnuDuzen.Text = "Dü&zen";
        //
        // mnuKalin
        //
        mnuKalin.Name = "mnuKalin";
        mnuKalin.ShortcutKeys = Keys.Control | Keys.B;
        mnuKalin.Size = new Size(200, 22);
        mnuKalin.Text = "&Kalın";
        mnuKalin.Click += Kalin_Click;
        //
        // mnuItalik
        //
        mnuItalik.Name = "mnuItalik";
        mnuItalik.ShortcutKeys = Keys.Control | Keys.I;
        mnuItalik.Size = new Size(200, 22);
        mnuItalik.Text = "&İtalik";
        mnuItalik.Click += Italik_Click;
        //
        // mnuAltiCizili
        //
        mnuAltiCizili.Name = "mnuAltiCizili";
        mnuAltiCizili.ShortcutKeys = Keys.Control | Keys.U;
        mnuAltiCizili.Size = new Size(200, 22);
        mnuAltiCizili.Text = "&Altı Çizili";
        mnuAltiCizili.Click += AltiCizili_Click;
        //
        // mnuAyirici4
        //
        mnuAyirici4.Name = "mnuAyirici4";
        mnuAyirici4.Size = new Size(197, 6);
        //
        // mnuAra
        //
        mnuAra.Name = "mnuAra";
        mnuAra.ShortcutKeys = Keys.Control | Keys.F;
        mnuAra.Size = new Size(200, 22);
        mnuAra.Text = "&Ara";
        mnuAra.Click += Ara_Click;
        //
        // mnuNotuSil
        //
        mnuNotuSil.Name = "mnuNotuSil";
        mnuNotuSil.Size = new Size(200, 22);
        mnuNotuSil.Text = "Notu &Sil";
        mnuNotuSil.Click += Sil_Click;
        //
        // mnuAyarlar
        //
        mnuAyarlar.DropDownItems.AddRange(new ToolStripItem[] { mnuOtomatikKaydet });
        mnuAyarlar.Name = "mnuAyarlar";
        mnuAyarlar.Size = new Size(56, 20);
        mnuAyarlar.Text = "&Ayarlar";
        //
        // mnuOtomatikKaydet
        //
        mnuOtomatikKaydet.Checked = true;
        mnuOtomatikKaydet.CheckOnClick = true;
        mnuOtomatikKaydet.CheckState = CheckState.Checked;
        mnuOtomatikKaydet.Name = "mnuOtomatikKaydet";
        mnuOtomatikKaydet.Size = new Size(200, 22);
        mnuOtomatikKaydet.Text = "&Otomatik Kaydet";
        mnuOtomatikKaydet.CheckedChanged += OtomatikKaydet_CheckedChanged;
        //
        // mnuYardim
        //
        mnuYardim.DropDownItems.AddRange(new ToolStripItem[] { mnuHakkinda });
        mnuYardim.Name = "mnuYardim";
        mnuYardim.Size = new Size(56, 20);
        mnuYardim.Text = "&Yardım";
        //
        // mnuHakkinda
        //
        mnuHakkinda.Name = "mnuHakkinda";
        mnuHakkinda.Size = new Size(180, 22);
        mnuHakkinda.Text = "&Hakkında";
        mnuHakkinda.Click += Hakkinda_Click;
        //
        // toolStrip
        //
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.Items.AddRange(new ToolStripItem[] { tsbYeni, tsbKaydet, tsbSil, tsAyirici1, tsbKalin, tsbItalik, tsbAltiCizili, tsAyirici2, tsbDisaAktar });
        toolStrip.Location = new Point(0, 24);
        toolStrip.Name = "toolStrip";
        toolStrip.Padding = new Padding(6, 2, 6, 2);
        toolStrip.Size = new Size(984, 29);
        toolStrip.TabIndex = 1;
        //
        // tsbYeni
        //
        tsbYeni.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbYeni.Name = "tsbYeni";
        tsbYeni.Size = new Size(61, 22);
        tsbYeni.Text = "Yeni Not";
        tsbYeni.ToolTipText = "Yeni not (Ctrl+N)";
        tsbYeni.Click += YeniNot_Click;
        //
        // tsbKaydet
        //
        tsbKaydet.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbKaydet.Name = "tsbKaydet";
        tsbKaydet.Size = new Size(47, 22);
        tsbKaydet.Text = "Kaydet";
        tsbKaydet.ToolTipText = "Notu kaydet (Ctrl+S)";
        tsbKaydet.Click += Kaydet_Click;
        //
        // tsbSil
        //
        tsbSil.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbSil.Name = "tsbSil";
        tsbSil.Size = new Size(26, 22);
        tsbSil.Text = "Sil";
        tsbSil.ToolTipText = "Seçili notu sil";
        tsbSil.Click += Sil_Click;
        //
        // tsAyirici1
        //
        tsAyirici1.Name = "tsAyirici1";
        tsAyirici1.Size = new Size(6, 25);
        //
        // tsbKalin
        //
        tsbKalin.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbKalin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        tsbKalin.Name = "tsbKalin";
        tsbKalin.Size = new Size(38, 22);
        tsbKalin.Text = "Kalın";
        tsbKalin.ToolTipText = "Kalın (Ctrl+B)";
        tsbKalin.Click += Kalin_Click;
        //
        // tsbItalik
        //
        tsbItalik.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbItalik.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        tsbItalik.Name = "tsbItalik";
        tsbItalik.Size = new Size(39, 22);
        tsbItalik.Text = "İtalik";
        tsbItalik.ToolTipText = "İtalik (Ctrl+I)";
        tsbItalik.Click += Italik_Click;
        //
        // tsbAltiCizili
        //
        tsbAltiCizili.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbAltiCizili.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
        tsbAltiCizili.Name = "tsbAltiCizili";
        tsbAltiCizili.Size = new Size(64, 22);
        tsbAltiCizili.Text = "Altı Çizili";
        tsbAltiCizili.ToolTipText = "Altı çizili (Ctrl+U)";
        tsbAltiCizili.Click += AltiCizili_Click;
        //
        // tsAyirici2
        //
        tsAyirici2.Name = "tsAyirici2";
        tsAyirici2.Size = new Size(6, 25);
        //
        // tsbDisaAktar
        //
        tsbDisaAktar.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbDisaAktar.Name = "tsbDisaAktar";
        tsbDisaAktar.Size = new Size(128, 22);
        tsbDisaAktar.Text = "TXT Olarak Dışa Aktar";
        tsbDisaAktar.ToolTipText = "Seçili notu .txt dosyası olarak kaydet (Ctrl+E)";
        tsbDisaAktar.Click += TxtDisaAktar_Click;
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.FixedPanel = FixedPanel.Panel1;
        splitContainer.Location = new Point(0, 53);
        splitContainer.Name = "splitContainer";
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(tlpSol);
        splitContainer.Panel1MinSize = 220;
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(tlpSag);
        splitContainer.Panel2MinSize = 320;
        splitContainer.Size = new Size(984, 526);
        splitContainer.SplitterDistance = 300;
        splitContainer.TabIndex = 2;
        //
        // tlpSol
        //
        tlpSol.ColumnCount = 1;
        tlpSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSol.Controls.Add(lblNotlarim, 0, 0);
        tlpSol.Controls.Add(txtAra, 0, 1);
        tlpSol.Controls.Add(cmbKategoriFiltre, 0, 2);
        tlpSol.Controls.Add(lstNotlar, 0, 3);
        tlpSol.Controls.Add(lblNotSayisi, 0, 4);
        tlpSol.Dock = DockStyle.Fill;
        tlpSol.Location = new Point(0, 0);
        tlpSol.Name = "tlpSol";
        tlpSol.Padding = new Padding(8);
        tlpSol.RowCount = 5;
        tlpSol.RowStyles.Add(new RowStyle());
        tlpSol.RowStyles.Add(new RowStyle());
        tlpSol.RowStyles.Add(new RowStyle());
        tlpSol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSol.RowStyles.Add(new RowStyle());
        tlpSol.Size = new Size(300, 526);
        tlpSol.TabIndex = 0;
        //
        // lblNotlarim
        //
        lblNotlarim.AutoSize = true;
        lblNotlarim.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblNotlarim.Location = new Point(11, 8);
        lblNotlarim.Margin = new Padding(3, 0, 3, 6);
        lblNotlarim.Name = "lblNotlarim";
        lblNotlarim.Size = new Size(80, 21);
        lblNotlarim.TabIndex = 0;
        lblNotlarim.Text = "Notlarım";
        //
        // txtAra
        //
        txtAra.Dock = DockStyle.Fill;
        txtAra.Location = new Point(11, 38);
        txtAra.Name = "txtAra";
        txtAra.PlaceholderText = "Ara: başlık, içerik veya kategori...";
        txtAra.Size = new Size(278, 23);
        txtAra.TabIndex = 1;
        txtAra.TextChanged += Filtre_Degisti;
        txtAra.KeyDown += TxtAra_KeyDown;
        //
        // cmbKategoriFiltre
        //
        cmbKategoriFiltre.Dock = DockStyle.Fill;
        cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKategoriFiltre.FormattingEnabled = true;
        cmbKategoriFiltre.Location = new Point(11, 67);
        cmbKategoriFiltre.Name = "cmbKategoriFiltre";
        cmbKategoriFiltre.Size = new Size(278, 23);
        cmbKategoriFiltre.TabIndex = 2;
        cmbKategoriFiltre.SelectedIndexChanged += Filtre_Degisti;
        //
        // lstNotlar
        //
        lstNotlar.Dock = DockStyle.Fill;
        lstNotlar.DrawMode = DrawMode.OwnerDrawFixed;
        lstNotlar.FormattingEnabled = true;
        lstNotlar.IntegralHeight = false;
        lstNotlar.ItemHeight = 46;
        lstNotlar.Location = new Point(11, 96);
        lstNotlar.Name = "lstNotlar";
        lstNotlar.Size = new Size(278, 398);
        lstNotlar.TabIndex = 3;
        lstNotlar.DrawItem += LstNotlar_DrawItem;
        lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
        //
        // lblNotSayisi
        //
        lblNotSayisi.AutoSize = true;
        lblNotSayisi.ForeColor = SystemColors.GrayText;
        lblNotSayisi.Location = new Point(11, 500);
        lblNotSayisi.Margin = new Padding(3, 3, 3, 0);
        lblNotSayisi.Name = "lblNotSayisi";
        lblNotSayisi.Size = new Size(35, 15);
        lblNotSayisi.TabIndex = 4;
        lblNotSayisi.Text = "0 not";
        //
        // tlpSag
        //
        tlpSag.ColumnCount = 2;
        tlpSag.ColumnStyles.Add(new ColumnStyle());
        tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSag.Controls.Add(lblBaslik, 0, 0);
        tlpSag.Controls.Add(txtBaslik, 1, 0);
        tlpSag.Controls.Add(lblKategori, 0, 1);
        tlpSag.Controls.Add(cmbKategori, 1, 1);
        tlpSag.Controls.Add(rtbIcerik, 0, 2);
        tlpSag.Controls.Add(lblTarihBilgisi, 0, 3);
        tlpSag.Dock = DockStyle.Fill;
        tlpSag.Location = new Point(0, 0);
        tlpSag.Name = "tlpSag";
        tlpSag.Padding = new Padding(8, 8, 12, 8);
        tlpSag.RowCount = 4;
        tlpSag.RowStyles.Add(new RowStyle());
        tlpSag.RowStyles.Add(new RowStyle());
        tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSag.RowStyles.Add(new RowStyle());
        tlpSag.Size = new Size(680, 526);
        tlpSag.TabIndex = 0;
        //
        // lblBaslik
        //
        lblBaslik.Anchor = AnchorStyles.Left;
        lblBaslik.AutoSize = true;
        lblBaslik.Location = new Point(11, 15);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(42, 15);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Başlık:";
        //
        // txtBaslik
        //
        txtBaslik.Dock = DockStyle.Fill;
        txtBaslik.Font = new Font("Segoe UI", 12F);
        txtBaslik.Location = new Point(77, 11);
        txtBaslik.Margin = new Padding(3, 3, 24, 3);
        txtBaslik.MaxLength = 100;
        txtBaslik.Name = "txtBaslik";
        txtBaslik.PlaceholderText = "Not başlığı";
        txtBaslik.Size = new Size(567, 29);
        txtBaslik.TabIndex = 1;
        txtBaslik.TextChanged += Editor_Degisti;
        //
        // lblKategori
        //
        lblKategori.Anchor = AnchorStyles.Left;
        lblKategori.AutoSize = true;
        lblKategori.Location = new Point(11, 50);
        lblKategori.Name = "lblKategori";
        lblKategori.Size = new Size(54, 15);
        lblKategori.TabIndex = 2;
        lblKategori.Text = "Kategori:";
        //
        // cmbKategori
        //
        cmbKategori.Anchor = AnchorStyles.Left;
        cmbKategori.FormattingEnabled = true;
        cmbKategori.Location = new Point(77, 46);
        cmbKategori.MaxLength = 40;
        cmbKategori.Name = "cmbKategori";
        cmbKategori.Size = new Size(220, 23);
        cmbKategori.TabIndex = 3;
        cmbKategori.TextChanged += Editor_Degisti;
        //
        // rtbIcerik
        //
        rtbIcerik.AcceptsTab = true;
        rtbIcerik.BorderStyle = BorderStyle.FixedSingle;
        tlpSag.SetColumnSpan(rtbIcerik, 2);
        rtbIcerik.DetectUrls = true;
        rtbIcerik.Dock = DockStyle.Fill;
        rtbIcerik.Font = new Font("Segoe UI", 11F);
        rtbIcerik.Location = new Point(11, 81);
        rtbIcerik.Margin = new Padding(3, 8, 3, 3);
        rtbIcerik.Name = "rtbIcerik";
        rtbIcerik.Size = new Size(654, 410);
        rtbIcerik.TabIndex = 4;
        rtbIcerik.Text = "";
        rtbIcerik.SelectionChanged += RtbIcerik_SelectionChanged;
        rtbIcerik.TextChanged += Editor_Degisti;
        //
        // lblTarihBilgisi
        //
        lblTarihBilgisi.AutoSize = true;
        tlpSag.SetColumnSpan(lblTarihBilgisi, 2);
        lblTarihBilgisi.ForeColor = SystemColors.GrayText;
        lblTarihBilgisi.Location = new Point(11, 497);
        lblTarihBilgisi.Margin = new Padding(3, 3, 3, 0);
        lblTarihBilgisi.Name = "lblTarihBilgisi";
        lblTarihBilgisi.Size = new Size(0, 15);
        lblTarihBilgisi.TabIndex = 5;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, lblIstatistik, lblKayitDurumu, lblDosyaYolu });
        statusStrip.Location = new Point(0, 579);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(984, 22);
        statusStrip.TabIndex = 3;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(569, 17);
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblIstatistik
        //
        lblIstatistik.Name = "lblIstatistik";
        lblIstatistik.Size = new Size(118, 17);
        lblIstatistik.Text = "0 kelime, 0 karakter";
        //
        // lblKayitDurumu
        //
        lblKayitDurumu.Name = "lblKayitDurumu";
        lblKayitDurumu.Size = new Size(70, 17);
        lblKayitDurumu.Text = "Kaydedildi";
        //
        // lblDosyaYolu
        //
        lblDosyaYolu.IsLink = true;
        lblDosyaYolu.Name = "lblDosyaYolu";
        lblDosyaYolu.Size = new Size(212, 17);
        lblDosyaYolu.Text = "notlar.json";
        lblDosyaYolu.ToolTipText = "Notların kaydedildiği dosya (klasörü açmak için tıklayın)";
        lblDosyaYolu.Click += VeriKlasorunuAc_Click;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 601);
        Controls.Add(splitContainer);
        Controls.Add(toolStrip);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(760, 480);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Not Defteri";
        FormClosing += AnaForm_FormClosing;
        Load += AnaForm_Load;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        tlpSol.ResumeLayout(false);
        tlpSol.PerformLayout();
        tlpSag.ResumeLayout(false);
        tlpSag.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuDosya;
    private ToolStripMenuItem mnuYeniNot;
    private ToolStripMenuItem mnuKaydet;
    private ToolStripSeparator mnuAyirici1;
    private ToolStripMenuItem mnuTxtDisaAktar;
    private ToolStripMenuItem mnuJsonYedekle;
    private ToolStripMenuItem mnuJsonIceAktar;
    private ToolStripSeparator mnuAyirici2;
    private ToolStripMenuItem mnuVeriKlasoru;
    private ToolStripSeparator mnuAyirici3;
    private ToolStripMenuItem mnuCikis;
    private ToolStripMenuItem mnuDuzen;
    private ToolStripMenuItem mnuKalin;
    private ToolStripMenuItem mnuItalik;
    private ToolStripMenuItem mnuAltiCizili;
    private ToolStripSeparator mnuAyirici4;
    private ToolStripMenuItem mnuAra;
    private ToolStripMenuItem mnuNotuSil;
    private ToolStripMenuItem mnuAyarlar;
    private ToolStripMenuItem mnuOtomatikKaydet;
    private ToolStripMenuItem mnuYardim;
    private ToolStripMenuItem mnuHakkinda;
    private ToolStrip toolStrip;
    private ToolStripButton tsbYeni;
    private ToolStripButton tsbKaydet;
    private ToolStripButton tsbSil;
    private ToolStripSeparator tsAyirici1;
    private ToolStripButton tsbKalin;
    private ToolStripButton tsbItalik;
    private ToolStripButton tsbAltiCizili;
    private ToolStripSeparator tsAyirici2;
    private ToolStripButton tsbDisaAktar;
    private SplitContainer splitContainer;
    private TableLayoutPanel tlpSol;
    private Label lblNotlarim;
    private TextBox txtAra;
    private ComboBox cmbKategoriFiltre;
    private ListBox lstNotlar;
    private Label lblNotSayisi;
    private TableLayoutPanel tlpSag;
    private Label lblBaslik;
    private TextBox txtBaslik;
    private Label lblKategori;
    private ComboBox cmbKategori;
    private RichTextBox rtbIcerik;
    private Label lblTarihBilgisi;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblIstatistik;
    private ToolStripStatusLabel lblKayitDurumu;
    private ToolStripStatusLabel lblDosyaYolu;
    private ErrorProvider errorProvider;
}
