#nullable enable
using System.ComponentModel;
using YMH219_NotepadApp.Theme;

namespace YMH219_NotepadApp.Forms;

partial class AnaForm
{
    private IContainer? components;

    private MenuStrip msAnaMenu = null!;
    private ToolStripMenuItem mnuDosya = null!;
    private ToolStripMenuItem mnuYeniNot = null!;
    private ToolStripMenuItem mnuKaydet = null!;
    private ToolStripMenuItem mnuDisaAktarTxt = null!;
    private ToolStripMenuItem mnuYenidenYukle = null!;
    private ToolStripMenuItem mnuVeriKlasorunuAc = null!;
    private ToolStripMenuItem mnuCikis = null!;

    private ToolStripMenuItem mnuDuzenle = null!;
    private ToolStripMenuItem mnuNotuSil = null!;
    private ToolStripMenuItem mnuBicimTemizle = null!;
    private ToolStripMenuItem mnuTumunuSec = null!;

    private ToolStripMenuItem mnuGorunum = null!;
    private ToolStripMenuItem mnuOtomatikKaydet = null!;
    private ToolStripMenuItem mnuOrnekNotlarEkle = null!;

    private ToolStripMenuItem mnuYardim = null!;
    private ToolStripMenuItem mnuHakkinda = null!;

    private Panel pnlUstBaslik = null!;
    private Label lblUygulamaBaslik = null!;
    private Label lblUygulamaAltBaslik = null!;
    private Button btnYeniNot = null!;
    private Button btnKaydet = null!;
    private Button btnDisaAktar = null!;
    private Button btnSil = null!;

    private SplitContainer scAnaBolum = null!;
    private Panel pnlSolListe = null!;
    private Panel pnlSolUst = null!;
    private Label lblNotlarBaslik = null!;
    private Label lblNotSayisiRozet = null!;
    private Panel pnlAramaKutusu = null!;
    private TextBox txtArama = null!;
    private Button btnAramaTemizle = null!;
    private ComboBox cmbKategoriFiltre = null!;
    private ListBox lstNotlar = null!;
    private Label lblBosListeMesaji = null!;

    private Panel pnlSagEditor = null!;
    private Panel pnlNotUstBilgi = null!;
    private TextBox txtBaslik = null!;
    private Label lblKategoriSec = null!;
    private ComboBox cmbNotKategori = null!;
    private Label lblOlusturmaTarihi = null!;
    private Label lblDuzenlemeTarihi = null!;

    private ToolStrip tsBicimlendirme = null!;
    private ToolStripButton tsBtnKalin = null!;
    private ToolStripButton tsBtnItalik = null!;
    private ToolStripButton tsBtnAltiCizili = null!;
    private ToolStripComboBox tsCmbYaziBoyutu = null!;
    private ToolStripDropDownButton tsBtnYaziRengi = null!;
    private ToolStripMenuItem tsRenkKoyu = null!;
    private ToolStripMenuItem tsRenkMor = null!;
    private ToolStripMenuItem tsRenkMavi = null!;
    private ToolStripMenuItem tsRenkOzel = null!;
    private ToolStripButton tsBtnMaddeIsareti = null!;
    private ToolStripButton tsBtnBicimTemizle = null!;

    private Panel pnlEditorCerceve = null!;
    private RichTextBox rtbIcerik = null!;

    private StatusStrip ssDurumCubugu = null!;
    private ToolStripStatusLabel slblDurum = null!;
    private ToolStripStatusLabel slblKarakterKelime = null!;
    private ToolStripStatusLabel slblOtomatikKayit = null!;

    private SaveFileDialog sfdDisaAktar = null!;
    private ColorDialog cdMetinRengi = null!;
    private System.Windows.Forms.Timer tmrOtomatikKayit = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();

