using FileManagerEncryption.Models;
using FileManagerEncryption.Services;
using Npgsql;

namespace FileManagerEncryption.Forms;

public sealed partial class LoginForm : Form
{
    public AppUser? AuthenticatedUser { get; private set; }
    public LoginForm() => InitializeComponent();
    private bool ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("İstifadəçi adı və şifrəni daxil edin."); return false; }
        return true;
    }
    private void Login(object? sender, EventArgs e)
    {
        if (!ValidateInput()) return;
        try
        {
            AuthenticatedUser = AuthService.Login(txtUser.Text.Trim(), txtPassword.Text);
            if (AuthenticatedUser is null) { AppLogger.Write("Uğursuz giriş", txtUser.Text.Trim()); MessageBox.Show("İstifadəçi adı və ya şifrə yanlışdır."); return; }
            AppLogger.Write("Uğurlu giriş", AuthenticatedUser.Username); DialogResult = DialogResult.OK; Close();
        }
        catch (Exception ex) { AppLogger.Write("Giriş xətası", txtUser.Text.Trim(), ex.Message); MessageBox.Show("Giriş xətası: " + ex.Message); }
    }
    private void Register(object? sender, EventArgs e)
    {
        if (!ValidateInput()) return;
        if (txtPassword.Text.Length < 8) { MessageBox.Show("Şifrə ən azı 8 simvol olmalıdır."); return; }
        try { AuthService.Register(txtUser.Text.Trim(), txtPassword.Text); AppLogger.Write("Yeni istifadəçi qeydiyyatı", txtUser.Text.Trim()); MessageBox.Show("Qeydiyyat uğurla tamamlandı. İndi daxil ola bilərsiniz."); }
        catch (PostgresException ex) when (ex.SqlState == "23505") { MessageBox.Show("Bu istifadəçi adı artıq mövcuddur."); }
        catch (Exception ex) { AppLogger.Write("Qeydiyyat xətası", txtUser.Text.Trim(), ex.Message); MessageBox.Show("Qeydiyyat xətası: " + ex.Message); }
    }
}
