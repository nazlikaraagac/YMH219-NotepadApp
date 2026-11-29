using YMH219_NotepadApp.Services;
using YMH219_NotepadApp.Theme;

namespace YMH219_NotepadApp.Forms;

/// <summary>AnaForm'un gizli notlar (parola korumalı kasa) ile ilgili kısmı.</summary>
public partial class AnaForm
{
    private ToolStripMenuItem _mnuGizli = null!;
    private ToolStripMenuItem _mnuKasaKilit = null!;
    private ToolStripMenuItem _mnuGizliYap = null!;
    private ToolStripMenuItem _mnuParolaDegistir = null!;
    private ToolStripMenuItem _mnuKasaSifirla = null!;

    private void GizliMenuKur()
    {
        _mnuGizli = new ToolStripMenuItem("Gizli Notlar");
        _mnuKasaKilit = new ToolStripMenuItem("Gizli Bölümün Kilidini Aç...", null, KasaKilit_Click);
        _mnuGizliYap = new ToolStripMenuItem("Seçili Notu Gizli Yap", null, GizliYap_Click);
        _mnuParolaDegistir = new ToolStripMenuItem("Ana Parolayı Değiştir...", null, ParolaDegistir_Click);
        _mnuKasaSifirla = new ToolStripMenuItem("Parolamı Unuttum / Kasayı Sıfırla...", null, KasaSifirla_Click);

        _mnuGizli.DropDownItems.AddRange([
            _mnuKasaKilit,
            new ToolStripSeparator(),
            _mnuGizliYap,
            _mnuParolaDegistir,
            new ToolStripSeparator(),
            _mnuKasaSifirla
        ]);
        _mnuGizli.DropDownOpening += (_, _) => GizliMenuGuncelle();

        var yardimIndex = msAnaMenu.Items.IndexOf(mnuYardim);
        msAnaMenu.Items.Insert(yardimIndex < 0 ? msAnaMenu.Items.Count : yardimIndex, _mnuGizli);

        // Menüyü gözden kaçırmamak için üst şeritte de görünür bir düğme.
        _btnGizli = new Button
        {
            Size = new Size(108, 36),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(btnYeniNot.Left - 116, btnYeniNot.Top)
        };
        StilBaslikButonuUygula(_btnGizli, TemaPaleti.MorKoyu, TemaPaleti.GecisOrta);
        _btnGizli.Click += KasaKilit_Click;
        pnlUstBaslik.Controls.Add(_btnGizli);

        GizliMenuGuncelle();
    }

    private Button _btnGizli = null!;

    private bool SeciliFiltreGizli =>
        cmbKategoriFiltre.SelectedItem?.ToString() == NotYoneticisi.GizliFiltre;

    private void GizliMenuGuncelle()
    {
        _btnGizli.Text = _yonetici.KasaAcik ? "🔓 Kilitle" : "🔒 Gizli";
        var acik = _yonetici.KasaAcik;
        _mnuKasaKilit.Text = acik
            ? "Gizli Bölümü Kilitle"
            : _yonetici.KasaVarMi ? "Gizli Bölümün Kilidini Aç..." : "Gizli Bölüm Oluştur (Ana Parola Belirle)...";
        _mnuGizliYap.Enabled = acik;
        _mnuParolaDegistir.Enabled = acik;
        _mnuKasaSifirla.Enabled = _yonetici.KasaVarMi;

        var seciliGizli = _aktifNotId.HasValue && _yonetici.NotGetir(_aktifNotId.Value) is { Gizli: true };
        _mnuGizliYap.Text = seciliGizli ? "Seçili Notu Gizliden Çıkar" : "Seçili Notu Gizli Yap";
    }

    private void KasaKilit_Click(object? sender, EventArgs e)
    {
        if (_yonetici.KasaAcik)
        {
            KasayiKilitle();
        }
        else
        {
            KasayiAc();
        }
    }

