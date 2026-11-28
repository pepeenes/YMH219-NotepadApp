using System.Globalization;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Notların bellekteki listesini (List&lt;Not&gt;) yönetir: ekleme, güncelleme, silme,
/// arama ve kalıcı kayıt. Arayüzden bağımsızdır; form sadece bu sınıfı kullanır.
/// </summary>
public class NotYoneticisi
{
    private readonly List<Not> _notlar = new();
    private readonly INotKaydedici _kaydedici;

    /// <summary>Liste her değiştiğinde (ekleme, silme, güncelleme, yükleme) tetiklenir.</summary>
    public event EventHandler? NotlarDegisti;

    /// <summary>Açıkken her işlemden sonra notlar dosyaya otomatik kaydedilir.</summary>
    public bool OtomatikKaydet { get; set; } = true;

    /// <summary>Dosyaya yazılmamış değişiklik var mı?</summary>
    public bool KaydedilmemisDegisiklikVar { get; private set; }

    public DateTime? SonKayitZamani { get; private set; }

    public string DosyaYolu => _kaydedici.DosyaYolu;

    public int NotSayisi => _notlar.Count;

    /// <summary>Notların salt okunur görünümü (dışarıdan listeye ekleme/silme yapılamaz).</summary>
    public IReadOnlyList<Not> Notlar => _notlar.AsReadOnly();

    public NotYoneticisi(INotKaydedici kaydedici)
    {
        _kaydedici = kaydedici ?? throw new ArgumentNullException(nameof(kaydedici));
    }

    /// <summary>
    /// Notları kaydediciden yükler. Dosya bulunamazsa liste boş kalır.
    /// </summary>
    /// <returns>Dosya bulunup okunduysa true, dosya yoksa false.</returns>
    /// <exception cref="NotDosyasiBozukException">Dosya bozuksa.</exception>
    public bool Yukle()
    {
        bool dosyaVardi = _kaydedici.DosyaVarMi;
        List<Not> yuklenen = _kaydedici.Yukle();

        _notlar.Clear();
        _notlar.AddRange(yuklenen);
        KaydedilmemisDegisiklikVar = false;
        DegisiklikBildir(kaydet: false);
        return dosyaVardi;
    }

    /// <summary>
    /// Başka bir kaydediciden (ör. kullanıcının seçtiği yedek dosyası) notları içe aktarır.
    /// Aynı Id'ye sahip notlar atlanır.
    /// </summary>
    /// <returns>Eklenen not sayısı.</returns>
    public int IceAktar(INotKaydedici kaynak)
    {
        ArgumentNullException.ThrowIfNull(kaynak);

        if (!kaynak.DosyaVarMi)
        {
            throw new FileNotFoundException("Seçilen dosya bulunamadı.", kaynak.DosyaYolu);
        }

        var mevcutIdler = _notlar.Select(n => n.Id).ToHashSet();
        List<Not> yeniNotlar = kaynak.Yukle().Where(n => !mevcutIdler.Contains(n.Id)).ToList();

        if (yeniNotlar.Count > 0)
        {
            _notlar.AddRange(yeniNotlar);
            DegisiklikBildir(kaydet: true);
        }

        return yeniNotlar.Count;
    }

    /// <summary>Tüm notları başka bir dosyaya (yedek) yazar.</summary>
    public void Yedekle(INotKaydedici hedef)
    {
        ArgumentNullException.ThrowIfNull(hedef);
        hedef.Kaydet(_notlar);
    }

    public Not Ekle(string baslik, string icerik, string? kategori, string? icerikRtf = null)
    {
        var not = new Not(baslik, icerik, kategori, icerikRtf);
        _notlar.Add(not);
        DegisiklikBildir(kaydet: true);
        return not;
    }

    /// <returns>Not gerçekten değiştiyse true.</returns>
    public bool Guncelle(Guid id, string baslik, string icerik, string? kategori, string? icerikRtf = null)
    {
        Not not = Bul(id) ?? throw new KeyNotFoundException("Güncellenecek not bulunamadı.");

        bool degisti = not.Guncelle(baslik, icerik, kategori, icerikRtf);
        if (degisti)
        {
            DegisiklikBildir(kaydet: true);
        }

        return degisti;
    }

    public bool Sil(Guid id)
    {
        Not? not = Bul(id);
        if (not is null)
        {
            return false;
        }

        _notlar.Remove(not);
        DegisiklikBildir(kaydet: true);
        return true;
    }

    public Not? Bul(Guid id) => _notlar.FirstOrDefault(n => n.Id == id);

    /// <summary>
    /// Aranan metne ve kategoriye göre filtrelenmiş notları, en son düzenlenen en üstte olacak şekilde döndürür.
    /// </summary>
    public List<Not> Ara(string? arananMetin, string? kategori = null)
    {
        IEnumerable<Not> sonuc = _notlar;

        if (!string.IsNullOrWhiteSpace(kategori))
        {
            sonuc = sonuc.Where(n => string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(arananMetin))
        {
            sonuc = sonuc.Where(n => n.Iceriyor(arananMetin));
        }

        return sonuc.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
    }

    /// <summary>Kullanılan kategorilerin alfabetik listesi.</summary>
    public List<string> Kategoriler()
    {
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        return _notlar
            .Select(n => n.Kategori)
            .Distinct(StringComparer.Create(turkce, ignoreCase: true))
            .OrderBy(k => k, StringComparer.Create(turkce, ignoreCase: true))
            .ToList();
    }

    /// <summary>Notları dosyaya yazar.</summary>
    public void Kaydet()
    {
        _kaydedici.Kaydet(_notlar);
        KaydedilmemisDegisiklikVar = false;
        SonKayitZamani = DateTime.Now;
    }

    private void DegisiklikBildir(bool kaydet)
    {
        try
        {
            if (kaydet)
            {
                KaydedilmemisDegisiklikVar = true;

                if (OtomatikKaydet)
                {
                    // Hata olursa üst katmana (forma) iletilir; bellekteki veri kaybolmaz.
                    Kaydet();
                }
            }
        }
        finally
        {
            // Kayıt başarısız olsa bile arayüz bellekteki güncel listeyi göstermeli
            NotlarDegisti?.Invoke(this, EventArgs.Empty);
        }
    }
}