        msAnaMenu = new MenuStrip();
        mnuDosya = new ToolStripMenuItem();
        mnuYeniNot = new ToolStripMenuItem();
        mnuKaydet = new ToolStripMenuItem();
        mnuDisaAktarTxt = new ToolStripMenuItem();
        mnuYenidenYukle = new ToolStripMenuItem();
        mnuVeriKlasorunuAc = new ToolStripMenuItem();
        mnuCikis = new ToolStripMenuItem();
        mnuDuzenle = new ToolStripMenuItem();
        mnuNotuSil = new ToolStripMenuItem();
        mnuBicimTemizle = new ToolStripMenuItem();
        mnuTumunuSec = new ToolStripMenuItem();
        mnuGorunum = new ToolStripMenuItem();
        mnuOtomatikKaydet = new ToolStripMenuItem();
        mnuOrnekNotlarEkle = new ToolStripMenuItem();
        mnuYardim = new ToolStripMenuItem();
        mnuHakkinda = new ToolStripMenuItem();

        pnlUstBaslik = new Panel();
        lblUygulamaBaslik = new Label();
        lblUygulamaAltBaslik = new Label();
        btnYeniNot = new Button();
        btnKaydet = new Button();
        btnDisaAktar = new Button();
        btnSil = new Button();

        scAnaBolum = new SplitContainer();
        pnlSolListe = new Panel();
        pnlSolUst = new Panel();
        lblNotlarBaslik = new Label();
        lblNotSayisiRozet = new Label();
        pnlAramaKutusu = new Panel();
        txtArama = new TextBox();
        btnAramaTemizle = new Button();
        cmbKategoriFiltre = new ComboBox();
        lstNotlar = new ListBox();
        lblBosListeMesaji = new Label();

        pnlSagEditor = new Panel();
        pnlNotUstBilgi = new Panel();
        txtBaslik = new TextBox();
        lblKategoriSec = new Label();
        cmbNotKategori = new ComboBox();
        lblOlusturmaTarihi = new Label();
        lblDuzenlemeTarihi = new Label();

        tsBicimlendirme = new ToolStrip();
        tsBtnKalin = new ToolStripButton();
        tsBtnItalik = new ToolStripButton();
        tsBtnAltiCizili = new ToolStripButton();
        tsCmbYaziBoyutu = new ToolStripComboBox();
        tsBtnYaziRengi = new ToolStripDropDownButton();
        tsRenkKoyu = new ToolStripMenuItem();
        tsRenkMor = new ToolStripMenuItem();
        tsRenkMavi = new ToolStripMenuItem();
        tsRenkOzel = new ToolStripMenuItem();
        tsBtnMaddeIsareti = new ToolStripButton();
        tsBtnBicimTemizle = new ToolStripButton();

        pnlEditorCerceve = new Panel();
        rtbIcerik = new RichTextBox();

        ssDurumCubugu = new StatusStrip();
        slblDurum = new ToolStripStatusLabel();
        slblKarakterKelime = new ToolStripStatusLabel();
        slblOtomatikKayit = new ToolStripStatusLabel();

        sfdDisaAktar = new SaveFileDialog();
        cdMetinRengi = new ColorDialog();
        tmrOtomatikKayit = new System.Windows.Forms.Timer(components);

        msAnaMenu.SuspendLayout();
        pnlUstBaslik.SuspendLayout();
        ((ISupportInitialize)scAnaBolum).BeginInit();
        scAnaBolum.Panel1.SuspendLayout();
        scAnaBolum.Panel2.SuspendLayout();
        scAnaBolum.SuspendLayout();
        pnlSolListe.SuspendLayout();
        pnlSolUst.SuspendLayout();
        pnlAramaKutusu.SuspendLayout();
        pnlSagEditor.SuspendLayout();
        pnlNotUstBilgi.SuspendLayout();
        tsBicimlendirme.SuspendLayout();
        pnlEditorCerceve.SuspendLayout();
        ssDurumCubugu.SuspendLayout();
        SuspendLayout();

        //
        // MenuStrip
        //
        msAnaMenu.Dock = DockStyle.Top;
        msAnaMenu.Font = new Font("Segoe UI", 9.5f);
        msAnaMenu.Padding = new Padding(8, 3, 8, 3);
        msAnaMenu.Renderer = new MorMaviMenuRenderer();
        msAnaMenu.Items.AddRange([mnuDosya, mnuDuzenle, mnuGorunum, mnuYardim]);

