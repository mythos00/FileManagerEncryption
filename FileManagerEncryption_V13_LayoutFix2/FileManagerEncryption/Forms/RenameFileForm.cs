namespace FileManagerEncryption.Forms;

public sealed partial class RenameFileForm : Form
{
    public string NewFileName => txtName.Text.Trim();
    public RenameFileForm(string currentName) { InitializeComponent(); txtName.Text = currentName; txtName.SelectAll(); }
    private void Ok_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Fayl adı boş ola bilməz."); return; }
        if (txtName.Text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) { MessageBox.Show("Fayl adında icazə verilməyən simvollar var."); return; }
        DialogResult = DialogResult.OK; Close();
    }
}
