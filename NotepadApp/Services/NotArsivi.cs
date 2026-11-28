using NotepadApp.Models;

namespace NotepadApp.Services;

/// <summary>
/// JSON dosyasının kök nesnesi. Not listesinin yanında dosya biçiminin sürümünü
/// ve kayıt zamanını da saklar.
/// </summary>
public class NotArsivi
{
    public const int GuncelSurum = 1;

    public int Surum { get; set; } = GuncelSurum;

    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    public List<Not> Notlar { get; set; } = new();
}
