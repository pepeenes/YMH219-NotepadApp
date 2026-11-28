using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace NotepadApp.Models;

/// <summary>
/// Tek bir notu temsil eder: başlık, içerik, kategori ve tarih bilgileri.
/// Alanlar dışarıdan doğrudan değiştirilemez; değişiklikler <see cref="Guncelle"/>
/// metodu üzerinden yapılır ve düzenleme tarihi otomatik güncellenir.
/// </summary>
public class Not
{
    public const string VarsayilanKategori = "Genel";
    public const int MaksimumBaslikUzunlugu = 100;

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    [JsonInclude]
    public Guid Id { get; private set; }

    [JsonInclude]
    public string Baslik { get; private set; } = string.Empty;

    /// <summary>Notun düz metin içeriği (arama ve .txt dışa aktarma için).</summary>
    [JsonInclude]
    public string Icerik { get; private set; } = string.Empty;

    /// <summary>RichTextBox biçimlendirmesini (kalın, italik...) korumak için RTF içerik.</summary>
    [JsonInclude]
    public string? IcerikRtf { get; private set; }

    [JsonInclude]
    public string Kategori { get; private set; } = VarsayilanKategori;

    [JsonInclude]
    public DateTime OlusturmaTarihi { get; private set; }

    [JsonInclude]
    public DateTime DuzenlemeTarihi { get; private set; }

    /// <summary>JSON'dan geri yüklerken System.Text.Json tarafından kullanılır.</summary>
    [JsonConstructor]
    private Not()
    {
    }

    public Not(string baslik, string icerik, string? kategori = null, string? icerikRtf = null)
    {
        Id = Guid.NewGuid();
        OlusturmaTarihi = DateTime.Now;
        DuzenlemeTarihi = OlusturmaTarihi;

        Baslik = BaslikDogrula(baslik);
        Icerik = icerik ?? string.Empty;
        IcerikRtf = icerikRtf;
        Kategori = KategoriDuzenle(kategori);
    }

    /// <summary>
    /// Notu günceller. Gerçekten bir değişiklik varsa düzenleme tarihini yeniler.
    /// </summary>
    /// <returns>Not değiştiyse true, aynı kaldıysa false.</returns>
    public bool Guncelle(string baslik, string icerik, string? kategori, string? icerikRtf)
    {
        string yeniBaslik = BaslikDogrula(baslik);
        string yeniIcerik = icerik ?? string.Empty;
        string yeniKategori = KategoriDuzenle(kategori);

        bool degisti = yeniBaslik != Baslik
                       || yeniIcerik != Icerik
                       || yeniKategori != Kategori
                       || icerikRtf != IcerikRtf;

        if (!degisti)
        {
            return false;
        }

        Baslik = yeniBaslik;
        Icerik = yeniIcerik;
        Kategori = yeniKategori;
        IcerikRtf = icerikRtf;
        DuzenlemeTarihi = DateTime.Now;
        return true;
    }

    /// <summary>
    /// Başlık, içerik veya kategoride aranan metin geçiyor mu? (Türkçe, büyük/küçük harf duyarsız)
    /// </summary>
    public bool Iceriyor(string aranan)
    {
        if (string.IsNullOrWhiteSpace(aranan))
        {
            return true;
        }

        string metin = aranan.Trim();
        CompareInfo karsilastirici = Turkce.CompareInfo;
        const CompareOptions secenek = CompareOptions.IgnoreCase;

        return karsilastirici.IndexOf(Baslik, metin, secenek) >= 0
               || karsilastirici.IndexOf(Icerik, metin, secenek) >= 0
               || karsilastirici.IndexOf(Kategori, metin, secenek) >= 0;
    }

    /// <summary>
    /// Notun .txt dosyasına yazılacak düz metin hâlini üretir.
    /// </summary>
    public string DuzMetneDonustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine(Baslik);
        sb.AppendLine(new string('=', Math.Min(Math.Max(Baslik.Length, 10), 60)));
        sb.AppendLine($"Kategori       : {Kategori}");
        sb.AppendLine($"Oluşturma      : {OlusturmaTarihi:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Son düzenleme  : {DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
        sb.AppendLine();
        // RichTextBox satır sonu olarak sadece \n kullanır; Windows biçimine (\r\n) çevir
        sb.Append(Icerik.ReplaceLineEndings(Environment.NewLine));
        return sb.ToString();
    }

    /// <summary>
    /// JSON'dan okunan bir notun tutarlı olup olmadığını kontrol eder.
    /// </summary>
    public bool GecerliMi()
    {
        return Id != Guid.Empty
               && !string.IsNullOrWhiteSpace(Baslik)
               && Baslik.Length <= MaksimumBaslikUzunlugu
               && OlusturmaTarihi != default
               && DuzenlemeTarihi >= OlusturmaTarihi;
    }

    public override string ToString() => Baslik;

    private static string BaslikDogrula(string baslik)
    {
        if (string.IsNullOrWhiteSpace(baslik))
        {
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(baslik));
        }

        string temiz = baslik.Trim();
        if (temiz.Length > MaksimumBaslikUzunlugu)
        {
            throw new ArgumentException(
                $"Not başlığı en fazla {MaksimumBaslikUzunlugu} karakter olabilir.", nameof(baslik));
        }

        return temiz;
    }

    private static string KategoriDuzenle(string? kategori)
    {
        return string.IsNullOrWhiteSpace(kategori) ? VarsayilanKategori : kategori.Trim();
    }
}
