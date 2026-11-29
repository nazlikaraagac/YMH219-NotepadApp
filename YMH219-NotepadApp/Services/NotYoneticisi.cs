using System.Text.Json;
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

    /// <summary>Kategori filtresinde gizli notları temsil eden özel değer.</summary>
    public const string GizliFiltre = "🔒 Gizli";

    private sealed record GizliVeri(string Baslik, string Icerik, string? Rtf);

    private readonly List<Not> _notlar = new();
    private readonly NotDeposu _depo;
    private readonly GizliKasa _kasa;

    public NotYoneticisi(NotDeposu? depo = null)
    {
        _depo = depo ?? new NotDeposu();
        var klasor = Path.GetDirectoryName(_depo.DosyaYolu) ?? ".";
        _kasa = new GizliKasa(Path.Combine(klasor, "vault.json"));
    }

    /// <summary>Gizli olmayan (her zaman görünür) notlar.</summary>
    public IReadOnlyList<Not> TumNotlar => _notlar.Where(n => !n.Gizli).ToList().AsReadOnly();

    public bool KasaAcik => _kasa.Acik;

    public bool KasaVarMi => _kasa.KasaVarMi;

    public int GizliNotSayisi => _notlar.Count(n => n.Gizli);

    public string VeriDosyaYolu => _depo.DosyaYolu;

    public YuklemeSonucu Yukle()
    {
        var sonuc = _depo.Yukle();
        _notlar.Clear();
        _notlar.AddRange(sonuc.Notlar.OrderByDescending(n => n.DuzenlemeTarihi));

        // Gizli notların içeriği diskte şifrelidir; kasa açıksa çöz, değilse kilitli bırak.
        foreach (var gizli in _notlar.Where(n => n.Gizli))
        {
            gizli.Icerik = string.Empty;
            gizli.ZenginIcerikRtf = null;
            gizli.Baslik = "Gizli Not";
            gizli.Kilitli = true;
            if (_kasa.Acik)
            {
                GizliNotuCoz(gizli);
            }
        }

        return sonuc;
    }

    public void Kaydet()
    {
        var kayitListesi = new List<Not>();
        foreach (var not in _notlar)
        {
            kayitListesi.Add(not.Gizli ? GizliNotuSifreliKopyala(not) : not);
        }

        _depo.Kaydet(kayitListesi);
    }

    // ---- Gizli not / kasa işlemleri ----

    public void KasaOlustur(string parola)
    {
        _kasa.Olustur(parola);
    }

    public bool KasaAc(string parola)
    {
        if (!_kasa.Ac(parola))
        {
            return false;
        }

        foreach (var gizli in _notlar.Where(n => n.Gizli && n.Kilitli))
        {
            GizliNotuCoz(gizli);
        }

        return true;
    }

    public void KasayiKilitle()
    {
        if (_kasa.Acik)
        {
            foreach (var gizli in _notlar.Where(n => n.Gizli && !n.Kilitli))
            {
                // Bellekteki düz içeriği şifreleyip temizle.
                gizli.SifreliVeri = GizliNotuSifreliKopyala(gizli).SifreliVeri;
                gizli.Icerik = string.Empty;
                gizli.ZenginIcerikRtf = null;
                gizli.Baslik = "Gizli Not";
                gizli.Kilitli = true;
            }
        }

        _kasa.Kilitle();
    }

    public void ParolaDegistir(string yeniParola)
    {
        _kasa.ParolaDegistir(yeniParola);
        Kaydet();
    }

    /// <summary>Parola unutulduğunda kasayı sıfırlar; tüm gizli notlar kalıcı olarak silinir.</summary>
    public int KasayiSifirla()
    {
        var silinen = _notlar.RemoveAll(n => n.Gizli);
        _kasa.Sifirla();
        Kaydet();
        return silinen;
    }

    public bool GizliDurumunuDegistir(Guid id, bool gizli)
    {
        var not = _notlar.FirstOrDefault(n => n.Id == id);
        if (not is null || !_kasa.Acik || not.Kilitli)
        {
            return false;
        }

        not.Gizli = gizli;
        not.SifreliVeri = null;
        return true;
    }

    private Not GizliNotuSifreliKopyala(Not not)
    {
        if (not.Kilitli)
        {
            // İçerik çözülmedi; mevcut şifreli veriyi aynen koru.
            return new Not
            {
                Id = not.Id, Baslik = "Gizli Not", Icerik = string.Empty, Kategori = "Gizli",
                OlusturmaTarihi = not.OlusturmaTarihi, DuzenlemeTarihi = not.DuzenlemeTarihi,
                Gizli = true, SifreliVeri = not.SifreliVeri
            };
        }

        var json = JsonSerializer.Serialize(new GizliVeri(not.Baslik, not.Icerik, not.ZenginIcerikRtf));
        return new Not
        {
            Id = not.Id, Baslik = "Gizli Not", Icerik = string.Empty, Kategori = "Gizli",
            OlusturmaTarihi = not.OlusturmaTarihi, DuzenlemeTarihi = not.DuzenlemeTarihi,
            Gizli = true, SifreliVeri = _kasa.Sifrele(json)
        };
    }

    private void GizliNotuCoz(Not not)
    {
        if (string.IsNullOrEmpty(not.SifreliVeri))
        {
            not.Kilitli = false;
            return;
        }

        try
        {
            var veri = JsonSerializer.Deserialize<GizliVeri>(_kasa.Coz(not.SifreliVeri));
            if (veri is null)
            {
                return;
            }

            not.Baslik = veri.Baslik;
            not.Icerik = veri.Icerik;
            not.ZenginIcerikRtf = veri.Rtf;
            not.Kilitli = false;
        }
        catch (Exception ex) when (ex is System.Security.Cryptography.CryptographicException
                                       or JsonException or FormatException)
        {
            not.Kilitli = true; // çözülemeyen not kilitli kalır
        }
    }

    public Not NotEkle(string baslik, string icerik, string? zenginIcerikRtf = null, string kategori = "Genel", bool gizli = false)
    {
        var simdi = DateTime.Now;
        var yeniNot = new Not
        {
            Id = Guid.NewGuid(),
            Baslik = NormalizeBaslik(baslik),
            Icerik = icerik ?? string.Empty,
            ZenginIcerikRtf = zenginIcerikRtf,
            Kategori = NormalizeKategori(kategori),
            Gizli = gizli && _kasa.Acik,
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
        var gizliGorunum = kategori == GizliFiltre;
        IEnumerable<Not> sorgu = gizliGorunum
            ? _notlar.Where(n => n.Gizli && !n.Kilitli)
            : _notlar.Where(n => !n.Gizli);

        if (!gizliGorunum && !string.IsNullOrWhiteSpace(kategori) &&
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
        foreach (var not in _notlar.Where(n => !n.Gizli))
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
