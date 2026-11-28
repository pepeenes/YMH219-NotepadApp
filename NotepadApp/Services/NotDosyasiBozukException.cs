namespace NotepadApp.Services;

/// <summary>
/// Kayıt dosyası okunabildiği hâlde içeriği geçerli bir not listesi değilse fırlatılır
/// (ör. JSON yapısı bozulmuş, dosya yarım yazılmış veya elle hatalı düzenlenmiş).
/// </summary>
public class NotDosyasiBozukException : Exception
{
    public string DosyaYolu { get; }

    public NotDosyasiBozukException(string dosyaYolu, string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
        DosyaYolu = dosyaYolu;
    }
}
