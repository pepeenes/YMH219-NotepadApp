using System.Diagnostics;
using System.Text.RegularExpressions;
using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp.Forms;

/// <summary>
/// Uygulamanın ana penceresi. Sol tarafta not listesi ve arama, sağ tarafta seçili notun editörü bulunur.
/// Tüm veri işlemleri <see cref="NotYoneticisi"/> üzerinden yapılır.
/// </summary>
public partial class AnaForm : Form
{
    private const string TumKategoriler = "(Tüm kategoriler)";
    private static readonly string[] OnerilenKategoriler = { "Genel", "Okul", "İş", "Kişisel", "Alışveriş" };

    // RTF içinde kalın / italik / altı çizili biçim var mı? (\b, \i, \ul ... ama \b0 gibi kapatma komutları değil)
    private static readonly Regex RtfBicimDeseni = new(@"\\(?:b|i|ul|strike)(?=[\s\\{}])", RegexOptions.Compiled);

    private readonly NotYoneticisi _yonetici;

    /// <summary>Editörde açık olan not. null ise henüz kaydedilmemiş yeni bir not yazılıyor demektir.</summary>
    private Not? _seciliNot;

    /// <summary>Editörde kaydedilmemiş değişiklik var mı?</summary>
    private bool _editorDegisti;

    // Kod tarafından yapılan değişikliklerde olayların tekrar tetiklenmesini engelleyen bayraklar
    private bool _editorYukleniyor;
    private bool _listeYenileniyor;
    private bool _kategorilerYenileniyor;

    public AnaForm()
        : this(new NotYoneticisi(new JsonNotKaydedici(JsonNotKaydedici.VarsayilanDosyaYolu())))
    {
    }

    public AnaForm(NotYoneticisi yonetici)
    {
        InitializeComponent();

        _yonetici = yonetici ?? throw new ArgumentNullException(nameof(yonetici));
        _yonetici.NotlarDegisti += Yonetici_NotlarDegisti;

        // Liste satır yüksekliğini yazı tipine göre ayarla (yüksek DPI ekranlarda da düzgün görünsün)
        lstNotlar.ItemHeight = (int)Math.Ceiling(Font.Height * 2.8);

        mnuOtomatikKaydet.Checked = _yonetici.OtomatikKaydet;
        lblDosyaYolu.Text = JsonNotKaydedici.KisaYol(_yonetici.DosyaYolu);
        lblDosyaYolu.ToolTipText = $"{_yonetici.DosyaYolu}\n(Klasörü açmak için tıklayın)";
    }

    #region Form olayları

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        NotlariYukle();
        KategorileriYenile();
        ListeyiYenile();

        if (lstNotlar.Items.Count > 0)
        {
            NotuAc((Not)lstNotlar.Items[0]);
        }
        else
        {
            NotuAc(null);
        }

        KayitDurumunuGuncelle();
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // 1) Editördeki değişiklikler
        if (!DegisiklikleriOnayla())
        {
            e.Cancel = true;
            return;
        }

        // 2) Dosyaya yazılmamış değişiklikler (otomatik kaydetme kapalıysa)
        if (!_yonetici.KaydedilmemisDegisiklikVar)
        {
            return;
        }

