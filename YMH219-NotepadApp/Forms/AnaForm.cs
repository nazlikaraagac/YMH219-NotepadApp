using System.Diagnostics;
using System.Drawing.Drawing2D;
using YMH219_NotepadApp.Models;
using YMH219_NotepadApp.Services;
using YMH219_NotepadApp.Theme;

namespace YMH219_NotepadApp.Forms;

public partial class AnaForm : Form
{
    private readonly NotYoneticisi _yonetici;
    private Guid? _aktifNotId;
    private bool _yukleniyor;
    private bool _degisiklikVar;
    private bool _bicimCubuguGuncelleniyor;

    public AnaForm(NotYoneticisi? yonetici = null)
    {
        _yonetici = yonetici ?? new NotYoneticisi();
        InitializeComponent();
        GizliMenuKur();
        KategorileriDoldur();
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        var hedefBolme = Math.Clamp((int)(Width * 0.29), 260, 360);
        scAnaBolum.SplitterDistance = hedefBolme;

        NotlariDisktenYukle(ilkAcilis: true);
    }

    private void PnlUstBaslik_Paint(object? sender, PaintEventArgs e)
    {
        TemaPaleti.CizUcRenkliGecis(
            e.Graphics,
            pnlUstBaslik.ClientRectangle,
            TemaPaleti.MorAna,
            TemaPaleti.GecisOrta,
            TemaPaleti.MaviAna,
            LinearGradientMode.Horizontal);

        using var altCizgiKalem = new Pen(TemaPaleti.MaviKoyu, 2);
        e.Graphics.DrawLine(
            altCizgiKalem,
            0,
            pnlUstBaslik.Height - 1,
            pnlUstBaslik.Width,
            pnlUstBaslik.Height - 1);
    }