        mnuDosya.Text = "Dosya";
        mnuDosya.DropDownItems.AddRange([
            mnuYeniNot,
            mnuKaydet,
            mnuDisaAktarTxt,
            new ToolStripSeparator(),
            mnuYenidenYukle,
            mnuVeriKlasorunuAc,
            new ToolStripSeparator(),
            mnuCikis
        ]);

        mnuYeniNot.Text = "Yeni Not";
        mnuYeniNot.ShortcutKeys = Keys.Control | Keys.N;
        mnuYeniNot.Click += YeniNot_Click;

        mnuKaydet.Text = "Kaydet";
        mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
        mnuKaydet.Click += Kaydet_Click;

        mnuDisaAktarTxt.Text = "Düz Metin (.txt) Olarak Dışa Aktar...";
        mnuDisaAktarTxt.ShortcutKeys = Keys.Control | Keys.E;
        mnuDisaAktarTxt.Click += DisaAktarTxt_Click;

        mnuYenidenYukle.Text = "Dosyadan Yeniden Yükle";
        mnuYenidenYukle.ShortcutKeys = Keys.F5;
        mnuYenidenYukle.Click += YenidenYukle_Click;

        mnuVeriKlasorunuAc.Text = "Veri Klasörünü Aç";
        mnuVeriKlasorunuAc.Click += VeriKlasorunuAc_Click;

        mnuCikis.Text = "Çıkış";
        mnuCikis.ShortcutKeys = Keys.Alt | Keys.F4;
        mnuCikis.Click += (_, _) => Close();

        mnuDuzenle.Text = "Düzenle";
        mnuDuzenle.DropDownItems.AddRange([
            mnuNotuSil,
            new ToolStripSeparator(),
            mnuBicimTemizle,
            mnuTumunuSec
        ]);

        mnuNotuSil.Text = "Seçili Notu Sil";
        mnuNotuSil.Click += Sil_Click;

        mnuBicimTemizle.Text = "Seçili Metin Biçimini Temizle";
        mnuBicimTemizle.Click += BicimTemizle_Click;

        mnuTumunuSec.Text = "İçeriğin Tümünü Seç";
        mnuTumunuSec.Click += (_, _) => { rtbIcerik.Focus(); rtbIcerik.SelectAll(); };

        mnuGorunum.Text = "Seçenekler";
        mnuGorunum.DropDownItems.AddRange([
            mnuOtomatikKaydet,
            new ToolStripSeparator(),
            mnuOrnekNotlarEkle
        ]);

        mnuOtomatikKaydet.Text = "Otomatik Kaydetme";
        mnuOtomatikKaydet.CheckOnClick = true;
        mnuOtomatikKaydet.Checked = true;
        mnuOtomatikKaydet.CheckedChanged += OtomatikKaydetToggle_CheckedChanged;

        mnuOrnekNotlarEkle.Text = "Örnek Ders Notları Ekle";
        mnuOrnekNotlarEkle.Click += OrnekNotlarEkle_Click;

        mnuYardim.Text = "Yardım";
        mnuYardim.DropDownItems.Add(mnuHakkinda);

        mnuHakkinda.Text = "Uygulama Hakkında...";
        mnuHakkinda.Click += Hakkinda_Click;

        //
        // Üst Gradient Başlık Paneli
        //
        pnlUstBaslik.Dock = DockStyle.Top;
        pnlUstBaslik.Size = new Size(1120, 68);
        pnlUstBaslik.Padding = new Padding(18, 10, 18, 10);
        pnlUstBaslik.Paint += PnlUstBaslik_Paint;

        lblUygulamaBaslik.Text = "Not Defteri";
        lblUygulamaBaslik.ForeColor = Color.White;
        lblUygulamaBaslik.BackColor = Color.Transparent;
        lblUygulamaBaslik.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
        lblUygulamaBaslik.AutoSize = true;
        lblUygulamaBaslik.Location = new Point(18, 10);

        lblUygulamaAltBaslik.Text = "YMH 219 · Dosya İşlemleri ve JSON Serileştirme";
        lblUygulamaAltBaslik.ForeColor = Color.FromArgb(228, 232, 248);
        lblUygulamaAltBaslik.BackColor = Color.Transparent;
        lblUygulamaAltBaslik.Font = new Font("Segoe UI", 9f);
        lblUygulamaAltBaslik.AutoSize = true;
        lblUygulamaAltBaslik.Location = new Point(20, 40);