        DialogResult cevap = _yonetici.OtomatikKaydet
            ? DialogResult.Yes
            : MessageBox.Show(this,
                "Notlarda dosyaya kaydedilmemiş değişiklikler var. Çıkmadan önce kaydedilsin mi?",
                "Kaydedilmemiş Değişiklikler", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        if (cevap == DialogResult.Cancel)
        {
            e.Cancel = true;
            return;
        }

        if (cevap == DialogResult.Yes && !DosyayaKaydet())
        {
            DialogResult yineDe = MessageBox.Show(this,
                "Notlar kaydedilemedi. Yine de çıkmak istiyor musunuz? (Son değişiklikler kaybolur)",
                "Kayıt Hatası", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            e.Cancel = yineDe != DialogResult.Yes;
        }
    }

    private void Yonetici_NotlarDegisti(object? sender, EventArgs e)
    {
        KategorileriYenile();
        ListeyiYenile();
        KayitDurumunuGuncelle();
    }

    #endregion

    #region Yükleme ve kaydetme

    private void NotlariYukle()
    {
        try
        {
            bool dosyaVardi = _yonetici.Yukle();
            DurumMesaji(dosyaVardi
                ? $"{_yonetici.NotSayisi} not yüklendi."
                : "Kayıtlı not bulunamadı. İlk notunuzu ekleyebilirsiniz.");
        }
        catch (NotDosyasiBozukException ex)
        {
            string? yedek = BozukDosyayiYedekle(ex.DosyaYolu);
            string yedekBilgisi = yedek is null
                ? "Bozuk dosya yedeklenemedi."
                : $"Bozuk dosya şu adla saklandı:\n{yedek}";

            MessageBox.Show(this,
                $"Notlar dosyası okunamadı.\n\n{ex.Message}\n\n{yedekBilgisi}\n\nUygulama boş bir not listesiyle açılacak.",
                "Bozuk Dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DurumMesaji("Bozuk kayıt dosyası yedeklendi, boş liste ile başlandı.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this,
                $"Notlar dosyasına erişilemedi:\n{ex.Message}",
                "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DurumMesaji("Notlar yüklenemedi.");
        }
    }

    /// <summary>Okunamayan dosyayı silmek yerine yeniden adlandırır; böylece veri tamamen kaybolmaz.</summary>
    private static string? BozukDosyayiYedekle(string dosyaYolu)
    {
        try
        {
            string klasor = Path.GetDirectoryName(dosyaYolu) ?? ".";
            string ad = Path.GetFileNameWithoutExtension(dosyaYolu);
            string yedek = Path.Combine(klasor, $"{ad}.bozuk-{DateTime.Now:yyyyMMdd-HHmmss}.json");
            File.Move(dosyaYolu, yedek);
            return yedek;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Bellekteki notları dosyaya yazar. Hata olursa kullanıcıya bildirir.</summary>
    private bool DosyayaKaydet()
    {
        try
        {
            _yonetici.Kaydet();
            KayitDurumunuGuncelle();
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            KayitHatasiGoster(ex);
            return false;
        }
    }

    private void KayitHatasiGoster(Exception ex)
    {
        KayitDurumunuGuncelle();
        MessageBox.Show(this,
            $"Notlar dosyaya kaydedilemedi:\n{ex.Message}\n\nNotlarınız uygulama açık olduğu sürece bellekte duruyor; tekrar kaydetmeyi deneyin.",
            "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    #endregion

    #region Liste ve filtreler

    private void ListeyiYenile()
    {
        string? kategori = cmbKategoriFiltre.SelectedItem as string;
        if (kategori == TumKategoriler)
        {
            kategori = null;
        }

        List<Not> notlar = _yonetici.Ara(txtAra.Text, kategori);

        _listeYenileniyor = true;
        lstNotlar.BeginUpdate();
        try
        {
            lstNotlar.Items.Clear();
            lstNotlar.Items.AddRange(notlar.Cast<object>().ToArray());
            lstNotlar.SelectedIndex = _seciliNot is null ? -1 : notlar.IndexOf(_seciliNot);
        }
        finally
        {
            lstNotlar.EndUpdate();
            _listeYenileniyor = false;
        }

        lblNotSayisi.Text = notlar.Count == _yonetici.NotSayisi
            ? $"{_yonetici.NotSayisi} not"
            : $"{notlar.Count} / {_yonetici.NotSayisi} not gösteriliyor";
    }

    private void KategorileriYenile()
    {
        List<string> kategoriler = _yonetici.Kategoriler();

        _kategorilerYenileniyor = true;
        bool eskiYukleniyor = _editorYukleniyor;
        _editorYukleniyor = true;
        try
        {
            // Sol taraftaki filtre listesi
            string? seciliFiltre = cmbKategoriFiltre.SelectedItem as string;
            cmbKategoriFiltre.Items.Clear();
            cmbKategoriFiltre.Items.Add(TumKategoriler);
            cmbKategoriFiltre.Items.AddRange(kategoriler.Cast<object>().ToArray());
            int filtreIndex = seciliFiltre is null ? 0 : cmbKategoriFiltre.Items.IndexOf(seciliFiltre);
            cmbKategoriFiltre.SelectedIndex = filtreIndex < 0 ? 0 : filtreIndex;

            // Editördeki kategori kutusu: kullanılan + önerilen kategoriler (yazılan metin korunur)
            string yazilan = cmbKategori.Text;
            cmbKategori.Items.Clear();
            foreach (string k in kategoriler.Concat(OnerilenKategoriler))
            {
                if (!cmbKategori.Items.Cast<string>().Any(x => string.Equals(x, k, StringComparison.CurrentCultureIgnoreCase)))
                {
                    cmbKategori.Items.Add(k);
                }
            }

            cmbKategori.Text = yazilan;
        }
        finally
        {
            _editorYukleniyor = eskiYukleniyor;
            _kategorilerYenileniyor = false;
        }
    }

    private void Filtre_Degisti(object? sender, EventArgs e)
    {
        if (_kategorilerYenileniyor)
        {
            return;
        }

        ListeyiYenile();
    }

    private void TxtAra_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            txtAra.Clear();
            e.SuppressKeyPress = true;
        }
        else if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter) && lstNotlar.Items.Count > 0)
        {
            lstNotlar.Focus();
            if (lstNotlar.SelectedIndex < 0)
            {
                lstNotlar.SelectedIndex = 0;
            }

            e.SuppressKeyPress = true;
        }
    }

    private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_listeYenileniyor || lstNotlar.SelectedItem is not Not secilen || ReferenceEquals(secilen, _seciliNot))
        {
            return;
        }

        if (!DegisiklikleriOnayla())
        {
            // Kullanıcı vazgeçti: seçimi eski nota geri al
            ListedeSec(_seciliNot);
            return;
        }

        NotuAc(secilen);
    }

