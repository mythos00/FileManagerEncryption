namespace FileManagerEncryption.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel panel = null!;
    private Label titleLabel = null!, subtitleLabel = null!, infoLabel = null!, userLabel = null!, passwordLabel = null!;
    private TextBox txtUser = null!, txtPassword = null!;
    private Button btnLogin = null!, btnRegister = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); panel = new Panel(); titleLabel = new Label(); subtitleLabel = new Label(); infoLabel = new Label(); userLabel = new Label(); passwordLabel = new Label();
        txtUser = new TextBox(); txtPassword = new TextBox(); btnLogin = new Button(); btnRegister = new Button();
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font; Text = "Fayl idarəetmə sistemi — Giriş"; StartPosition = FormStartPosition.CenterScreen; ClientSize = new Size(440,390); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; BackColor = Color.FromArgb(242,246,250); Font = new Font("Segoe UI",10F);
        panel.Location = new Point(42,25); panel.Size = new Size(356,335); panel.BackColor = Color.White; panel.BorderStyle = BorderStyle.FixedSingle;
        titleLabel.AutoSize = true; titleLabel.Text = "FAYL MÜHAFİZƏSİ"; titleLabel.Font = new Font("Segoe UI",17F,FontStyle.Bold); titleLabel.ForeColor = Color.FromArgb(28,55,85); titleLabel.Location = new Point(58,20);
        subtitleLabel.AutoSize = true; subtitleLabel.Text = "Hesabınıza daxil olun"; subtitleLabel.ForeColor = Color.Gray; subtitleLabel.Location = new Point(112,60);
        userLabel.AutoSize = true; userLabel.Text = "İstifadəçi adı"; userLabel.Location = new Point(35,100);
        txtUser.Location = new Point(35,123); txtUser.Size = new Size(282,30); txtUser.PlaceholderText = "İstifadəçi adı";
        passwordLabel.AutoSize = true; passwordLabel.Text = "Şifrə"; passwordLabel.Location = new Point(35,160);
        txtPassword.Location = new Point(35,183); txtPassword.Size = new Size(282,30); txtPassword.PlaceholderText = "Şifrə"; txtPassword.UseSystemPasswordChar = true;
        btnLogin.Text = "Daxil ol"; btnLogin.Location = new Point(35,235); btnLogin.Size = new Size(132,40); btnLogin.FlatStyle = FlatStyle.Flat; btnLogin.BackColor = Color.FromArgb(35,105,165); btnLogin.ForeColor = Color.White; btnLogin.Click += Login;
        btnRegister.Text = "Qeydiyyat"; btnRegister.Location = new Point(185,235); btnRegister.Size = new Size(132,40); btnRegister.FlatStyle = FlatStyle.Flat; btnRegister.BackColor = Color.FromArgb(35,105,165); btnRegister.ForeColor = Color.White; btnRegister.Click += Register;
        infoLabel.AutoSize = true; infoLabel.Text = "Fayllar hesab üzrə ayrılır və şifrəli saxlanılır."; infoLabel.Font = new Font("Segoe UI",8F); infoLabel.ForeColor = Color.Gray; infoLabel.Location = new Point(27,292);
        panel.Controls.AddRange(new Control[] { titleLabel, subtitleLabel, userLabel, txtUser, passwordLabel, txtPassword, btnLogin, btnRegister, infoLabel }); Controls.Add(panel); AcceptButton = btnLogin;
        ResumeLayout(false);
    }
}