        btnYeniNot.Text = "+ Yeni Not";
        btnYeniNot.Size = new Size(108, 36);
        btnYeniNot.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnYeniNot.Location = new Point(668, 16);
        StilBaslikButonuUygula(btnYeniNot, Color.FromArgb(118, 84, 158), Color.FromArgb(136, 100, 178));
        btnYeniNot.Click += YeniNot_Click;

        btnKaydet.Text = "Kaydet";
        btnKaydet.Size = new Size(96, 36);
        btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKaydet.Location = new Point(784, 16);
        StilBaslikButonuUygula(btnKaydet, TemaPaleti.MaviAcik, TemaPaleti.MaviAna);
        btnKaydet.Click += Kaydet_Click;

        btnDisaAktar.Text = ".txt Dışa Aktar";
        btnDisaAktar.Size = new Size(122, 36);
        btnDisaAktar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDisaAktar.Location = new Point(888, 16);
        StilBaslikButonuUygula(btnDisaAktar, TemaPaleti.MaviAna, TemaPaleti.MaviKoyu);
        btnDisaAktar.Click += DisaAktarTxt_Click;

        btnSil.Text = "Sil";
        btnSil.Size = new Size(82, 36);
        btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSil.Location = new Point(1018, 16);
        StilBaslikButonuUygula(btnSil, TemaPaleti.SilButon, TemaPaleti.SilButonHover);
        btnSil.Click += Sil_Click;

        pnlUstBaslik.Controls.AddRange([
            lblUygulamaBaslik,
            lblUygulamaAltBaslik,
            btnYeniNot,
            btnKaydet,
            btnDisaAktar,
            btnSil
        ]);

        //
        // SplitContainer
        //
        scAnaBolum.Dock = DockStyle.Fill;
        scAnaBolum.Size = new Size(1120, 574);
        scAnaBolum.BackColor = TemaPaleti.AyiriciCizgi;
        scAnaBolum.SplitterWidth = 5;
        scAnaBolum.Panel1MinSize = 220;
        scAnaBolum.Panel2MinSize = 400;
        scAnaBolum.SplitterDistance = 310;

        //
        // Sol Liste Paneli
        //
        pnlSolListe.Dock = DockStyle.Fill;
        pnlSolListe.Size = new Size(310, 574);
        pnlSolListe.BackColor = TemaPaleti.SolPanelArkaPlan;
        pnlSolListe.Padding = new Padding(12, 12, 10, 12);

        pnlSolUst.Dock = DockStyle.Top;
        pnlSolUst.Size = new Size(288, 110);
        pnlSolUst.BackColor = Color.Transparent;

        lblNotlarBaslik.Text = "Notlarım";
        lblNotlarBaslik.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        lblNotlarBaslik.ForeColor = TemaPaleti.MorKoyu;
        lblNotlarBaslik.AutoSize = true;
        lblNotlarBaslik.Location = new Point(2, 2);

        lblNotSayisiRozet.Text = "0 not";
        lblNotSayisiRozet.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblNotSayisiRozet.ForeColor = TemaPaleti.MaviKoyu;
        lblNotSayisiRozet.BackColor = TemaPaleti.MaviYumusak;
        lblNotSayisiRozet.AutoSize = true;
        lblNotSayisiRozet.Padding = new Padding(8, 2, 8, 2);
        lblNotSayisiRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblNotSayisiRozet.Location = new Point(220, 4);

        pnlAramaKutusu.Location = new Point(0, 34);
        pnlAramaKutusu.Size = new Size(288, 32);
        pnlAramaKutusu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlAramaKutusu.BackColor = Color.White;
        pnlAramaKutusu.Padding = new Padding(8, 5, 4, 4);
        pnlAramaKutusu.Paint += (_, e) =>
        {
            using var kalem = new Pen(TemaPaleti.MorKenar);
            e.Graphics.DrawRectangle(kalem, 0, 0, pnlAramaKutusu.Width - 1, pnlAramaKutusu.Height - 1);
        };

