# Not Defteri (YMH219-NotepadApp)

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması. Notlar `List<Not>` koleksiyonunda tutulur, **System.Text.Json** ile serileştirilerek bir JSON dosyasına yazılır ve uygulama her açıldığında otomatik olarak geri yüklenir. Bir not istenirse düz metin (.txt) dosyası olarak dışa aktarılabilir.

> YMH 219 Nesne Tabanlı Programlama dersi, Ek Uygulama Ödevi: Not Defteri (Dosya İşlemleri ve Serileştirme)

## Öğrenci

| Ad Soyad | Öğrenci No |
|---|---|
| Enes Pepe | 250541075 |

## Ekran Görüntüleri

**Ana ekran:** not listesi, başlık/kategori/içerik editörü ve zengin metin biçimlendirme.

![Ana ekran](docs/ekran-goruntuleri/01-ana-ekran.png)

**Kategori filtresi ve biçimlendirme:** "Okul" kategorisindeki notlar (2 / 4) gösteriliyor. Notta italik, kalın ve altı çizili metin kullanılmış.

![Kategori filtresi](docs/ekran-goruntuleri/02-kategori-filtresi-ve-bicimlendirme.png)

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 8 (`net8.0-windows`) | Uygulama dili ve çalışma ortamı |
| Windows Forms | Masaüstü arayüz (MenuStrip, ToolStrip, ListBox, RichTextBox, StatusStrip, ErrorProvider) |
| System.IO (`File`, `StreamReader`, `StreamWriter`, `Directory`) | Dosya okuma/yazma, .txt dışa aktarma |
| System.Text.Json | Notların JSON olarak serileştirilmesi |

Ek bir **NuGet paketi kullanılmamıştır**. Hepsi .NET'in içinde geliyor.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 (17.8+) veya Visual Studio 2026 ve ".NET masaüstü geliştirme" iş yükü (.NET 8 SDK).

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/pepeenes/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.sln` dosyasını Visual Studio ile açın.
3. **F5** (veya **Ctrl+F5**) ile derleyip çalıştırın.

Komut satırından çalıştırmak için:

```bash
cd YMH219-NotepadApp
dotnet run --project NotepadApp
```

> Projede `RollForward=Major` ayarı var. Bilgisayarda .NET 8 yoksa daha yeni bir .NET sürümüyle (9, 10) de çalışır.

## Özellikler

### Zorunlu gereksinimler
- **Not ekleme, listeleme, düzenleme, silme:** Başlık ve içerikten oluşan notlar. Silmeden önce onay sorulur.
- **JSON ile kalıcı kayıt:** Notlar `%AppData%\NotDefterim\notlar.json` dosyasına serileştirilir ve açılışta otomatik yüklenir.
- **TXT dışa aktarma:** Seçili not, başlık, kategori ve tarih bilgileriyle birlikte `.txt` dosyasına kaydedilir (UTF-8, Türkçe karakter sorunu yok).
- **Hata yönetimi:**
  - Kayıt dosyası yoksa uygulama boş listeyle açılır ve kullanıcıya bilgi verir.
  - Dosya bozuksa (geçersiz JSON, boş dosya, yarım yazılmış dosya) silinmez. `notlar.bozuk-<tarih>.json` adıyla yedeklenir ve kullanıcı uyarılır.
  - Diske yazılamazsa (izin, dolu disk, dosyanın başka programda açık olması) hata mesajı gösterilir, notlar bellekte kalır.
  - Başlık boş bırakılırsa `ErrorProvider` ile alanın yanında uyarı gösterilir.
- **Tarih bilgisi:** Her notun oluşturma ve son düzenleme tarihi tutulur ve gösterilir. Düzenleme tarihi yalnızca not gerçekten değiştiğinde güncellenir.
- **Sınıf + koleksiyon:** `Not` sınıfı ve `List<Not>` kullanılır.

### İsteğe bağlı geliştirmeler
- **Arama / filtreleme:** Başlık, içerik veya kategoride arama (Türkçe, büyük/küçük harf duyarsız) ve kategoriye göre filtre.
- **Otomatik kaydetme:** Her ekleme/düzenleme/silme işleminden sonra dosyaya yazar. *Ayarlar* menüsünden kapatılabilir.
- **Kategori desteği:** Her not bir kategoriye sahiptir (Genel, Okul, İş, Kişisel... ya da kullanıcının yazdığı yeni kategori).
- **Zengin metin:** RichTextBox ile kalın, italik ve altı çizili biçimlendirme. Biçim RTF olarak saklanır.

### Ek kullanılabilirlik özellikleri
- Kaydedilmemiş değişiklik varken başka nota geçilirse veya uygulama kapatılırsa uyarı verir.
- Durum çubuğunda kelime/karakter sayısı, kayıt durumu ve veri dosyasının yolu görünür. Yola tıklayınca klasör açılır.
- Tüm notların JSON yedeğini alma ve yedekten içe aktarma (aynı not iki kez eklenmez).
- Kayıt sırasında elektrik kesilse bile eski dosya bozulmaz: önce geçici dosyaya yazılır, sonra asıl dosyanın yerine taşınır.

### Klavye kısayolları

| Kısayol | İşlem |
|---|---|
| Ctrl+N | Yeni not |
| Ctrl+S | Kaydet |
| Ctrl+E | Notu .txt olarak dışa aktar |
| Ctrl+F | Arama kutusuna git |
| Ctrl+B / Ctrl+I / Ctrl+U | Kalın / İtalik / Altı çizili |
| Esc (arama kutusunda) | Aramayı temizle |

## Proje Yapısı

```
YMH219-NotepadApp/
├── YMH219-NotepadApp.sln
└── NotepadApp/
    ├── Program.cs                      Uygulamanın giriş noktası
    ├── Models/
    │   └── Not.cs                      Not sınıfı (başlık, içerik, kategori, tarihler)
    ├── Services/
    │   ├── INotKaydedici.cs            Kaydet/Yükle sözleşmesi (interface)
    │   ├── JsonNotKaydedici.cs         JSON serileştirme + StreamReader/StreamWriter
    │   ├── NotArsivi.cs                JSON dosyasının kök nesnesi (sürüm + not listesi)
    │   ├── NotDosyasiBozukException.cs Bozuk dosya için özel istisna sınıfı
    │   ├── NotYoneticisi.cs            List<Not> yönetimi: ekle, güncelle, sil, ara
    │   └── TxtDisaAktarici.cs          Notu .txt olarak dışa aktarma
    └── Forms/
        ├── AnaForm.cs                  Olay yöneticileri ve arayüz mantığı
        └── AnaForm.Designer.cs         Form tasarımı (Visual Studio tasarımcısı)