    private void ListedeSec(Not? not)
    {
        _listeYenileniyor = true;
        try
        {
            lstNotlar.SelectedIndex = not is null ? -1 : lstNotlar.Items.IndexOf(not);
        }
        finally
        {
            _listeYenileniyor = false;
        }
    }

    private void LstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        e.DrawBackground();

        if (e.Index < 0 || e.Index >= lstNotlar.Items.Count || lstNotlar.Items[e.Index] is not Not not)
        {
            return;
        }

        bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Color baslikRengi = secili ? SystemColors.HighlightText : SystemColors.ControlText;
        Color altRenk = secili ? SystemColors.HighlightText : SystemColors.GrayText;

        Rectangle alan = Rectangle.Inflate(e.Bounds, -8, -4);
        var ustSatir = new Rectangle(alan.X, alan.Y, alan.Width, alan.Height / 2);
        var altSatir = new Rectangle(alan.X, alan.Y + alan.Height / 2, alan.Width, alan.Height - alan.Height / 2);
        const TextFormatFlags bicim = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix
                                      | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

        Font temelFont = e.Font ?? Font;
        using (var kalinFont = new Font(temelFont, FontStyle.Bold))
        {
            TextRenderer.DrawText(e.Graphics, not.Baslik, kalinFont, ustSatir, baslikRengi, bicim);
        }

        string altBilgi = $"{not.Kategori}  •  {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        TextRenderer.DrawText(e.Graphics, altBilgi, temelFont, altSatir, altRenk, bicim);

        if (!secili)
        {
            using var cizgi = new Pen(Color.FromArgb(225, 225, 225));
            e.Graphics.DrawLine(cizgi, e.Bounds.Left + 6, e.Bounds.Bottom - 1, e.Bounds.Right - 6, e.Bounds.Bottom - 1);
        }