        txtArama.BorderStyle = BorderStyle.None;
        txtArama.Dock = DockStyle.Fill;
        txtArama.Font = new Font("Segoe UI", 9.5f);
        txtArama.ForeColor = TemaPaleti.MetinAna;
        txtArama.PlaceholderText = "Başlık veya içerikte ara...";
        txtArama.TextChanged += AramaVeyaFiltre_Degisti;

        btnAramaTemizle.Dock = DockStyle.Right;
        btnAramaTemizle.Width = 26;
        btnAramaTemizle.FlatStyle = FlatStyle.Flat;
        btnAramaTemizle.FlatAppearance.BorderSize = 0;
        btnAramaTemizle.Text = "×";
        btnAramaTemizle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        btnAramaTemizle.ForeColor = TemaPaleti.MetinSoluk;
        btnAramaTemizle.Cursor = Cursors.Hand;
        btnAramaTemizle.Visible = false;
        btnAramaTemizle.Click += (_, _) => { txtArama.Clear(); txtArama.Focus(); };

        pnlAramaKutusu.Controls.Add(txtArama);
        pnlAramaKutusu.Controls.Add(btnAramaTemizle);

        cmbKategoriFiltre.Location = new Point(0, 74);
        cmbKategoriFiltre.Size = new Size(288, 28);
        cmbKategoriFiltre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKategoriFiltre.Font = new Font("Segoe UI", 9.5f);
        cmbKategoriFiltre.BackColor = Color.White;
        cmbKategoriFiltre.ForeColor = TemaPaleti.MetinAna;
        cmbKategoriFiltre.SelectedIndexChanged += AramaVeyaFiltre_Degisti;

        pnlSolUst.Controls.AddRange([
            lblNotlarBaslik,
            lblNotSayisiRozet,
            pnlAramaKutusu,
            cmbKategoriFiltre
        ]);

        lstNotlar.Dock = DockStyle.Fill;
        lstNotlar.BorderStyle = BorderStyle.None;
        lstNotlar.BackColor = TemaPaleti.SolPanelArkaPlan;
        lstNotlar.DrawMode = DrawMode.OwnerDrawFixed;
        lstNotlar.ItemHeight = 82;
        lstNotlar.IntegralHeight = false;
        lstNotlar.DrawItem += LstNotlar_DrawItem;
        lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
        lstNotlar.KeyDown += LstNotlar_KeyDown;

        lblBosListeMesaji.Dock = DockStyle.Fill;
        lblBosListeMesaji.TextAlign = ContentAlignment.MiddleCenter;
        lblBosListeMesaji.ForeColor = TemaPaleti.MetinSoluk;
        lblBosListeMesaji.Font = new Font("Segoe UI", 9.5f);
        lblBosListeMesaji.BackColor = Color.Transparent;
        lblBosListeMesaji.Text = "Henüz kayıtlı not yok.\n'+ Yeni Not' ile ilk notunuzu oluşturun.";
        lblBosListeMesaji.Visible = false;

        pnlSolListe.Controls.Add(lstNotlar);
        pnlSolListe.Controls.Add(lblBosListeMesaji);
        pnlSolListe.Controls.Add(pnlSolUst);

        scAnaBolum.Panel1.Controls.Add(pnlSolListe);

        //
        // Sağ Editör Paneli
        //
        pnlSagEditor.Dock = DockStyle.Fill;
        pnlSagEditor.Size = new Size(805, 574);
        pnlSagEditor.BackColor = TemaPaleti.ArkaPlan;
        pnlSagEditor.Padding = new Padding(14, 12, 16, 12);

        pnlNotUstBilgi.Dock = DockStyle.Top;
        pnlNotUstBilgi.Size = new Size(775, 86);
        pnlNotUstBilgi.BackColor = Color.White;
        pnlNotUstBilgi.Padding = new Padding(14, 10, 14, 10);
        pnlNotUstBilgi.Paint += (_, e) =>
        {
            using var kalem = new Pen(TemaPaleti.MorKenar);
            e.Graphics.DrawRectangle(kalem, 0, 0, pnlNotUstBilgi.Width - 1, pnlNotUstBilgi.Height - 1);
            TemaPaleti.CizUcRenkliGecis(
                e.Graphics,
                new Rectangle(0, 0, pnlNotUstBilgi.Width, 3),
                TemaPaleti.MorAna,
                TemaPaleti.GecisOrta,
                TemaPaleti.MaviAna);
        };

