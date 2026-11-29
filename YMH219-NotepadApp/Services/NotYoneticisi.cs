using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

/// <summary>
/// Not koleksiyonunu (List&lt;Not&gt;) yöneten, arama/filtreleme ve CRUD iş kurallarını yürüten servis.
/// </summary>
public class NotYoneticisi
{
    public static readonly IReadOnlyList<string> VarsayilanKategoriler =
    [
        "Genel",
        "Ders",
        "Ödev",
        "Kişisel",
        "İş",
        "Fikirler"
    ];

    private readonly List<Not> _notlar = new();
    private readonly NotDeposu _depo;

    public NotYoneticisi(NotDeposu? depo = null)
    {
        _depo = depo ?? new NotDeposu();
    }

    public IReadOnlyList<Not> TumNotlar => _notlar.AsReadOnly();

    public string VeriDosyaYolu => _depo.DosyaYolu;

    public YuklemeSonucu Yukle()
    {
        var sonuc = _depo.Yukle();
        _notlar.Clear();
        _notlar.AddRange(sonuc.Notlar.OrderByDescending(n => n.DuzenlemeTarihi));
        return sonuc;
    }

    public void Kaydet()
    {
        _depo.Kaydet(_notlar);
    }

    public Not NotEkle(string baslik, string icerik, string? zenginIcerikRtf = null, string kategori = "Genel")
    {
        var simdi = DateTime.Now;
        var yeniNot = new Not
        {
            Id = Guid.NewGuid(),
            Baslik = NormalizeBaslik(baslik),
            Icerik = icerik ?? string.Empty,
            ZenginIcerikRtf = zenginIcerikRtf,
            Kategori = NormalizeKategori(kategori),
            OlusturmaTarihi = simdi,
            DuzenlemeTarihi = simdi
        };

        _notlar.Insert(0, yeniNot);
        return yeniNot;
    }

    public Not? NotGuncelle(Guid id, string baslik, string icerik, string? zenginIcerikRtf = null, string kategori = "Genel")
    {
        var mevcut = _notlar.FirstOrDefault(n => n.Id == id);
        if (mevcut is null)
        {
            return null;
        }

        mevcut.Baslik = NormalizeBaslik(baslik);
        mevcut.Icerik = icerik ?? string.Empty;
        mevcut.ZenginIcerikRtf = zenginIcerikRtf;
        mevcut.Kategori = NormalizeKategori(kategori);
        mevcut.DuzenlemeTarihi = DateTime.Now;

        // En son düzenlenen notu üstte tut.
        _notlar.Remove(mevcut);
        _notlar.Insert(0, mevcut);
        return mevcut;
    }

    public bool NotSil(Guid id)
    {
        var mevcut = _notlar.FirstOrDefault(n => n.Id == id);
        if (mevcut is null)
        {
            return false;
        }

        return _notlar.Remove(mevcut);
    }

    public Not? NotGetir(Guid id)
    {
        return _notlar.FirstOrDefault(n => n.Id == id);
    }

    public List<Not> AraVeFiltrele(string? aramaMetni, string? kategori = null)
    {
        IEnumerable<Not> sorgu = _notlar;

        if (!string.IsNullOrWhiteSpace(kategori) &&
            !string.Equals(kategori, "Tümü", StringComparison.CurrentCultureIgnoreCase))
        {
            sorgu = sorgu.Where(n => string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(aramaMetni))
        {
            var aranan = aramaMetni.Trim();
            sorgu = sorgu.Where(n =>
                n.Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                n.Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                n.Kategori.Contains(aranan, StringComparison.CurrentCultureIgnoreCase));
        }

        return sorgu.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
    }

    public List<string> TumKategorileriGetir()
    {
        var kategoriler = new HashSet<string>(VarsayilanKategoriler, StringComparer.CurrentCultureIgnoreCase);
        foreach (var not in _notlar)
        {
            if (!string.IsNullOrWhiteSpace(not.Kategori))
            {
                kategoriler.Add(not.Kategori.Trim());
            }
        }

        return kategoriler.ToList();
    }

    public void DisaAktarTxt(Not not, string hedefDosyaYolu)
    {
        _depo.DisaAktarTxt(not, hedefDosyaYolu);
    }

    private static string NormalizeBaslik(string? baslik)
    {
        var temiz = baslik?.Trim() ?? string.Empty;
        return string.IsNullOrEmpty(temiz) ? "Başlıksız Not" : temiz;
    }

    private static string NormalizeKategori(string? kategori)
    {
        var temiz = kategori?.Trim() ?? string.Empty;
        return string.IsNullOrEmpty(temiz) ? "Genel" : temiz;
    }
}
