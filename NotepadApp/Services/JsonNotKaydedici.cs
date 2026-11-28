using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Notları System.Text.Json ile serileştirip bir .json dosyasına yazar ve geri okur.
/// Yazma işlemi önce geçici dosyaya yapılır; böylece kayıt sırasında elektrik kesilse
/// bile eski dosya bozulmaz.
/// </summary>
public class JsonNotKaydedici : INotKaydedici
{
    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,
        // Türkçe karakterler (ş, ğ, ü...) ş gibi kaçış dizilerine çevrilmesin
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private static readonly Encoding Utf8BomYok = new UTF8Encoding(false);

    public string DosyaYolu { get; }

    public bool DosyaVarMi => File.Exists(DosyaYolu);

    public JsonNotKaydedici(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));
        }

        DosyaYolu = Path.GetFullPath(dosyaYolu);
    }

    /// <summary>
    /// Varsayılan konum: %AppData%\NotDefterim\notlar.json
    /// </summary>
    public static string VarsayilanDosyaYolu()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "NotDefterim", "notlar.json");
    }

    /// <summary>
    /// Yolu ekranda göstermek için kısaltır: kullanıcı klasörü yerine %AppData% yazar.
    /// </summary>
    public static string KisaYol(string yol)
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return !string.IsNullOrEmpty(appData) && yol.StartsWith(appData, StringComparison.OrdinalIgnoreCase)
            ? "%AppData%" + yol[appData.Length..]
            : yol;
    }

    public void Kaydet(IEnumerable<Not> notlar)
    {
        ArgumentNullException.ThrowIfNull(notlar);

        var arsiv = new NotArsivi
        {
            KayitTarihi = DateTime.Now,
            Notlar = notlar.ToList()
        };

        string? klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrEmpty(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        string json = JsonSerializer.Serialize(arsiv, Secenekler);
        string geciciDosya = DosyaYolu + ".tmp";

        using (var yazici = new StreamWriter(geciciDosya, append: false, Utf8BomYok))
        {
            yazici.Write(json);
        }

        // Yazma başarılı olduysa geçici dosyayı asıl dosyanın yerine taşı
        File.Move(geciciDosya, DosyaYolu, overwrite: true);
    }

    public List<Not> Yukle()
    {
        if (!DosyaVarMi)
        {
            return new List<Not>();
        }

        string json;
        using (var okuyucu = new StreamReader(DosyaYolu, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
        {
            json = okuyucu.ReadToEnd();
        }

        if (string.IsNullOrWhiteSpace(json))
        {
            throw new NotDosyasiBozukException(DosyaYolu, "Kayıt dosyası boş.");
        }

        NotArsivi? arsiv;
        try
        {
            arsiv = JsonSerializer.Deserialize<NotArsivi>(json, Secenekler);
        }
        catch (JsonException ex)
        {
            throw new NotDosyasiBozukException(
                DosyaYolu, $"Kayıt dosyası geçerli bir JSON değil (satır {ex.LineNumber + 1}).", ex);
        }

        if (arsiv?.Notlar is null)
        {
            throw new NotDosyasiBozukException(DosyaYolu, "Kayıt dosyasında not listesi bulunamadı.");
        }

        if (arsiv.Surum > NotArsivi.GuncelSurum)
        {
            throw new NotDosyasiBozukException(
                DosyaYolu, $"Dosya daha yeni bir sürümle kaydedilmiş (sürüm {arsiv.Surum}).");
        }

        // Eksik/hatalı alanı olan kayıtları atla, aynı Id iki kez geçiyorsa birini al
        return arsiv.Notlar
            .Where(n => n is not null && n.GecerliMi())
            .GroupBy(n => n.Id)
            .Select(g => g.First())
            .ToList();
    }
}
