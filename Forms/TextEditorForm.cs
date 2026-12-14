namespace FileManagerEncryption.Forms;

public sealed partial class TextEditorForm : Form
{
    public string EditedText => editor.Text;
    public TextEditorForm(string fileName, string content)
    {
        InitializeComponent(); Text = "Fayla bax / redaktə et — " + fileName; titleLabel.Text = "FAYL MƏZMUNU  |  " + fileName; editor.Text = content;
    }
    private void Save_Click(object? sender, EventArgs e) { DialogResult = DialogResult.OK; Close(); }
    private void Cancel_Click(object? sender, EventArgs e) { DialogResult = DialogResult.Cancel; Close(); }
}