    private void KategorileriDoldur()
    {
        var seciliFiltre = cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";
        var mevcutNotKategori = cmbNotKategori.Text;

        var tumKategoriler = _yonetici.TumKategorileriGetir();

        _yukleniyor = true;
        try
        {
            cmbKategoriFiltre.Items.Clear();
            cmbKategoriFiltre.Items.Add("Tümü");
            foreach (var kat in tumKategoriler)
            {
                cmbKategoriFiltre.Items.Add(kat);
            }

            if (_yonetici.KasaAcik)
            {
                cmbKategoriFiltre.Items.Add(NotYoneticisi.GizliFiltre);
            }

            var filtreIndex = cmbKategoriFiltre.FindStringExact(seciliFiltre);
            cmbKategoriFiltre.SelectedIndex = filtreIndex >= 0 ? filtreIndex : 0;

            cmbNotKategori.Items.Clear();
            foreach (var kat in tumKategoriler)
            {
                cmbNotKategori.Items.Add(kat);
            }

            if (!string.IsNullOrWhiteSpace(mevcutNotKategori))
            {
                cmbNotKategori.Text = mevcutNotKategori;
            }
            else if (cmbNotKategori.Items.Count > 0)
            {
                cmbNotKategori.SelectedIndex = 0;
            }
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private void NotlariDisktenYukle(bool ilkAcilis)
    {
        var sonuc = _yonetici.Yukle();
        KategorileriDoldur();
        ListeyiYenile();

        if (!sonuc.Basarili)
        {
            DurumGuncelle($"Hata: {sonuc.Mesaj}", TemaPaleti.UyariKehribar);
            MessageBox.Show(
                sonuc.Mesaj,
                "Dosya Okuma Uyarısı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        else if (sonuc.DosyaBulunamadi)
        {
            DurumGuncelle(sonuc.Mesaj);
        }
        else
        {
            DurumGuncelle(sonuc.Mesaj);
        }

        if (lstNotlar.Items.Count > 0)
        {
            lstNotlar.SelectedIndex = 0;
        }
        else if (ilkAcilis)
        {
            YeniNotHazirla();
        }
    }

    private void ListeyiYenile(Guid? secilecekId = null)
    {
        var aranan = txtArama.Text;
        var kategoriFiltre = cmbKategoriFiltre.SelectedItem?.ToString();
        var filtrelenmis = _yonetici.AraVeFiltrele(aranan, kategoriFiltre);

        _yukleniyor = true;
        try
        {
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (var not in filtrelenmis)
            {
                lstNotlar.Items.Add(not);
            }
            lstNotlar.EndUpdate();

            var hedefId = secilecekId ?? _aktifNotId;
            if (hedefId.HasValue)
            {
                for (int i = 0; i < lstNotlar.Items.Count; i++)
                {
                    if (lstNotlar.Items[i] is Not item && item.Id == hedefId.Value)
                    {
                        lstNotlar.SelectedIndex = i;
                        break;
                    }
                }
            }
        }
        finally
        {
            _yukleniyor = false;
        }

        var gizliGorunum = kategoriFiltre == NotYoneticisi.GizliFiltre;
        var toplam = gizliGorunum ? filtrelenmis.Count : _yonetici.TumNotlar.Count;
        lblNotlarBaslik.Text = gizliGorunum ? "🔒 Gizli Notlar" : "Notlarım";
        lblNotSayisiRozet.Text = filtrelenmis.Count == toplam
            ? $"{toplam} not"
            : $"{filtrelenmis.Count}/{toplam} not";

        if (filtrelenmis.Count == 0)
        {
            lblBosListeMesaji.Text = toplam == 0
                ? "Henüz kayıtlı not yok.\n'+ Yeni Not' ile ilk notunuzu oluşturun."
                : "Arama veya filtre kriterine uyan not bulunamadı.";
            lblBosListeMesaji.Visible = true;
        }
        else
        {
            lblBosListeMesaji.Visible = false;
        }
    }

    private void YeniNotHazirla()
    {
        _yukleniyor = true;
        try
        {
            _aktifNotId = null;
            _degisiklikVar = false;
            tmrOtomatikKayit.Stop();
            lstNotlar.ClearSelected();

            txtBaslik.Clear();
            rtbIcerik.Clear();
            rtbIcerik.Font = new Font("Segoe UI", 11f);
            rtbIcerik.ForeColor = TemaPaleti.MetinAna;

            var seciliFiltre = cmbKategoriFiltre.SelectedItem?.ToString();
            cmbNotKategori.Text = !string.IsNullOrWhiteSpace(seciliFiltre) && seciliFiltre != "Tümü"
                ? seciliFiltre
                : "Genel";

            lblOlusturmaTarihi.Text = "Oluşturma: Henüz kaydedilmedi";
            lblDuzenlemeTarihi.Text = "Son Düzenleme: -";
            SayacGuncelle();
            BicimlendirmeCubugunuGuncelle();
        }
        finally
        {
            _yukleniyor = false;
        }

        txtBaslik.Focus();
        DurumGuncelle("Yeni not oluşturuluyor...");
    }

    private void NotuEditoreYukle(Not not)
    {
        _yukleniyor = true;
        try
        {
            _aktifNotId = not.Id;
            _degisiklikVar = false;
            tmrOtomatikKayit.Stop();

            txtBaslik.Text = not.Baslik;
            cmbNotKategori.Text = not.Kategori;

            rtbIcerik.Clear();
            if (!string.IsNullOrWhiteSpace(not.ZenginIcerikRtf))
            {
                try
                {
                    rtbIcerik.Rtf = not.ZenginIcerikRtf;
                }
                catch (ArgumentException)
                {
                    rtbIcerik.Text = not.Icerik;
                }
            }
            else
            {
                rtbIcerik.Text = not.Icerik;
            }

            lblOlusturmaTarihi.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}";
            lblDuzenlemeTarihi.Text = $"Son Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            SayacGuncelle();
            BicimlendirmeCubugunuGuncelle();
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    private bool NotuKaydet(bool sessiz = false)
    {
        tmrOtomatikKayit.Stop();

        var baslik = txtBaslik.Text.Trim();
        var duzIcerik = rtbIcerik.Text;
        var rtfIcerik = rtbIcerik.Rtf;
        var kategori = string.IsNullOrWhiteSpace(cmbNotKategori.Text)
            ? "Genel"
            : cmbNotKategori.Text.Trim();

        if (_aktifNotId is null && string.IsNullOrWhiteSpace(baslik) && string.IsNullOrWhiteSpace(duzIcerik))
        {
            if (!sessiz)
            {
                MessageBox.Show(
                    "Kaydedilecek bir başlık veya içerik giriniz.",
                    "Boş Not",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            return false;
        }

        try
        {
            Not kaydedilen;
            if (_aktifNotId is null)
            {
                kaydedilen = _yonetici.NotEkle(baslik, duzIcerik, rtfIcerik, kategori, SeciliFiltreGizli);
                _aktifNotId = kaydedilen.Id;
            }
            else
            {
                kaydedilen = _yonetici.NotGuncelle(_aktifNotId.Value, baslik, duzIcerik, rtfIcerik, kategori)
                    ?? _yonetici.NotEkle(baslik, duzIcerik, rtfIcerik, kategori);
                _aktifNotId = kaydedilen.Id;
            }

            _yonetici.Kaydet();
            _degisiklikVar = false;

            _yukleniyor = true;
            try
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text))
                {
                    txtBaslik.Text = kaydedilen.Baslik;
                }
                lblOlusturmaTarihi.Text = $"Oluşturma: {kaydedilen.OlusturmaTarihi:dd.MM.yyyy HH:mm}";
                lblDuzenlemeTarihi.Text = $"Son Düzenleme: {kaydedilen.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            }
            finally
            {
                _yukleniyor = false;
            }

            KategorileriDoldur();
            ListeyiYenile(kaydedilen.Id);
            DurumGuncelle($"✓ '{kaydedilen.Baslik}' kaydedildi ({DateTime.Now:HH:mm:ss})");
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DurumGuncelle($"Kaydetme hatası: {ex.Message}");
            if (!sessiz)
            {
                MessageBox.Show(
                    $"Notlar dosyaya kaydedilemedi:\n{ex.Message}",
                    "Kaydetme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            return false;
        }
    }

    private bool DegisiklikleriKontrolEtVeIsle()
    {
        if (!_degisiklikVar)
        {
            return true;
        }

        if (mnuOtomatikKaydet.Checked)
        {
            if (_aktifNotId is null &&
                string.IsNullOrWhiteSpace(txtBaslik.Text) &&
                string.IsNullOrWhiteSpace(rtbIcerik.Text))
            {
                _degisiklikVar = false;
                return true;
            }

            return NotuKaydet(sessiz: true);
        }

        var cevap = MessageBox.Show(
            "Mevcut notta kaydedilmemiş değişiklikler var. Kaydetmek ister misiniz?",
            "Kaydedilmemiş Değişiklikler",
            MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question);

        return cevap switch
        {
            DialogResult.Yes => NotuKaydet(sessiz: false),
            DialogResult.No => true,
            _ => false
        };
    }

    private void YeniNot_Click(object? sender, EventArgs e)
    {
        if (!DegisiklikleriKontrolEtVeIsle())
        {
            return;
        }

        YeniNotHazirla();
    }

    private void Kaydet_Click(object? sender, EventArgs e)
    {
        NotuKaydet(sessiz: false);
    }

    private void Sil_Click(object? sender, EventArgs e)
    {
        if (_aktifNotId is null)
        {
            if (!string.IsNullOrWhiteSpace(txtBaslik.Text) || !string.IsNullOrWhiteSpace(rtbIcerik.Text))
            {
                YeniNotHazirla();
                DurumGuncelle("Kaydedilmemiş taslak temizlendi.");
            }
            return;
        }

        var seciliNot = _yonetici.NotGetir(_aktifNotId.Value);
        if (seciliNot is null)
        {
            return;
        }

        var onay = MessageBox.Show(
            $"'{seciliNot.Baslik}' başlıklı notu kalıcı olarak silmek istiyor musunuz?",
            "Notu Sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            tmrOtomatikKayit.Stop();
            _yonetici.NotSil(seciliNot.Id);
            _yonetici.Kaydet();
            _aktifNotId = null;
            _degisiklikVar = false;

            KategorileriDoldur();
            ListeyiYenile();

            if (lstNotlar.Items.Count > 0)
            {
                lstNotlar.SelectedIndex = 0;
            }
            else
            {
                YeniNotHazirla();
            }

            DurumGuncelle($"'{seciliNot.Baslik}' silindi.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(
                $"Silme işlemi diske kaydedilirken hata oluştu:\n{ex.Message}",
                "Dosya Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void DisaAktarTxt_Click(object? sender, EventArgs e)
    {
        if (_degisiklikVar && !NotuKaydet(sessiz: false))
        {
            return;
        }

        Not? aktarilacak = _aktifNotId.HasValue ? _yonetici.NotGetir(_aktifNotId.Value) : null;
        if (aktarilacak is null)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) && string.IsNullOrWhiteSpace(rtbIcerik.Text))
            {
                MessageBox.Show(
                    "Dışa aktarmak için önce bir not seçin veya yazın.",
                    "Not Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            aktarilacak = new Not
            {
                Baslik = string.IsNullOrWhiteSpace(txtBaslik.Text) ? "Başlıksız Not" : txtBaslik.Text.Trim(),
                Icerik = rtbIcerik.Text,
                Kategori = string.IsNullOrWhiteSpace(cmbNotKategori.Text) ? "Genel" : cmbNotKategori.Text.Trim(),
                OlusturmaTarihi = DateTime.Now,
                DuzenlemeTarihi = DateTime.Now
            };
        }

        sfdDisaAktar.FileName = DosyaAdiTemizle(aktarilacak.Baslik) + ".txt";
        if (sfdDisaAktar.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _yonetici.DisaAktarTxt(aktarilacak, sfdDisaAktar.FileName);
            DurumGuncelle($"✓ Düz metin olarak dışa aktarıldı: {Path.GetFileName(sfdDisaAktar.FileName)}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            MessageBox.Show(
                $"Dışa aktarma sırasında hata oluştu:\n{ex.Message}",
                "Dışa Aktarma Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void YenidenYukle_Click(object? sender, EventArgs e)
    {
        if (!DegisiklikleriKontrolEtVeIsle())
        {
            return;
        }

        NotlariDisktenYukle(ilkAcilis: false);
    }

    private void VeriKlasorunuAc_Click(object? sender, EventArgs e)
    {
        try
        {
            var klasor = Path.GetDirectoryName(_yonetici.VeriDosyaYolu);
            if (string.IsNullOrWhiteSpace(klasor))
            {
                return;
            }

            Directory.CreateDirectory(klasor);
            Process.Start(new ProcessStartInfo
            {
                FileName = klasor,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Klasör açılamadı: {ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void OrnekNotlarEkle_Click(object? sender, EventArgs e)
    {
        if (!DegisiklikleriKontrolEtVeIsle())
        {
            return;
        }

        _yonetici.NotEkle(
            "YMH 219 - Dosya İşlemleri ve Serileştirme",
            "• System.IO (File, StreamReader, StreamWriter) kullanımı\n• System.Text.Json ile nesnelerin kalıcı hâle getirilmesi\n• Eksik ve bozuk dosya durumlarında hata yakalama",
            null,
            "Ders");

        _yonetici.NotEkle(
            "Ödev Teslim Kontrol Listesi",
            "1. GitHub deposu adı: YMH219-NotepadApp\n2. bin/, obj/, .vs/ klasörlerini .gitignore ile hariç tut\n3. README.md içine en az 2 ekran görüntüsü ekle",
            null,
            "Ödev");

        _yonetici.NotEkle(
            "Proje Tasarım Notları",
            "Mor (#543376) ve mavi (#385D97) ana renkleri arasında yumuşak geçişler, kategori rozetleri ve RichTextBox biçimlendirme araç çubuğu eklendi.",
            null,
            "Fikirler");

        _yonetici.Kaydet();
        KategorileriDoldur();
        ListeyiYenile();
        if (lstNotlar.Items.Count > 0)
        {
            lstNotlar.SelectedIndex = 0;
        }

        DurumGuncelle("✓ 3 örnek not eklendi ve kaydedildi.");
    }

    private void Hakkinda_Click(object? sender, EventArgs e)
    {
        using var dialog = new HakkindaForm(_yonetici.VeriDosyaYolu);
        dialog.ShowDialog(this);
    }

    private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_yukleniyor)
        {
            return;
        }

        if (lstNotlar.SelectedItem is not Not secilenNot)
        {
            return;
        }

        if (_aktifNotId == secilenNot.Id)
        {
            return;
        }

        if (!DegisiklikleriKontrolEtVeIsle())
        {
            // İptal edilirse önceki seçime geri dön.
            _yukleniyor = true;
            try
            {
                if (_aktifNotId.HasValue)
                {
                    for (int i = 0; i < lstNotlar.Items.Count; i++)
                    {
                        if (lstNotlar.Items[i] is Not item && item.Id == _aktifNotId.Value)
                        {
                            lstNotlar.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    lstNotlar.ClearSelected();
                }
            }
            finally
            {
                _yukleniyor = false;
            }
            return;
        }

        NotuEditoreYukle(secilenNot);
        DurumGuncelle($"'{secilenNot.Baslik}' açıldı.");
    }

    private void LstNotlar_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Delete && lstNotlar.SelectedItem is Not)
        {
            Sil_Click(sender, e);
            e.Handled = true;
        }
    }

    private void LstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstNotlar.Items.Count)
        {
            return;
        }

        if (lstNotlar.Items[e.Index] is not Not not)
        {
            return;
        }

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var bgFirca = new SolidBrush(TemaPaleti.SolPanelArkaPlan))
        {
            g.FillRectangle(bgFirca, e.Bounds);
        }

        var kartAlani = new Rectangle(
            e.Bounds.X + 2,
            e.Bounds.Y + 3,
            Math.Max(10, e.Bounds.Width - 6),
            Math.Max(10, e.Bounds.Height - 6));

        var secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        var (rozetBg, rozetYazi, kategoriSerit) = TemaPaleti.KategoriRenkleriGetir(not.Kategori);

        using (var kartYolu = TemaPaleti.YuvarlakKoseYoluOlustur(kartAlani, 8))
        {
            if (secili)
            {
                using var seciliFirca = new LinearGradientBrush(
                    kartAlani,
                    Color.FromArgb(236, 227, 248),
                    Color.FromArgb(226, 236, 250),
                    LinearGradientMode.Horizontal);
                g.FillPath(seciliFirca, kartYolu);
            }
            else
            {
                using var normalFirca = new SolidBrush(TemaPaleti.KartArkaPlan);
                g.FillPath(normalFirca, kartYolu);
            }

            using var kenarKalem = new Pen(secili ? TemaPaleti.MorAcik : TemaPaleti.AyiriciCizgi, secili ? 1.4f : 1f);
            g.DrawPath(kenarKalem, kartYolu);
        }

        // Sol dikey vurgu şeridi
        var seritAlani = new Rectangle(kartAlani.X + 1, kartAlani.Y + 8, 4, Math.Max(4, kartAlani.Height - 16));
        if (secili)
        {
            TemaPaleti.CizUcRenkliGecis(
                g,
                seritAlani,
                TemaPaleti.MorAna,
                TemaPaleti.GecisOrta,
                TemaPaleti.MaviAna,
                LinearGradientMode.Vertical);
        }
        else
        {
            using var seritFirca = new SolidBrush(kategoriSerit);
            g.FillRectangle(seritFirca, seritAlani);
        }

        // Kategori rozeti (sağ üst)
        using var rozetFont = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        var rozetMetin = string.IsNullOrWhiteSpace(not.Kategori) ? "Genel" : not.Kategori;
        var rozetBoyut = TextRenderer.MeasureText(g, rozetMetin, rozetFont);
        var rozetGenislik = Math.Min(92, rozetBoyut.Width + 10);
        var rozetDikdortgen = new Rectangle(
            kartAlani.Right - rozetGenislik - 10,
            kartAlani.Y + 9,
            rozetGenislik,
            19);

        using (var rozetYolu = TemaPaleti.YuvarlakKoseYoluOlustur(rozetDikdortgen, 6))
        using (var rozetFirca = new SolidBrush(rozetBg))
        {
            g.FillPath(rozetFirca, rozetYolu);
        }

        TextRenderer.DrawText(
            g,
            rozetMetin,
            rozetFont,
            rozetDikdortgen,
            rozetYazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        // Not başlığı
        var baslikAlani = new Rectangle(
            kartAlani.X + 12,
            kartAlani.Y + 8,
            Math.Max(40, rozetDikdortgen.Left - (kartAlani.X + 16)),
            22);

        using var baslikFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        var baslikMetin = string.IsNullOrWhiteSpace(not.Baslik) ? "Başlıksız Not" : not.Baslik;
        TextRenderer.DrawText(
            g,
            baslikMetin,
            baslikFont,
            baslikAlani,
            secili ? TemaPaleti.MorKoyu : TemaPaleti.MetinAna,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        // Kısa içerik özeti
        var ozetAlani = new Rectangle(
            kartAlani.X + 12,
            kartAlani.Y + 32,
            Math.Max(40, kartAlani.Width - 22),
            18);

        using var ozetFont = new Font("Segoe UI", 8.5f);
        TextRenderer.DrawText(
            g,
            not.KisaOzetGetir(55),
            ozetFont,
            ozetAlani,
            TemaPaleti.MetinIkincil,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        // Tarih
        var tarihAlani = new Rectangle(
            kartAlani.X + 12,
            kartAlani.Bottom - 21,
            Math.Max(40, kartAlani.Width - 22),
            16);

        using var tarihFont = new Font("Segoe UI", 7.8f);
        TextRenderer.DrawText(
            g,
            $"Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}",
            tarihFont,
            tarihAlani,
            secili ? TemaPaleti.MaviAna : TemaPaleti.MetinSoluk,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
    }

    private void AramaVeyaFiltre_Degisti(object? sender, EventArgs e)
    {
        btnAramaTemizle.Visible = !string.IsNullOrEmpty(txtArama.Text);
        if (_yukleniyor)
        {
            return;
        }

        ListeyiYenile(_aktifNotId);
    }

    private void IcerikVeyaBaslik_Degisti(object? sender, EventArgs e)
    {
        if (_yukleniyor)
        {
            return;
        }

        _degisiklikVar = true;
        SayacGuncelle();

        if (mnuOtomatikKaydet.Checked)
        {
            DurumGuncelle("Değişiklikler otomatik kaydediliyor...");
            tmrOtomatikKayit.Stop();
            tmrOtomatikKayit.Start();
        }
        else
        {
            DurumGuncelle("Kaydedilmemiş değişiklikler var (Ctrl+S ile kaydedin).");
        }
    }

    private void TmrOtomatikKayit_Tick(object? sender, EventArgs e)
    {
        tmrOtomatikKayit.Stop();
        if (!_degisiklikVar)
        {
            return;
        }

        if (_aktifNotId is null &&
            string.IsNullOrWhiteSpace(txtBaslik.Text) &&
            string.IsNullOrWhiteSpace(rtbIcerik.Text))
        {
            _degisiklikVar = false;
            return;
        }

        NotuKaydet(sessiz: true);
    }

    private void OtomatikKaydetToggle_CheckedChanged(object? sender, EventArgs e)
    {
        slblOtomatikKayit.Text = mnuOtomatikKaydet.Checked
            ? "Otomatik Kayıt: Açık"
            : "Otomatik Kayıt: Kapalı";

        if (!mnuOtomatikKaydet.Checked)
        {
            tmrOtomatikKayit.Stop();
        }
        else if (_degisiklikVar)
        {
            tmrOtomatikKayit.Start();
        }
    }

    private void RtbIcerik_SelectionChanged(object? sender, EventArgs e)
    {
        BicimlendirmeCubugunuGuncelle();
    }

    private void RtbIcerik_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!e.Control)
        {
            return;
        }

        if (e.KeyCode == Keys.B)
        {
            YaziStiliDegistir(FontStyle.Bold);
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.I)
        {
            YaziStiliDegistir(FontStyle.Italic);
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.U)
        {
            YaziStiliDegistir(FontStyle.Underline);
            e.SuppressKeyPress = true;
        }
    }

    private void YaziStiliDegistir(FontStyle hedefStil)
    {
        var mevcutFont = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
        var yeniStil = mevcutFont.Style.HasFlag(hedefStil)
            ? mevcutFont.Style & ~hedefStil
            : mevcutFont.Style | hedefStil;

        rtbIcerik.SelectionFont = new Font(mevcutFont.FontFamily, mevcutFont.Size, yeniStil);
        BicimlendirmeCubugunuGuncelle();
        rtbIcerik.Focus();
    }

    private void TsCmbYaziBoyutu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_bicimCubuguGuncelleniyor)
        {
            return;
        }

        if (!float.TryParse(tsCmbYaziBoyutu.SelectedItem?.ToString(), out var boyut))
        {
            return;
        }

        var mevcutFont = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
        rtbIcerik.SelectionFont = new Font(mevcutFont.FontFamily, boyut, mevcutFont.Style);
        rtbIcerik.Focus();
    }

    private void OzelMetinRengi_Click(object? sender, EventArgs e)
    {
        cdMetinRengi.Color = rtbIcerik.SelectionColor;
        if (cdMetinRengi.ShowDialog(this) == DialogResult.OK)
        {
            MetinRengiUygula(cdMetinRengi.Color);
        }
    }

    private void MetinRengiUygula(Color renk)
    {
        rtbIcerik.SelectionColor = renk;
        rtbIcerik.Focus();
    }

    private void BicimTemizle_Click(object? sender, EventArgs e)
    {
        if (rtbIcerik.SelectionLength == 0)
        {
            rtbIcerik.SelectAll();
        }

        rtbIcerik.SelectionFont = new Font("Segoe UI", 11f, FontStyle.Regular);
        rtbIcerik.SelectionColor = TemaPaleti.MetinAna;
        rtbIcerik.SelectionBullet = false;
        BicimlendirmeCubugunuGuncelle();
        rtbIcerik.Focus();
    }

    private void BicimlendirmeCubugunuGuncelle()
    {
        _bicimCubuguGuncelleniyor = true;
        try
        {
            var font = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
            tsBtnKalin.Checked = font.Bold;
            tsBtnItalik.Checked = font.Italic;
            tsBtnAltiCizili.Checked = font.Underline;
            tsBtnMaddeIsareti.Checked = rtbIcerik.SelectionBullet;

            var boyutMetni = Math.Round(font.Size).ToString();
            if (tsCmbYaziBoyutu.Items.Contains(boyutMetni))
            {
                tsCmbYaziBoyutu.SelectedItem = boyutMetni;
            }
        }
        finally
        {
            _bicimCubuguGuncelleniyor = false;
        }
    }

    private void SayacGuncelle()
    {
        var metin = rtbIcerik.Text ?? string.Empty;
        var karakterSayisi = metin.Length;
        var kelimeSayisi = string.IsNullOrWhiteSpace(metin)
            ? 0
            : metin.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

        slblKarakterKelime.Text = $"{karakterSayisi} karakter · {kelimeSayisi} kelime";
    }

    private void DurumGuncelle(string mesaj, Color? _ = null)
    {
        slblDurum.Text = mesaj;
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        tmrOtomatikKayit.Stop();
        if (!DegisiklikleriKontrolEtVeIsle())
        {
            e.Cancel = true;
        }
    }

    private static string DosyaAdiTemizle(string ad)
    {
        var gecersizler = Path.GetInvalidFileNameChars();
        var temiz = new string(ad.Select(c => gecersizler.Contains(c) ? '_' : c).ToArray()).Trim();
        return string.IsNullOrWhiteSpace(temiz) ? "not" : temiz;
    }
}