        txtBaslik.Location = new Point(14, 14);
        txtBaslik.Size = new Size(530, 30);
        txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBaslik.BorderStyle = BorderStyle.None;
        txtBaslik.Font = new Font("Segoe UI", 14.5f, FontStyle.Bold);
        txtBaslik.ForeColor = TemaPaleti.MetinAna;
        txtBaslik.BackColor = Color.White;
        txtBaslik.PlaceholderText = "Not başlığını buraya yazın...";
        txtBaslik.TextChanged += IcerikVeyaBaslik_Degisti;

        lblKategoriSec.Text = "Kategori:";
        lblKategoriSec.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        lblKategoriSec.ForeColor = TemaPaleti.MetinIkincil;
        lblKategoriSec.AutoSize = true;
        lblKategoriSec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblKategoriSec.Location = new Point(556, 18);

        cmbNotKategori.Location = new Point(622, 14);
        cmbNotKategori.Size = new Size(138, 28);
        cmbNotKategori.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbNotKategori.DropDownStyle = ComboBoxStyle.DropDown;
        cmbNotKategori.Font = new Font("Segoe UI", 9.5f);
        cmbNotKategori.ForeColor = TemaPaleti.MorKoyu;
        cmbNotKategori.TextChanged += IcerikVeyaBaslik_Degisti;
        cmbNotKategori.SelectedIndexChanged += IcerikVeyaBaslik_Degisti;

        lblOlusturmaTarihi.Text = "Oluşturma: -";
        lblOlusturmaTarihi.Font = new Font("Segoe UI", 8.5f);
        lblOlusturmaTarihi.ForeColor = TemaPaleti.MetinSoluk;
        lblOlusturmaTarihi.AutoSize = true;
        lblOlusturmaTarihi.Location = new Point(14, 56);

        lblDuzenlemeTarihi.Text = "Son Düzenleme: -";
        lblDuzenlemeTarihi.Font = new Font("Segoe UI", 8.5f);
        lblDuzenlemeTarihi.ForeColor = TemaPaleti.MaviAna;
        lblDuzenlemeTarihi.AutoSize = true;
        lblDuzenlemeTarihi.Location = new Point(220, 56);

        pnlNotUstBilgi.Controls.AddRange([
            txtBaslik,
            lblKategoriSec,
            cmbNotKategori,
            lblOlusturmaTarihi,
            lblDuzenlemeTarihi
        ]);

        //
        // Zengin Metin Biçimlendirme Çubuğu
        //
        tsBicimlendirme.Dock = DockStyle.Top;
        tsBicimlendirme.GripStyle = ToolStripGripStyle.Hidden;
        tsBicimlendirme.Renderer = new MorMaviMenuRenderer();
        tsBicimlendirme.Padding = new Padding(6, 4, 6, 4);
        tsBicimlendirme.AutoSize = false;
        tsBicimlendirme.Height = 38;
        tsBicimlendirme.Items.AddRange([
            tsBtnKalin,
            tsBtnItalik,
            tsBtnAltiCizili,
            new ToolStripSeparator(),
            tsCmbYaziBoyutu,
            tsBtnYaziRengi,
            new ToolStripSeparator(),
            tsBtnMaddeIsareti,
            tsBtnBicimTemizle
        ]);

        tsBtnKalin.Text = "K";
        tsBtnKalin.ToolTipText = "Kalın (Ctrl+B)";
        tsBtnKalin.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        tsBtnKalin.CheckOnClick = true;
        tsBtnKalin.ForeColor = TemaPaleti.MorKoyu;
        tsBtnKalin.Click += (_, _) => YaziStiliDegistir(FontStyle.Bold);

        tsBtnItalik.Text = "İ";
        tsBtnItalik.ToolTipText = "İtalik (Ctrl+I)";
        tsBtnItalik.Font = new Font("Segoe UI", 9.5f, FontStyle.Italic);
        tsBtnItalik.CheckOnClick = true;
        tsBtnItalik.ForeColor = TemaPaleti.MorKoyu;
        tsBtnItalik.Click += (_, _) => YaziStiliDegistir(FontStyle.Italic);

