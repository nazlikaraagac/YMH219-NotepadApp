using YMH219_NotepadApp.Forms;

namespace YMH219_NotepadApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.ThreadException += (_, args) =>
        {
            MessageBox.Show(
                $"Beklenmeyen bir arayüz hatası oluştu:\n{args.Exception.Message}",
                "Uygulama Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        };

        Application.Run(new AnaForm());
    }
}