```

## Sınıf Tasarımı

```
AnaForm ──kullanır──> NotYoneticisi ──içerir──> List<Not>
                           │
                           └──kullanır──> INotKaydedici  (interface)
                                              ▲
                                              │ uygular
                                        JsonNotKaydedici ──yazar/okur──> NotArsivi (JSON)
```

- **`Not`:** Kapsülleme örneği. Özelliklerin `set` erişimcileri `private`, değişiklik yalnızca `Guncelle()` metodu ile yapılır. Bu metot başlığı doğrular ve düzenleme tarihini günceller. JSON'dan okunurken `[JsonConstructor]` ve `[JsonInclude]` kullanılır.
- **`INotKaydedici`:** Kaydetme yöntemi arayüzün arkasında soyutlanmıştır. JSON yerine XML'e geçmek için yalnızca yeni bir sınıf yazmak yeterlidir, form ve `NotYoneticisi` değişmez.
- **`NotYoneticisi`:** Notların listesini dışarıya `IReadOnlyList<Not>` olarak açar, böylece liste dışarıdan değiştirilemez. Liste değişince `NotlarDegisti` olayını (event) tetikler. Form bu olayı dinleyerek ekranı yeniler.
- **`NotDosyasiBozukException`:** `Exception` sınıfından kalıtım alan özel istisna. Dosyanın yolunu da taşır.
- **Form ve iş mantığının ayrılması:** Dosya ve veri işlemleri `Services` klasöründedir. Form yalnızca kullanıcı etkileşimini yönetir.

### Örnek veri dosyası (`notlar.json`)

```json
{
  "Surum": 1,
  "KayitTarihi": "2026-11-28T17:09:13.52+03:00",
  "Notlar": [
    {
      "Id": "1f0c6d3e-6f8b-4c55-9a59-2a8d3f1f9c11",
      "Baslik": "Alışveriş Listesi",
      "Icerik": "- Süt\n- Tam buğday ekmeği\n- Yumurta (15'li)",
      "IcerikRtf": null,
      "Kategori": "Alışveriş",
      "OlusturmaTarihi": "2026-11-28T17:08:54.11+03:00",
      "DuzenlemeTarihi": "2026-11-28T17:08:54.11+03:00"
    }
  ]
}
```

`IcerikRtf` yalnızca notta biçimlendirme (kalın/italik/altı çizili) varsa doldurulur. Arama ve .txt dışa aktarma her zaman düz metin olan `Icerik` alanını kullanır.

## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar tek bir JSON dosyasında tutulur. Binlerce notluk büyük arşivler için veritabanı (ör. SQLite) daha uygun olur.
- Zengin metin desteği kalın, italik ve altı çizili ile sınırlıdır. Yazı tipi, renk ve resim eklenemez.
- Uygulama aynı anda iki pencerede açılırsa son kaydeden pencerenin verisi geçerli olur (dosya kilitleme yok).
- Arayüz yalnızca Türkçedir.
- İleride eklenebilecekler: etiketler (bir nota birden fazla), not sabitleme, karanlık tema, dışa aktarmada PDF desteği.