        tsBtnAltiCizili.Text = "A";
        tsBtnAltiCizili.ToolTipText = "Altı Çizili (Ctrl+U)";
        tsBtnAltiCizili.Font = new Font("Segoe UI", 9.5f, FontStyle.Underline);
        tsBtnAltiCizili.CheckOnClick = true;
        tsBtnAltiCizili.ForeColor = TemaPaleti.MorKoyu;
        tsBtnAltiCizili.Click += (_, _) => YaziStiliDegistir(FontStyle.Underline);

        tsCmbYaziBoyutu.DropDownStyle = ComboBoxStyle.DropDownList;
        tsCmbYaziBoyutu.Width = 58;
        tsCmbYaziBoyutu.ToolTipText = "Yazı Boyutu";
        tsCmbYaziBoyutu.Items.AddRange(["9", "10", "11", "12", "14", "16", "18", "22"]);
        tsCmbYaziBoyutu.SelectedItem = "11";
        tsCmbYaziBoyutu.SelectedIndexChanged += TsCmbYaziBoyutu_SelectedIndexChanged;

        tsBtnYaziRengi.Text = "Metin Rengi";
        tsBtnYaziRengi.ForeColor = TemaPaleti.MaviKoyu;
        tsBtnYaziRengi.DropDownItems.AddRange([tsRenkKoyu, tsRenkMor, tsRenkMavi, new ToolStripSeparator(), tsRenkOzel]);

        tsRenkKoyu.Text = "Koyu Metin (Varsayılan)";
        tsRenkKoyu.Click += (_, _) => MetinRengiUygula(TemaPaleti.MetinAna);

        tsRenkMor.Text = "Tema Moru (#543376)";
        tsRenkMor.ForeColor = TemaPaleti.MorAna;
        tsRenkMor.Click += (_, _) => MetinRengiUygula(TemaPaleti.MorAna);

        tsRenkMavi.Text = "Tema Mavisi (#385D97)";
        tsRenkMavi.ForeColor = TemaPaleti.MaviAna;
        tsRenkMavi.Click += (_, _) => MetinRengiUygula(TemaPaleti.MaviAna);

        tsRenkOzel.Text = "Özel Renk Seç...";
        tsRenkOzel.Click += OzelMetinRengi_Click;

        tsBtnMaddeIsareti.Text = "• Madde İşareti";
        tsBtnMaddeIsareti.CheckOnClick = true;
        tsBtnMaddeIsareti.ForeColor = TemaPaleti.MaviKoyu;
        tsBtnMaddeIsareti.Click += (_, _) =>
        {
            rtbIcerik.SelectionBullet = tsBtnMaddeIsareti.Checked;
            rtbIcerik.Focus();
        };

        tsBtnBicimTemizle.Text = "Biçimi Temizle";
        tsBtnBicimTemizle.ForeColor = TemaPaleti.MetinIkincil;
        tsBtnBicimTemizle.Click += BicimTemizle_Click;

        //
        // Editör Çerçevesi ve RichTextBox
        //
        pnlEditorCerceve.Dock = DockStyle.Fill;
        pnlEditorCerceve.BackColor = TemaPaleti.EditorArkaPlan;
        pnlEditorCerceve.Padding = new Padding(14, 12, 14, 12);
        pnlEditorCerceve.Paint += (_, e) =>
        {
            using var kalem = new Pen(TemaPaleti.MaviKenar);
            e.Graphics.DrawRectangle(kalem, 0, 0, pnlEditorCerceve.Width - 1, pnlEditorCerceve.Height - 1);
        };

        rtbIcerik.Dock = DockStyle.Fill;
        rtbIcerik.BorderStyle = BorderStyle.None;
        rtbIcerik.BackColor = TemaPaleti.EditorArkaPlan;
        rtbIcerik.ForeColor = TemaPaleti.MetinAna;
        rtbIcerik.Font = new Font("Segoe UI", 11f);
        rtbIcerik.AcceptsTab = true;
        rtbIcerik.HideSelection = false;
        rtbIcerik.TextChanged += IcerikVeyaBaslik_Degisti;
        rtbIcerik.SelectionChanged += RtbIcerik_SelectionChanged;
        rtbIcerik.KeyDown += RtbIcerik_KeyDown;

