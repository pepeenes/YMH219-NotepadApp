using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// Notları kalıcı bir ortama kaydeden / oradan yükleyen sınıfların sözleşmesi.
/// Böylece ileride JSON yerine XML veya veritabanı kullanılmak istenirse
/// sadece yeni bir sınıf yazmak yeterli olur.
/// </summary>
public interface INotKaydedici
{
    /// <summary>Verinin tutulduğu dosyanın tam yolu.</summary>
    string DosyaYolu { get; }

    /// <summary>Kayıt dosyası mevcut mu?</summary>
    bool DosyaVarMi { get; }

    /// <summary>Notları kaydeder.</summary>
    void Kaydet(IEnumerable<Not> notlar);

    /// <summary>
    /// Notları yükler. Dosya yoksa boş liste döner.
    /// Dosya bozuksa <see cref="NotDosyasiBozukException"/> fırlatır.
    /// </summary>
    List<Not> Yukle();
}
