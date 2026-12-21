namespace FileManagerEncryption.Forms;

public sealed partial class TextEditorForm : Form
{
    public string EditedText => editor.Text;
    public TextEditorForm(string fileName, string content)
    {
        InitializeComponent(); Text = "Fayla bax / redaktə et — " + fileName; titleLabel.Text = "FAYL MƏZMUNU  |  " + fileName; editor.Text = content;
    }
    private void Save_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.OK;
        Close();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.S))
        {
            Save_Click(this, EventArgs.Empty);
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Cancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
