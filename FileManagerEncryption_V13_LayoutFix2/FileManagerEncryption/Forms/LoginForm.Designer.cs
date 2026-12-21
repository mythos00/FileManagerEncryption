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
        titleLabel.AutoSize = true; titleLabel.Text = "VaultDrive"; titleLabel.Font = new Font("Segoe UI",17F,FontStyle.Bold); titleLabel.ForeColor = Color.FromArgb(28,55,85); titleLabel.Location = new Point(58,20);
        subtitleLabel.AutoSize = true; subtitleLabel.Text = "Hesabınıza daxil olun"; subtitleLabel.ForeColor = Color.Gray; subtitleLabel.Location = new Point(112,60);
        userLabel.AutoSize = true; userLabel.Text = "İstifadəçi adı"; userLabel.Location = new Point(35,100);
        txtUser.Location = new Point(35,123); txtUser.Size = new Size(282,30); txtUser.PlaceholderText = "İstifadəçi adı";
        passwordLabel.AutoSize = true; passwordLabel.Text = "Şifrə"; passwordLabel.Location = new Point(35,160);
        txtPassword.Location = new Point(35,183); txtPassword.Size = new Size(282,30); txtPassword.PlaceholderText = "Şifrə"; txtPassword.UseSystemPasswordChar = true;
        btnLogin.Text = "Daxil ol"; btnLogin.Location = new Point(35,235); btnLogin.Size = new Size(132,40); btnLogin.FlatStyle = FlatStyle.Flat; btnLogin.BackColor = Color.FromArgb(35,105,165); btnLogin.ForeColor = Color.White; btnLogin.Click += Login;
        btnRegister.Text = "Qeydiyyat"; btnRegister.Location = new Point(185,235); btnRegister.Size = new Size(132,40); btnRegister.FlatStyle = FlatStyle.Flat; btnRegister.BackColor = Color.FromArgb(35,105,165); btnRegister.ForeColor = Color.White; btnRegister.Click += Register;
        infoLabel.AutoSize = true; infoLabel.Text = "Fayllar hesab üzrə ayrılır və şifrəli saxlanılır."; infoLabel.Font = new Font("Segoe UI",8F); infoLabel.ForeColor = Color.Gray; infoLabel.Location = new Point(27,292);
        panel.Controls.AddRange(new Control[] { titleLabel, subtitleLabel, userLabel, txtUser, passwordLabel, txtPassword, btnLogin, btnRegister, infoLabel }); Controls.Add(panel); AcceptButton = btnLogin;

        // Vizual yenilənmə: giriş pəncərəsi
        ClientSize = new Size(500, 440);
        BackColor = Color.FromArgb(17, 37, 62);
        panel.Location = new Point(55, 32);
        panel.Size = new Size(390, 376);
        panel.BackColor = Color.White;
        panel.BorderStyle = BorderStyle.None;
        titleLabel.Location = new Point(42, 25);
        titleLabel.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(22, 48, 78);
        subtitleLabel.Location = new Point(112, 69);
        subtitleLabel.ForeColor = Color.FromArgb(112, 128, 148);
        userLabel.Location = new Point(38, 116);
        userLabel.ForeColor = Color.FromArgb(54, 70, 91);
        passwordLabel.Location = new Point(38, 188);
        passwordLabel.ForeColor = Color.FromArgb(54, 70, 91);
        txtUser.Location = new Point(38, 141);
        txtUser.Size = new Size(314, 34);
        txtUser.Font = new Font("Segoe UI", 10.5F);
        txtUser.BorderStyle = BorderStyle.FixedSingle;
        txtUser.BackColor = Color.FromArgb(247, 249, 252);
        txtPassword.Location = new Point(38, 213);
        txtPassword.Size = new Size(314, 34);
        txtPassword.Font = new Font("Segoe UI", 10.5F);
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.BackColor = Color.FromArgb(247, 249, 252);
        btnLogin.Location = new Point(38, 273);
        btnLogin.Size = new Size(148, 43);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.BackColor = Color.FromArgb(30, 105, 165);
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 124, 188);
        btnLogin.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        btnRegister.Location = new Point(204, 273);
        btnRegister.Size = new Size(148, 43);
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.BackColor = Color.FromArgb(35, 145, 125);
        btnRegister.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 163, 140);
        btnRegister.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        infoLabel.Location = new Point(40, 334);
        infoLabel.ForeColor = Color.FromArgb(118, 132, 150);
        infoLabel.Font = new Font("Segoe UI", 8.5F);

                panel.BorderStyle = BorderStyle.None;
        panel.BackColor = Color.White;
        titleLabel.ForeColor = Color.FromArgb(29, 48, 76);
        subtitleLabel.ForeColor = Color.FromArgb(112, 126, 146);
        userLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        passwordLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        txtUser.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnRegister.FlatAppearance.BorderSize = 0;
        btnLogin.Cursor = Cursors.Hand;
        btnRegister.Cursor = Cursors.Hand;
        ResumeLayout(false);
    }
}
