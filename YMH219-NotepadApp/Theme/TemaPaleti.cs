using System.Drawing.Drawing2D;

namespace YMH219_NotepadApp.Theme;

/// <summary>
/// Kullanıcının seçtiği mor (#543376) ve mavi (#385D97) ana renklerinden türetilmiş
/// ton açılmaları, koyulaşmaları ve geçiş yardımcılarını barındıran tema sınıfı.
/// </summary>
public static class TemaPaleti
{
    // Ana Renkler (Görselden örneklenen temel tonlar)
    public static readonly Color MorAna = Color.FromArgb(84, 51, 118);          // #543376
    public static readonly Color MorKoyu = Color.FromArgb(63, 36, 91);          // #3F245B
    public static readonly Color MorAcik = Color.FromArgb(114, 74, 156);        // #724A9C
    public static readonly Color MorYumusak = Color.FromArgb(242, 236, 248);    // #F2ECF8
    public static readonly Color MorKenar = Color.FromArgb(214, 200, 232);      // #D6C8E8

    public static readonly Color GecisOrta = Color.FromArgb(70, 72, 135);       // #464887

    public static readonly Color MaviAna = Color.FromArgb(56, 93, 151);         // #385D97
    public static readonly Color MaviKoyu = Color.FromArgb(40, 69, 115);        // #284573
    public static readonly Color MaviAcik = Color.FromArgb(79, 120, 184);       // #4F78B8
    public static readonly Color MaviYumusak = Color.FromArgb(234, 241, 250);   // #EAF1FA
    public static readonly Color MaviKenar = Color.FromArgb(198, 214, 236);     // #C6D6EC

    // Yüzey ve Metin Renkleri
    public static readonly Color ArkaPlan = Color.FromArgb(247, 245, 251);      // #F7F5FB
    public static readonly Color SolPanelArkaPlan = Color.FromArgb(242, 239, 248);
    public static readonly Color KartArkaPlan = Color.White;
    public static readonly Color EditorArkaPlan = Color.FromArgb(253, 252, 255);
    public static readonly Color AyiriciCizgi = Color.FromArgb(224, 218, 235);

    public static readonly Color MetinAna = Color.FromArgb(31, 28, 46);         // #1F1C2E
    public static readonly Color MetinIkincil = Color.FromArgb(92, 87, 117);    // #5C5775
    public static readonly Color MetinSoluk = Color.FromArgb(139, 134, 163);    // #8B86A3

    // Durum ve Eylem Renkleri
    public static readonly Color SilButon = Color.FromArgb(176, 56, 92);        // #B0385C
    public static readonly Color SilButonHover = Color.FromArgb(148, 42, 74);   // #942A4A
    public static readonly Color BasariYesil = Color.FromArgb(46, 125, 107);    // #2E7D6B
    public static readonly Color UyariKehribar = Color.FromArgb(184, 118, 32);  // #B87620

    public static void CizUcRenkliGecis(
        Graphics g,
        Rectangle alan,
        Color baslangic,
        Color orta,
        Color bitis,
        LinearGradientMode yon = LinearGradientMode.Horizontal)
    {
        if (alan.Width <= 0 || alan.Height <= 0)
        {
            return;
        }

        using var firca = new LinearGradientBrush(alan, baslangic, bitis, yon);
        firca.InterpolationColors = new ColorBlend
        {
            Colors = [baslangic, orta, bitis],
            Positions = [0f, 0.5f, 1f]
        };
        g.FillRectangle(firca, alan);
    }

