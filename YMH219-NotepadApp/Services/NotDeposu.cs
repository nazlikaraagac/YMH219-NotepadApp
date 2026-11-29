using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

/// <summary>
/// Dosyadan not yükleme işleminin sonucunu ve varsa hata/uyarı bilgisini taşır.
/// </summary>
public sealed class YuklemeSonucu
{
    public List<Not> Notlar { get; init; } = new();
    public bool Basarili { get; init; }
    public bool DosyaBulunamadi { get; init; }
    public bool BozukDosyaYedeklendi { get; init; }
    public string? YedekDosyaYolu { get; init; }
    public string Mesaj { get; init; } = string.Empty;
}

/// <summary>
/// Notların JSON formatında serileştirilmesi, dosyaya yazılması/okunması
/// ve düz metin (.txt) olarak dışa aktarılmasından sorumlu veri erişim sınıfı.
/// </summary>
public class NotDeposu
{
    private readonly JsonSerializerOptions _jsonSecenekleri = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string DosyaYolu { get; }

    public NotDeposu(string? dosyaYolu = null)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
        {
            var uygulamaKlasoru = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "YMH219-NotepadApp");
            DosyaYolu = Path.Combine(uygulamaKlasoru, "notes.json");
        }
        else
        {
            DosyaYolu = dosyaYolu;
        }
    }

    /// <summary>
    /// JSON dosyasından notları okur; eksik veya bozuk dosya durumlarını güvenli biçimde yönetir.
    /// </summary>
    public YuklemeSonucu Yukle()
    {
        try
        {
            if (!File.Exists(DosyaYolu))
            {
                return new YuklemeSonucu
                {
                    Notlar = new List<Not>(),
                    Basarili = true,
                    DosyaBulunamadi = true,
                    Mesaj = "Kayıtlı not dosyası henüz oluşturulmamış. Yeni not defteri hazırlandı."
                };
            }

            string jsonIcerik;
            using (var reader = new StreamReader(DosyaYolu, Encoding.UTF8))
            {
                jsonIcerik = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(jsonIcerik))
            {
                return new YuklemeSonucu
                {
                    Notlar = new List<Not>(),
                    Basarili = true,
                    Mesaj = "Not dosyası boş bulundu; boş liste ile başlatıldı."
                };
            }

            var yuklenenler = JsonSerializer.Deserialize<List<Not>>(jsonIcerik, _jsonSecenekleri);
            if (yuklenenler is null)
            {
                return new YuklemeSonucu
                {
                    Notlar = new List<Not>(),
                    Basarili = true,
                    Mesaj = "Not verisi boş döndü; boş liste ile başlatıldı."
                };
            }

            // Eski veya elle düzenlenmiş JSON kayıtlarında eksik alanları normalize et.
            foreach (var not in yuklenenler)
            {
                if (not.Id == Guid.Empty)
                {
                    not.Id = Guid.NewGuid();
                }

                if (string.IsNullOrWhiteSpace(not.Kategori))
                {
                    not.Kategori = "Genel";
                }

                not.Baslik ??= string.Empty;
                not.Icerik ??= string.Empty;
            }

            return new YuklemeSonucu
            {
                Notlar = yuklenenler,
                Basarili = true,
                Mesaj = $"{yuklenenler.Count} not başarıyla yüklendi."
            };
        }
        catch (JsonException ex)
        {
            var yedekYolu = BozukDosyayiYedekle();
            var yedekBilgisi = yedekYolu is not null
                ? $" Bozuk dosya şu konuma yedeklendi: {yedekYolu}"
                : string.Empty;

            return new YuklemeSonucu
            {
                Notlar = new List<Not>(),
                Basarili = false,
                BozukDosyaYedeklendi = yedekYolu is not null,
                YedekDosyaYolu = yedekYolu,
                Mesaj = $"Not dosyası bozuk veya geçersiz JSON içeriyor ({ex.Message}).{yedekBilgisi}"
            };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new YuklemeSonucu
            {
                Notlar = new List<Not>(),
                Basarili = false,
                Mesaj = $"Not dosyası okunurken erişim/disk hatası oluştu: {ex.Message}"
            };
        }
    }

    /// <summary>
    /// Verilen not listesini JSON olarak serileştirip atomik biçimde diske kaydeder.
    /// </summary>
    public void Kaydet(IEnumerable<Not> notlar)
    {
        ArgumentNullException.ThrowIfNull(notlar);

        var klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrWhiteSpace(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        var siraliListe = notlar.ToList();
        var json = JsonSerializer.Serialize(siraliListe, _jsonSecenekleri);

        // Yazma sırasında kesinti olursa mevcut veriyi bozmamak için geçici dosyaya yazıp taşıyoruz.
        var geciciDosya = DosyaYolu + ".tmp";
        using (var writer = new StreamWriter(geciciDosya, append: false, Encoding.UTF8))
        {
            writer.Write(json);
        }

        File.Move(geciciDosya, DosyaYolu, overwrite: true);
    }

    /// <summary>
    /// Seçili notu okunabilir başlık ve tarih bilgileriyle düz metin (.txt) dosyasına aktarır.
    /// </summary>
    public void DisaAktarTxt(Not not, string hedefDosyaYolu)
    {
        ArgumentNullException.ThrowIfNull(not);
        if (string.IsNullOrWhiteSpace(hedefDosyaYolu))
        {
            throw new ArgumentException("Hedef dosya yolu boş olamaz.", nameof(hedefDosyaYolu));
        }

        var hedefKlasor = Path.GetDirectoryName(hedefDosyaYolu);
        if (!string.IsNullOrWhiteSpace(hedefKlasor))
        {
            Directory.CreateDirectory(hedefKlasor);
        }

        using var writer = new StreamWriter(hedefDosyaYolu, append: false, Encoding.UTF8);
        var baslik = string.IsNullOrWhiteSpace(not.Baslik) ? "Başlıksız Not" : not.Baslik;
        writer.WriteLine(baslik);
        writer.WriteLine(new string('=', Math.Max(baslik.Length, 20)));
        writer.WriteLine($"Kategori       : {not.Kategori}");
        writer.WriteLine($"Oluşturma      : {not.OlusturmaTarihi:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine($"Son Düzenleme  : {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine(new string('-', 40));
        writer.WriteLine();
        writer.Write(not.Icerik);
    }

    private string? BozukDosyayiYedekle()
    {
        try
        {
            if (!File.Exists(DosyaYolu))
            {
                return null;
            }

            var klasor = Path.GetDirectoryName(DosyaYolu) ?? string.Empty;
            var dosyaAdi = Path.GetFileNameWithoutExtension(DosyaYolu);
            var yedekAdi = $"{dosyaAdi}.corrupt.{DateTime.Now:yyyyMMdd_HHmmss}.bak";
            var yedekYolu = Path.Combine(klasor, yedekAdi);
            File.Copy(DosyaYolu, yedekYolu, overwrite: true);
            return yedekYolu;
        }
        catch
        {
            return null;
        }
    }
}