    private void KasayiAc()
    {
        if (!_yonetici.KasaVarMi)
        {
            using var yeni = new ParolaForm(
                "Gizli Bölüm Oluştur",
                "Gizli notlarınızı korumak için bir ana parola belirleyin. Parola unutulursa gizli notlar kurtarılamaz.",
                yeniParola: true);
            if (yeni.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _yonetici.KasaOlustur(yeni.Parola);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Gizli bölüm oluşturulamadı:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        else
        {
            using var sor = new ParolaForm("Gizli Bölümün Kilidini Aç", "Gizli notları görmek için ana parolanızı girin.", false);
            if (sor.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (!_yonetici.KasaAc(sor.Parola))
            {
                MessageBox.Show("Parola yanlış.", "Kilit Açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumGuncelle("Gizli bölüm: yanlış parola.");
                return;
            }
        }

        KategorileriDoldur();
        GizliMenuGuncelle();
        cmbKategoriFiltre.SelectedItem = NotYoneticisi.GizliFiltre; // listeyi gizli görünüme geçirir
        DurumGuncelle($"🔓 Gizli bölüm açıldı ({_yonetici.GizliNotSayisi} gizli not).");
    }

    private void KasayiKilitle()
    {
        if (!DegisiklikleriKontrolEtVeIsle())
        {
            return;
        }

        var aktifGizliydi = _aktifNotId.HasValue && _yonetici.NotGetir(_aktifNotId.Value) is { Gizli: true };

        try
        {
            _yonetici.Kaydet();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Notlar kaydedilemedi, bölüm kilitlenmedi:\n{ex.Message}", "Kaydetme Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _yonetici.KasayiKilitle();
        GizliMenuGuncelle();

        KategorileriDoldur(); // gizli filtre seçeneğini kaldırır, filtre "Tümü"ne döner
        if (aktifGizliydi)
        {
            YeniNotHazirla();
        }

        ListeyiYenile();
        DurumGuncelle("🔒 Gizli bölüm kilitlendi.");
    }

    private void GizliYap_Click(object? sender, EventArgs e)
    {
        if (!_yonetici.KasaAcik)
        {
            return;
        }

        if (_aktifNotId is null && !NotuKaydet())
        {
            return; // kaydedilecek içerik yok
        }

        if (_aktifNotId is not Guid id || _yonetici.NotGetir(id) is not { } not)
        {
            return;
        }

        if (_degisiklikVar && !NotuKaydet(sessiz: true))
        {
            return;
        }

        var yeniDurum = !not.Gizli;
        if (!_yonetici.GizliDurumunuDegistir(id, yeniDurum))
        {
            return;
        }

        try
        {
            _yonetici.Kaydet();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Değişiklik kaydedilemedi:\n{ex.Message}", "Kaydetme Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var baslik = not.Baslik;
        YeniNotHazirla();
        KategorileriDoldur();
        ListeyiYenile();
        DurumGuncelle(yeniDurum
            ? $"🔒 '{baslik}' gizli bölüme taşındı."
            : $"'{baslik}' gizliden çıkarıldı.");
    }

    private void ParolaDegistir_Click(object? sender, EventArgs e)
    {
        if (!_yonetici.KasaAcik)
        {
            return;
        }

        using var form = new ParolaForm("Ana Parolayı Değiştir", "Yeni ana parolanızı belirleyin.", yeniParola: true);
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _yonetici.ParolaDegistir(form.Parola);
            DurumGuncelle("Ana parola değiştirildi, gizli notlar yeniden şifrelendi.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Parola değiştirilemedi:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void KasaSifirla_Click(object? sender, EventArgs e)
    {
        var cevap = MessageBox.Show(
            $"Kasa sıfırlanırsa ana parola kaldırılır ve tüm gizli notlar ({_yonetici.GizliNotSayisi} adet) " +
            "KALICI OLARAK SİLİNİR. Bu işlem geri alınamaz.\n\nDevam edilsin mi?",
            "Gizli Kasayı Sıfırla",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (cevap != DialogResult.Yes)
        {
            return;
        }

        var aktifGizliydi = _aktifNotId.HasValue && _yonetici.NotGetir(_aktifNotId.Value) is { Gizli: true };

        try
        {
            var silinen = _yonetici.KasayiSifirla();
            GizliMenuGuncelle();
            KategorileriDoldur();
            if (aktifGizliydi)
            {
                YeniNotHazirla();
            }

            ListeyiYenile();
            DurumGuncelle($"Gizli kasa sıfırlandı, {silinen} gizli not silindi.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Kasa sıfırlanamadı:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