    public static GraphicsPath YuvarlakKoseYoluOlustur(Rectangle alan, int yaricap)
    {
        var yol = new GraphicsPath();
        var cap = yaricap * 2;
        var yay = new Rectangle(alan.Location, new Size(cap, cap));

        yol.AddArc(yay, 180, 90);
        yay.X = alan.Right - cap;
        yol.AddArc(yay, 270, 90);
        yay.Y = alan.Bottom - cap;
        yol.AddArc(yay, 0, 90);
        yay.X = alan.Left;
        yol.AddArc(yay, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    public static (Color ArkaPlan, Color YaziRengi, Color SeritRengi) KategoriRenkleriGetir(string? kategori)
    {
        return (kategori ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "ders" => (Color.FromArgb(236, 229, 247), MorAna, MorAna),
            "ödev" or "odev" => (Color.FromArgb(229, 238, 252), MaviAna, MaviAna),
            "kişisel" or "kisisel" => (Color.FromArgb(245, 232, 245), Color.FromArgb(128, 52, 118), Color.FromArgb(148, 68, 138)),
            "iş" or "is" => (Color.FromArgb(227, 236, 248), MaviKoyu, MaviKoyu),
            "fikirler" => (Color.FromArgb(234, 232, 249), GecisOrta, GecisOrta),
            _ => (MorYumusak, MorKoyu, MorAcik)
        };
    }
}

/// <summary>
/// MenuStrip ve ToolStrip bileşenlerini mor-mavi tema tonlarına uyarlayan özel çizici.
/// </summary>
public sealed class MorMaviMenuRenderer : ToolStripProfessionalRenderer
{
    public MorMaviMenuRenderer() : base(new MorMaviColorTable())
    {
        RoundedEdges = true;
    }

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip is StatusStrip)
        {
            TemaPaleti.CizUcRenkliGecis(
                e.Graphics,
                e.AffectedBounds,
                TemaPaleti.MorKoyu,
                TemaPaleti.GecisOrta,
                TemaPaleti.MaviKoyu);
            return;
        }

        if (e.ToolStrip is MenuStrip)
        {
            using var firca = new SolidBrush(Color.FromArgb(245, 242, 250));
            e.Graphics.FillRectangle(firca, e.AffectedBounds);
            using var kalem = new Pen(TemaPaleti.AyiriciCizgi);
            e.Graphics.DrawLine(kalem, 0, e.AffectedBounds.Height - 1, e.AffectedBounds.Width, e.AffectedBounds.Height - 1);
            return;
        }

        base.OnRenderToolStripBackground(e);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        if (e.ToolStrip is StatusStrip)
        {
            e.TextColor = Color.White;
        }
        else if (e.Item is ToolStripMenuItem menuItem && menuItem.Selected)
        {
            e.TextColor = TemaPaleti.MorKoyu;
        }

        base.OnRenderItemText(e);
    }
}

internal sealed class MorMaviColorTable : ProfessionalColorTable
{
    public override Color ToolStripDropDownBackground => Color.White;
    public override Color MenuStripGradientBegin => Color.FromArgb(245, 242, 250);
    public override Color MenuStripGradientEnd => Color.FromArgb(245, 242, 250);
    public override Color ToolStripGradientBegin => Color.FromArgb(249, 248, 253);
    public override Color ToolStripGradientMiddle => Color.FromArgb(246, 244, 251);
    public override Color ToolStripGradientEnd => Color.FromArgb(242, 245, 252);
    public override Color ToolStripBorder => TemaPaleti.AyiriciCizgi;
    public override Color MenuBorder => TemaPaleti.MorKenar;
    public override Color MenuItemBorder => TemaPaleti.MaviKenar;
    public override Color MenuItemSelected => TemaPaleti.MaviYumusak;
    public override Color MenuItemSelectedGradientBegin => TemaPaleti.MorYumusak;
    public override Color MenuItemSelectedGradientEnd => TemaPaleti.MaviYumusak;
    public override Color MenuItemPressedGradientBegin => TemaPaleti.MorYumusak;
    public override Color MenuItemPressedGradientEnd => TemaPaleti.MaviYumusak;
    public override Color ButtonSelectedHighlight => TemaPaleti.MaviYumusak;
    public override Color ButtonSelectedGradientBegin => TemaPaleti.MorYumusak;
    public override Color ButtonSelectedGradientEnd => TemaPaleti.MaviYumusak;
    public override Color ButtonSelectedBorder => TemaPaleti.MaviAna;
    public override Color ButtonCheckedHighlight => TemaPaleti.MorYumusak;
    public override Color ButtonCheckedGradientBegin => TemaPaleti.MorYumusak;
    public override Color ButtonCheckedGradientEnd => TemaPaleti.MaviYumusak;
    public override Color CheckBackground => TemaPaleti.MorYumusak;
    public override Color CheckSelectedBackground => TemaPaleti.MaviYumusak;
    public override Color ImageMarginGradientBegin => Color.FromArgb(247, 244, 252);
    public override Color ImageMarginGradientMiddle => Color.FromArgb(244, 246, 252);
    public override Color ImageMarginGradientEnd => Color.FromArgb(240, 245, 252);
    public override Color SeparatorDark => TemaPaleti.AyiriciCizgi;
    public override Color SeparatorLight => Color.White;
}