        e.DrawFocusRectangle();
    }

    #endregion

    #region Editör

    /// <summary>Notu editöre yükler. null verilirse boş bir "yeni not" açılır.</summary>
    private void NotuAc(Not? not)
    {
        _editorYukleniyor = true;
        try
        {
            _seciliNot = not;
            errorProvider.SetError(txtBaslik, string.Empty);

            if (not is null)
            {
                txtBaslik.Clear();
                cmbKategori.Text = Not.VarsayilanKategori;
                rtbIcerik.Clear();
            }
            else
            {
                txtBaslik.Text = not.Baslik;
                cmbKategori.Text = not.Kategori;
                IcerigiYukle(not);
            }

            _editorDegisti = false;
        }
        finally
        {
            _editorYukleniyor = false;
        }

        ListedeSec(not);
        TarihBilgisiniGoster();
        IstatistikGuncelle();
        BicimDugmeleriniGuncelle();
        BaslikCubugunuGuncelle();
        KomutlariGuncelle();
    }

    private void IcerigiYukle(Not not)
    {
        if (string.IsNullOrEmpty(not.IcerikRtf))
        {
            rtbIcerik.Text = not.Icerik;
            return;
        }

        try
        {
            rtbIcerik.Rtf = not.IcerikRtf;
        }
        catch (ArgumentException)
        {
            // RTF bozulmuşsa en azından düz metni göster
            rtbIcerik.Text = not.Icerik;
        }
    }

    private void Editor_Degisti(object? sender, EventArgs e)
    {
        if (sender == rtbIcerik)
        {
            IstatistikGuncelle();
        }

        if (_editorYukleniyor)
        {
            return;
        }

        if (sender == txtBaslik)
        {
            errorProvider.SetError(txtBaslik, string.Empty);
        }

        if (!_editorDegisti)
        {
            _editorDegisti = true;
            BaslikCubugunuGuncelle();
            KomutlariGuncelle();
        }
    }

    /// <summary>
    /// Editördeki notu listeye ekler veya mevcut notu günceller.
    /// </summary>
    /// <returns>Kaydedildiyse true; başlık boşsa veya geçersizse false.</returns>
    private bool EditoruKaydet()
    {
        string baslik = txtBaslik.Text.Trim();
        if (baslik.Length == 0)
        {
            errorProvider.SetError(txtBaslik, "Başlık boş bırakılamaz.");
            txtBaslik.Focus();
            DurumMesaji("Kaydedilemedi: not başlığı boş.");
            System.Media.SystemSounds.Beep.Play();
            return false;
        }

        string icerik = rtbIcerik.Text;
        string rtf = rtbIcerik.Rtf ?? string.Empty;
        string? icerikRtf = RtfBicimDeseni.IsMatch(rtf) ? rtf : null; // biçim yoksa sadece düz metin saklanır
        string kategori = cmbKategori.Text;

        try
        {
            if (_seciliNot is null)
            {
                _seciliNot = _yonetici.Ekle(baslik, icerik, kategori, icerikRtf);
                DurumMesaji($"\"{_seciliNot.Baslik}\" notu eklendi.");
            }
            else
            {
                bool degisti = _yonetici.Guncelle(_seciliNot.Id, baslik, icerik, kategori, icerikRtf);
                DurumMesaji(degisti ? $"\"{_seciliNot.Baslik}\" notu güncellendi." : "Kaydedilecek değişiklik yok.");
            }
        }
        catch (ArgumentException ex)
        {
            errorProvider.SetError(txtBaslik, ex.Message);
            txtBaslik.Focus();
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Not bellekte eklendi/güncellendi ama dosyaya yazılamadı
            KayitHatasiGoster(ex);
        }

        _editorDegisti = false;
        ListeyiYenile();
        TarihBilgisiniGoster();
        BaslikCubugunuGuncelle();
        KomutlariGuncelle();
        KayitDurumunuGuncelle();
        return true;
    }

    /// <summary>
    /// Editörde kaydedilmemiş değişiklik varsa ne yapılacağını belirler.
    /// Otomatik kaydetme açıksa sormadan kaydeder, kapalıysa kullanıcıya sorar.
    /// </summary>
    /// <returns>İşleme devam edilebilirse true, kullanıcı vazgeçtiyse false.</returns>
    private bool DegisiklikleriOnayla()
    {
        if (!_editorDegisti)
        {
            return true;
        }

        if (_yonetici.OtomatikKaydet && txtBaslik.Text.Trim().Length > 0)
        {
            return EditoruKaydet();
        }

        DialogResult cevap = MessageBox.Show(this,
            "Bu notta kaydedilmemiş değişiklikler var. Kaydetmek ister misiniz?",
            "Kaydedilmemiş Değişiklikler", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        return cevap switch
        {
            DialogResult.Yes => EditoruKaydet(),
            DialogResult.No => true,
            _ => false
        };
    }

    private void TarihBilgisiniGoster()
    {
        lblTarihBilgisi.Text = _seciliNot is null
            ? "Yeni not — henüz kaydedilmedi"
            : $"Oluşturma: {_seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}     •     " +
              $"Son düzenleme: {_seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
    }

    private void IstatistikGuncelle()
    {
        string metin = rtbIcerik.Text;
        int kelime = metin.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        lblIstatistik.Text = $"{kelime} kelime, {metin.Length} karakter";
    }

    private void RtbIcerik_SelectionChanged(object? sender, EventArgs e)
    {
        BicimDugmeleriniGuncelle();
    }

    private void BicimDegistir(FontStyle stil)
    {
        Font mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
        FontStyle yeniStil = mevcut.Style ^ stil; // seçili stili aç/kapat

        using (var yeniFont = new Font(mevcut, yeniStil))
        {
            rtbIcerik.SelectionFont = yeniFont;
        }

        Editor_Degisti(this, EventArgs.Empty); // biçim değişikliği TextChanged tetiklemeyebilir
        BicimDugmeleriniGuncelle();
        rtbIcerik.Focus();
    }

    private void BicimDugmeleriniGuncelle()
    {
        Font? font = rtbIcerik.SelectionFont;
        tsbKalin.Checked = font?.Bold == true;
        tsbItalik.Checked = font?.Italic == true;
        tsbAltiCizili.Checked = font?.Underline == true;
    }

    #endregion

    #region Menü ve araç çubuğu komutları

    private void YeniNot_Click(object? sender, EventArgs e)
    {
        if (!DegisiklikleriOnayla())
        {
            return;
        }

        NotuAc(null);
        DurumMesaji("Yeni not: başlık ve içerik yazıp Kaydet'e basın.");
        txtBaslik.Focus();
    }

    private void Kaydet_Click(object? sender, EventArgs e)
    {
        if (_editorDegisti || _seciliNot is null)
        {
            if (!EditoruKaydet())
            {
                return;
            }
        }

        // Otomatik kaydetme kapalıysa "Kaydet" komutu dosyaya da yazar
        if (_yonetici.KaydedilmemisDegisiklikVar && DosyayaKaydet())
        {
            DurumMesaji("Notlar dosyaya kaydedildi.");
        }
    }

    private void Sil_Click(object? sender, EventArgs e)
    {
        if (_seciliNot is null)
        {
            if (_editorDegisti && MessageBox.Show(this, "Kaydedilmemiş yeni not silinsin mi?", "Notu Sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            NotuAc(null);
            return;
        }

        DialogResult cevap = MessageBox.Show(this,
            $"\"{_seciliNot.Baslik}\" notu kalıcı olarak silinsin mi?",
            "Notu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
        {
            return;
        }

        int eskiSira = Math.Max(lstNotlar.SelectedIndex, 0);
        Not silinen = _seciliNot;
        _seciliNot = null;
        _editorDegisti = false;

        try
        {
            _yonetici.Sil(silinen.Id);
            DurumMesaji($"\"{silinen.Baslik}\" notu silindi.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            KayitHatasiGoster(ex);
        }

        // Silinen notun yerine listedeki komşu notu aç
        if (lstNotlar.Items.Count > 0)
        {
            NotuAc((Not)lstNotlar.Items[Math.Min(eskiSira, lstNotlar.Items.Count - 1)]);
        }
        else
        {
            NotuAc(null);
        }
    }

    private void TxtDisaAktar_Click(object? sender, EventArgs e)
    {
        if (_seciliNot is null && !_editorDegisti)
        {
            MessageBox.Show(this, "Dışa aktarmak için önce bir not seçin veya yazın.", "Dışa Aktar",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Ekranda görünen hâlin aktarılması için önce kaydet
        if ((_editorDegisti || _seciliNot is null) && !EditoruKaydet())
        {
            return;
        }

        Not not = _seciliNot!;
        using var dialog = new SaveFileDialog
        {
            Title = "Notu Düz Metin Olarak Dışa Aktar",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = TxtDisaAktarici.OnerilenDosyaAdi(not),
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            TxtDisaAktarici.DisaAktar(not, dialog.FileName);
            DurumMesaji($"Not dışa aktarıldı: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Dosya yazılamadı:\n{ex.Message}", "Dışa Aktarma Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void JsonYedekle_Click(object? sender, EventArgs e)
    {
        if (!DegisiklikleriOnayla())
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Notların JSON Yedeğini Al",
            Filter = "JSON dosyası (*.json)|*.json",
            DefaultExt = "json",
            AddExtension = true,
            FileName = $"notlar-yedek-{DateTime.Now:yyyyMMdd-HHmm}.json",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _yonetici.Yedekle(new JsonNotKaydedici(dialog.FileName));
            DurumMesaji($"{_yonetici.NotSayisi} not yedeklendi: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Yedek dosyası yazılamadı:\n{ex.Message}", "Yedekleme Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void JsonIceAktar_Click(object? sender, EventArgs e)
    {
        if (!DegisiklikleriOnayla())
        {
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = "JSON Yedeğinden Notları İçe Aktar",
            Filter = "JSON dosyası (*.json)|*.json|Tüm dosyalar (*.*)|*.*",
            CheckFileExists = true,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            int eklenen = _yonetici.IceAktar(new JsonNotKaydedici(dialog.FileName));
            string mesaj = eklenen > 0
                ? $"{eklenen} not içe aktarıldı."
                : "Dosyadaki notların hepsi zaten listede var; yeni not eklenmedi.";
            DurumMesaji(mesaj);
            MessageBox.Show(this, mesaj, "İçe Aktar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (FileNotFoundException)
        {
            MessageBox.Show(this, "Seçilen dosya bulunamadı. Taşınmış veya silinmiş olabilir.", "Dosya Bulunamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (NotDosyasiBozukException ex)
        {
            MessageBox.Show(this, $"Seçilen dosya geçerli bir not yedeği değil.\n\n{ex.Message}", "Geçersiz Dosya",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Dosya okunamadı veya kaydedilemedi:\n{ex.Message}", "Dosya Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void VeriKlasorunuAc_Click(object? sender, EventArgs e)
    {
        try
        {
            string dosya = _yonetici.DosyaYolu;
            string klasor = Path.GetDirectoryName(dosya) ?? ".";
            Directory.CreateDirectory(klasor);

            var bilgi = File.Exists(dosya)
                ? new ProcessStartInfo("explorer.exe", $"/select,\"{dosya}\"")
                : new ProcessStartInfo("explorer.exe", $"\"{klasor}\"");
            bilgi.UseShellExecute = true;
            Process.Start(bilgi);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Klasör açılamadı:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Cikis_Click(object? sender, EventArgs e) => Close();

    private void Kalin_Click(object? sender, EventArgs e) => BicimDegistir(FontStyle.Bold);

    private void Italik_Click(object? sender, EventArgs e) => BicimDegistir(FontStyle.Italic);

    private void AltiCizili_Click(object? sender, EventArgs e) => BicimDegistir(FontStyle.Underline);

    private void Ara_Click(object? sender, EventArgs e)
    {
        txtAra.Focus();
        txtAra.SelectAll();
    }

    private void OtomatikKaydet_CheckedChanged(object? sender, EventArgs e)
    {
        _yonetici.OtomatikKaydet = mnuOtomatikKaydet.Checked;

        if (_yonetici.OtomatikKaydet && _yonetici.KaydedilmemisDegisiklikVar)
        {
            DosyayaKaydet();
        }

        DurumMesaji(_yonetici.OtomatikKaydet
            ? "Otomatik kaydetme açık: her işlemden sonra notlar dosyaya yazılır."
            : "Otomatik kaydetme kapalı: kaydetmek için Ctrl+S kullanın.");
        KayitDurumunuGuncelle();
    }

    private void Hakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this,
            "Not Defteri\n\n" +
            "YMH 219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi\n" +
            "Dosya işlemleri (System.IO) ve JSON serileştirme (System.Text.Json) örneği.\n\n" +
            $"Kayıt dosyası:\n{JsonNotKaydedici.KisaYol(_yonetici.DosyaYolu)}",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    #endregion

    #region Durum ve görünüm

    private void DurumMesaji(string mesaj) => lblDurum.Text = mesaj;

    private void KayitDurumunuGuncelle()
    {
        if (_yonetici.KaydedilmemisDegisiklikVar)
        {
            lblKayitDurumu.Text = "● Kaydedilmedi";
            lblKayitDurumu.ForeColor = Color.Firebrick;
        }
        else
        {
            lblKayitDurumu.Text = _yonetici.SonKayitZamani is DateTime zaman
                ? $"✓ Kaydedildi ({zaman:HH:mm:ss})"
                : "✓ Kaydedildi";
            lblKayitDurumu.ForeColor = Color.SeaGreen;
        }

        BaslikCubugunuGuncelle();
    }

    private void BaslikCubugunuGuncelle()
    {
        string notAdi = _seciliNot?.Baslik ?? "Yeni not";
        bool kirli = _editorDegisti || _yonetici.KaydedilmemisDegisiklikVar;
        Text = $"{(kirli ? "*" : string.Empty)}{notAdi} - Not Defteri";
    }

    private void KomutlariGuncelle()
    {
        bool notVar = _seciliNot is not null || _editorDegisti;
        tsbSil.Enabled = mnuNotuSil.Enabled = notVar;
        tsbDisaAktar.Enabled = mnuTxtDisaAktar.Enabled = notVar;
    }

    #endregion
}
