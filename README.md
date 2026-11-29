# YMH219-NotepadApp — Not Defteri

Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi. Notları bilgisayarda kalıcı saklayan, **C# / .NET Windows Forms** tabanlı bir not defteridir. Notlar JSON olarak serileştirilir; uygulama kapatılıp açılsa bile otomatik geri yüklenir.

## Kullanılan Teknolojiler
- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `System.Text.Json` (serileştirme), `System.IO` (`StreamReader` / `StreamWriter`)
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2022 17.14+ / 2026) kurulu olmalıdır.
2. Depoyu klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adi>/YMH219-NotepadApp.git
   cd YMH219-NotepadApp
   ```
3. `YMH219-NotepadApp.sln` dosyasını Visual Studio'da açıp **F5** ile çalıştırın veya:
   ```bash
   dotnet run --project YMH219-NotepadApp
   ```

Notlar `%LOCALAPPDATA%\YMH219-NotepadApp\notes.json`, gizli kasa bilgisi `vault.json` dosyasında saklanır.

## Temel Özellikler
- Başlık + içerikten oluşan notları **ekleme, listeleme, düzenleme, silme**
- Her notta **oluşturma ve son düzenleme tarihi**
- JSON'a serileştirme, açılışta otomatik yükleme, **otomatik kaydetme** (menüden açılıp kapatılabilir)
- Notu **düz metin (.txt)** olarak dışa aktarma
- Eksik / boş / bozuk dosya için hata yönetimi (bozuk dosya yedeklenir, uygulama çökmez)
- Başlık/içerikte **arama** ve **kategori** filtresi
- `RichTextBox` ile kalın, italik, altı çizili, yazı boyutu ve renk biçimlendirme
- **Gizli notlar:** ana parola ile korunan ayrı bölüm. Başlık ve içerik diskte AES-256-GCM ile şifrelenir (anahtar PBKDF2-SHA256, 200.000 yineleme). Kilitliyken gizli notlar listede, aramada ve dosyada okunamaz. Parola unutulursa kurtarma yoktur; kasa sıfırlanırsa gizli notlar silinir.
- Mor ↔ mavi geçişli tema

## Mimari
| Klasör | Sorumluluk |
|---|---|
| `Models/Not.cs` | Not sınıfı (Id, Baslik, Icerik, Kategori, tarihler) |
| `Services/NotDeposu.cs` | JSON dosya okuma/yazma, hata yönetimi |
| `Services/GizliKasa.cs` | Ana parola, anahtar türetme ve AES-GCM şifreleme |
| `Services/NotYoneticisi.cs` | `List<Not>` üzerinde ekle/sil/güncelle/ara |
| `Forms/` | Arayüz (`AnaForm`, `HakkindaForm`) |
| `Theme/TemaPaleti.cs` | Renk paleti ve gradyan yardımcıları |

## Ekran Görüntüleri
![Ana ekran](docs/screenshots/01-ana-ekran.png)
![Not düzenleme](docs/screenshots/02-not-duzenleme.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Yalnızca Windows'ta çalışır (Windows Forms).
- Tek kullanıcı, yerel dosya; senkronizasyon yoktur.
- Gelecekte: koyu tema anahtarı, etiket desteği, içe aktarma.

## Öğrenci
**Nazlı Karaağaç** — 250541105
