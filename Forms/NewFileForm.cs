namespace FileManagerEncryption.Forms;

public sealed partial class NewFileForm : Form
{
    public string NewFileName => txtName.Text.Trim();
    public string NewFileContent => txtContent.Text;
    public NewFileForm() => InitializeComponent();
    private void Create_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Faylın adını daxil edin."); txtName.Focus(); return; }
        if (!Path.HasExtension(txtName.Text)) txtName.Text += ".txt";
        DialogResult = DialogResult.OK; Close();
    }
}