        pnlEditorCerceve.Controls.Add(rtbIcerik);

        // Docking sırası: Fill en önce eklenir, Top kontroller yukarıdan aşağı sırayla yerleşir.
        pnlSagEditor.Controls.Add(pnlEditorCerceve);
        pnlSagEditor.Controls.Add(tsBicimlendirme);
        pnlSagEditor.Controls.Add(pnlNotUstBilgi);

        scAnaBolum.Panel2.Controls.Add(pnlSagEditor);

        //
        // Alt Durum Çubuğu
        //
        ssDurumCubugu.Renderer = new MorMaviMenuRenderer();
        ssDurumCubugu.SizingGrip = false;
        ssDurumCubugu.Padding = new Padding(10, 3, 10, 3);
        ssDurumCubugu.Items.AddRange([slblDurum, slblKarakterKelime, slblOtomatikKayit]);

        slblDurum.Spring = true;
        slblDurum.TextAlign = ContentAlignment.MiddleLeft;
        slblDurum.ForeColor = Color.White;
        slblDurum.Text = "Hazır";

        slblKarakterKelime.Text = "0 karakter · 0 kelime";
        slblKarakterKelime.ForeColor = Color.FromArgb(230, 236, 250);
        slblKarakterKelime.Margin = new Padding(12, 0, 12, 0);

        slblOtomatikKayit.Text = "Otomatik Kayıt: Açık";
        slblOtomatikKayit.ForeColor = Color.FromArgb(220, 245, 238);

        //
        // Diyaloglar ve Timer
        //
        sfdDisaAktar.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
        sfdDisaAktar.DefaultExt = "txt";
        sfdDisaAktar.Title = "Notu Düz Metin (.txt) Olarak Dışa Aktar";

        tmrOtomatikKayit.Interval = 1200;
        tmrOtomatikKayit.Tick += TmrOtomatikKayit_Tick;

        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1120, 690);
        MinimumSize = new Size(880, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Not Defteri — Dosya İşlemleri & Serileştirme";
        BackColor = TemaPaleti.ArkaPlan;

        Controls.Add(scAnaBolum);
        Controls.Add(pnlUstBaslik);
        Controls.Add(msAnaMenu);
        Controls.Add(ssDurumCubugu);
        MainMenuStrip = msAnaMenu;

        Load += AnaForm_Load;
        FormClosing += AnaForm_FormClosing;

        msAnaMenu.ResumeLayout(false);
        msAnaMenu.PerformLayout();
        pnlUstBaslik.ResumeLayout(false);
        pnlUstBaslik.PerformLayout();
        scAnaBolum.Panel1.ResumeLayout(false);
        scAnaBolum.Panel2.ResumeLayout(false);
        ((ISupportInitialize)scAnaBolum).EndInit();
        scAnaBolum.ResumeLayout(false);
        pnlSolListe.ResumeLayout(false);
        pnlSolUst.ResumeLayout(false);
        pnlSolUst.PerformLayout();
        pnlAramaKutusu.ResumeLayout(false);
        pnlAramaKutusu.PerformLayout();
        pnlSagEditor.ResumeLayout(false);
        pnlSagEditor.PerformLayout();
        pnlNotUstBilgi.ResumeLayout(false);
        pnlNotUstBilgi.PerformLayout();
        tsBicimlendirme.ResumeLayout(false);
        tsBicimlendirme.PerformLayout();
        pnlEditorCerceve.ResumeLayout(false);
        ssDurumCubugu.ResumeLayout(false);
        ssDurumCubugu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void StilBaslikButonuUygula(Button buton, Color normalRenk, Color hoverRenk)
    {
        buton.FlatStyle = FlatStyle.Flat;
        buton.FlatAppearance.BorderSize = 1;
        buton.FlatAppearance.BorderColor = Color.FromArgb(120, Color.White);
        buton.FlatAppearance.MouseOverBackColor = hoverRenk;
        buton.BackColor = normalRenk;
        buton.ForeColor = Color.White;
        buton.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        buton.Cursor = Cursors.Hand;
    }
}
