using System.Text;
using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Bir notu düz metin (.txt) dosyası olarak dışa aktarır.
/// </summary>
public static class TxtDisaAktarici
{
    public static void DisaAktar(Not not, string dosyaYolu)
    {
        ArgumentNullException.ThrowIfNull(not);

        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));
        }

        // Encoding.UTF8 dosyanın başına BOM ekler; Windows Not Defteri Türkçe karakterleri doğru gösterir
        using var yazici = new StreamWriter(dosyaYolu, append: false, Encoding.UTF8);
        yazici.Write(not.DuzMetneDonustur());
    }

    /// <summary>
    /// Not başlığından, dosya adında kullanılamayan karakterleri temizleyerek bir dosya adı üretir.
    /// </summary>
    public static string OnerilenDosyaAdi(Not not)
    {
        ArgumentNullException.ThrowIfNull(not);

        char[] gecersiz = Path.GetInvalidFileNameChars();
        var sb = new StringBuilder();
        foreach (char c in not.Baslik)
        {
            sb.Append(Array.IndexOf(gecersiz, c) >= 0 ? '_' : c);
        }

        string ad = sb.ToString().Trim().TrimEnd('.');
        if (ad.Length == 0)
        {
            ad = "not";
        }

        if (ad.Length > 60)
        {
            ad = ad[..60];
        }

        return ad + ".txt";
    }
}
