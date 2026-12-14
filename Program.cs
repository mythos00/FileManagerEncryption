using FileManagerEncryption.Data;
using FileManagerEncryption.Forms;
using FileManagerEncryption.Services;

namespace FileManagerEncryption;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            AppLogger.Write("Proqram başladıldı");
            Database.Initialize();
            using var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK && login.AuthenticatedUser is not null)
                Application.Run(new MainForm(login.AuthenticatedUser));
        }
        catch (Exception ex)
        {
            AppLogger.Write("Proqram başlanğıc xətası", "system", ex.ToString());
            MessageBox.Show("Proqram başladılarkən xəta baş verdi:\n" + ex.Message,
                "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
