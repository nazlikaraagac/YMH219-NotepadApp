using YMH219_NotepadApp.Theme;

namespace YMH219_NotepadApp.Forms;

/// <summary>
/// Gizli kasa için parola isteyen küçük iletişim penceresi.
/// <c>yeniParola</c> true ise parola iki kez (doğrulamalı) istenir.
/// </summary>
public sealed class ParolaForm : Form
{
    private readonly TextBox _txtParola = new();
    private readonly TextBox _txtTekrar = new();
    private readonly Label _lblHata = new();
    private readonly bool _yeniParola;

    public string Parola => _txtParola.Text;

    public ParolaForm(string baslik, string aciklama, bool yeniParola)
    {
        _yeniParola = yeniParola;

        Text = baslik;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        Font = new Font("Segoe UI", 9.5f);
        BackColor = TemaPaleti.ArkaPlan;
        ClientSize = new Size(380, yeniParola ? 245 : 195);

        var pnlUst = new Panel { Dock = DockStyle.Top, Height = 8 };
        pnlUst.Paint += (_, e) => TemaPaleti.CizUcRenkliGecis(
            e.Graphics, pnlUst.ClientRectangle,
            TemaPaleti.MorAna, TemaPaleti.GecisOrta, TemaPaleti.MaviAna,
            System.Drawing.Drawing2D.LinearGradientMode.Horizontal);

        var lblAciklama = new Label
        {
            Text = aciklama,
            Location = new Point(20, 22),
            Size = new Size(340, 42),
            ForeColor = TemaPaleti.MetinIkincil
        };

        _txtParola.UseSystemPasswordChar = true;
        _txtParola.Location = new Point(20, 72);
        _txtParola.Size = new Size(340, 27);
        _txtParola.PlaceholderText = yeniParola ? "Yeni ana parola" : "Ana parola";

        var yEtiket = 108;
        if (yeniParola)
        {
            _txtTekrar.UseSystemPasswordChar = true;
            _txtTekrar.Location = new Point(20, 108);
            _txtTekrar.Size = new Size(340, 27);
            _txtTekrar.PlaceholderText = "Parolayı tekrar girin";
            Controls.Add(_txtTekrar);
            yEtiket = 144;
        }

        _lblHata.ForeColor = TemaPaleti.SilButon;
        _lblHata.Location = new Point(20, yEtiket);
        _lblHata.Size = new Size(340, 22);

        var btnTamam = new Button
        {
            Text = "Tamam",
            Size = new Size(100, 32),
            Location = new Point(150, ClientSize.Height - 48),
            FlatStyle = FlatStyle.Flat,
            BackColor = TemaPaleti.MorAna,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        btnTamam.FlatAppearance.BorderSize = 0;
        btnTamam.Click += Tamam_Click;

        var btnIptal = new Button
        {
            Text = "İptal",
            Size = new Size(100, 32),
            Location = new Point(260, ClientSize.Height - 48),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = TemaPaleti.MorKoyu,
            DialogResult = DialogResult.Cancel,
            Cursor = Cursors.Hand
        };
        btnIptal.FlatAppearance.BorderColor = TemaPaleti.MorKenar;

        Controls.AddRange([pnlUst, lblAciklama, _txtParola, _lblHata, btnTamam, btnIptal]);
        AcceptButton = btnTamam;
        CancelButton = btnIptal;
    }

    private void Tamam_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_txtParola.Text))
        {
            _lblHata.Text = "Parola boş olamaz.";
            return;
        }

        if (_yeniParola)
        {
            if (_txtParola.Text.Length < 4)
            {
                _lblHata.Text = "Parola en az 4 karakter olmalıdır.";
                return;
            }

            if (_txtParola.Text != _txtTekrar.Text)
            {
                _lblHata.Text = "Parolalar eşleşmiyor.";
                return;
            }
        }

        DialogResult = DialogResult.OK;
    }
}
