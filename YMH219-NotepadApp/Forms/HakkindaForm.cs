using System.Drawing.Drawing2D;
using YMH219_NotepadApp.Theme;

namespace YMH219_NotepadApp.Forms;

/// <summary>
/// Uygulama bilgilerini, öğrenci bilgilerini ve klavye kısayollarını gösteren Hakkında penceresi.
/// </summary>
public sealed class HakkindaForm : Form
{
    public HakkindaForm(string veriDosyaYolu)
    {
        Text = "Uygulama Hakkında — YMH219 Not Defteri";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(490, 385);
        BackColor = TemaPaleti.ArkaPlan;
        Font = new Font("Segoe UI", 9.5f);

        var ustBanner = new Panel
        {
            Dock = DockStyle.Top,
            Height = 88,
            Padding = new Padding(22, 16, 22, 14)
        };
        ustBanner.Paint += (_, e) =>
        {
            TemaPaleti.CizUcRenkliGecis(
                e.Graphics,
                ustBanner.ClientRectangle,
                TemaPaleti.MorAna,
                TemaPaleti.GecisOrta,
                TemaPaleti.MaviAna,
                LinearGradientMode.Horizontal);
        };

        var lblBaslik = new Label
        {
            Text = "YMH219 Not Defteri",
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(22, 16)
        };

        var lblAltBaslik = new Label
        {
            Text = "Nesne Tabanlı Programlama · Dosya İşlemleri & JSON Serileştirme",
            ForeColor = Color.FromArgb(230, 236, 250),
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5f),
            AutoSize = true,
            Location = new Point(24, 49)
        };

        ustBanner.Controls.Add(lblBaslik);
        ustBanner.Controls.Add(lblAltBaslik);

        var bilgiPaneli = new Panel
        {
            Location = new Point(22, 106),
            Size = new Size(446, 212),
            BackColor = Color.White,
            Padding = new Padding(16)
        };
        bilgiPaneli.Paint += (_, e) =>
        {
            using var kalem = new Pen(TemaPaleti.MorKenar);
            e.Graphics.DrawRectangle(kalem, 0, 0, bilgiPaneli.Width - 1, bilgiPaneli.Height - 1);
        };

        var lblDetay = new Label
        {
            Location = new Point(16, 14),
            Size = new Size(414, 184),
            ForeColor = TemaPaleti.MetinAna,
            Font = new Font("Segoe UI", 9.5f),
            Text =
                "Geliştirici : Nazlı Karaağaç (250541105)\n" +
                "Ders       : Nesne Tabanlı Programlama (YMH 219)\n" +
                "Teknoloji  : C# / .NET 10 · Windows Forms · System.Text.Json\n\n" +
                "Kısayollar:\n" +
                "  • Ctrl + N : Yeni Not\n" +
                "  • Ctrl + S : Kaydet\n" +
                "  • Ctrl + E : Düz Metin (.txt) Olarak Dışa Aktar\n" +
                "  • Ctrl + B / I / U : Kalın / İtalik / Altı Çizili\n\n" +
                $"Veri Dosyası:\n{veriDosyaYolu}"
        };
        bilgiPaneli.Controls.Add(lblDetay);

        var btnKapat = new Button
        {
            Text = "Tamam",
            DialogResult = DialogResult.OK,
            Size = new Size(108, 34),
            Location = new Point(360, 334),
            FlatStyle = FlatStyle.Flat,
            BackColor = TemaPaleti.MaviAna,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKapat.FlatAppearance.BorderSize = 0;

        Controls.Add(ustBanner);
        Controls.Add(bilgiPaneli);
        Controls.Add(btnKapat);
        AcceptButton = btnKapat;
    }
}
