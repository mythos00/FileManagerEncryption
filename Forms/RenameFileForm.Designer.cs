namespace FileManagerEncryption.Forms;

partial class RenameFileForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Button btnOk = null!, btnCancel = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); lblName = new Label(); txtName = new TextBox(); btnOk = new Button(); btnCancel = new Button(); SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font; Text = "Faylın adını dəyiş"; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(430,165); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; BackColor = Color.FromArgb(244,247,251);
        lblName.AutoSize = true; lblName.Text = "Yeni fayl adı:"; lblName.Location = new Point(18,18);
        txtName.Location = new Point(18,44); txtName.Size = new Size(394,30);
        btnOk.Text = "Yadda saxla"; btnOk.Location = new Point(180,105); btnOk.Size = new Size(110,36); btnOk.Click += Ok_Click; btnOk.BackColor = Color.FromArgb(38,105,160); btnOk.ForeColor = Color.White;
        btnCancel.Text = "Ləğv et"; btnCancel.Location = new Point(302,105); btnCancel.Size = new Size(110,36); btnCancel.DialogResult = DialogResult.Cancel;
        Controls.AddRange(new Control[] { lblName, txtName, btnOk, btnCancel }); AcceptButton = btnOk; CancelButton = btnCancel; ResumeLayout(false); PerformLayout();
    }
}
