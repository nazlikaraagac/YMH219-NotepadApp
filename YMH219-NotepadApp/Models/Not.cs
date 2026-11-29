namespace YMH219_NotepadApp.Models;

/// <summary>
/// Tek bir not kaydını temsil eden varlık sınıfı.
/// </summary>
public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Baslik { get; set; } = string.Empty;

    /// <summary>
    /// Arama, önizleme ve .txt dışa aktarma için düz metin içeriği.
    /// </summary>
    public string Icerik { get; set; } = string.Empty;

    /// <summary>
    /// RichTextBox biçimlendirmesini (kalın, italik, renk vb.) koruyan RTF verisi.
    /// </summary>
    public string? ZenginIcerikRtf { get; set; }

    public string Kategori { get; set; } = "Genel";

    /// <summary>Gizli not mu? Gizli notlar yalnızca kasa açıkken görünür ve diskte şifreli saklanır.</summary>
    public bool Gizli { get; set; }

    /// <summary>Gizli notun şifrelenmiş (başlık + içerik) verisi. Düz not için null.</summary>
    public string? SifreliVeri { get; set; }

    /// <summary>Çalışma zamanı durumu: gizli not şu an kilitli (içeriği çözülmemiş) mi?</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool Kilitli { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// Liste görünümünde gösterilecek tek satırlık kısa içerik özeti.
    /// </summary>
    public string KisaOzetGetir(int maksimumUzunluk = 65)
    {
        if (string.IsNullOrWhiteSpace(Icerik))
        {
            return "İçerik boş...";
        }

        var tekSatir = Icerik
            .Replace("\r\n", " ")
            .Replace('\n', ' ')
            .Replace('\r', ' ')
            .Trim();

        return tekSatir.Length <= maksimumUzunluk
            ? tekSatir
            : tekSatir[..maksimumUzunluk].TrimEnd() + "...";
    }

    public override string ToString()
    {
        var gosterilenBaslik = string.IsNullOrWhiteSpace(Baslik) ? "Başlıksız Not" : Baslik;
        return $"{gosterilenBaslik} [{Kategori}] - {DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
    }
}
