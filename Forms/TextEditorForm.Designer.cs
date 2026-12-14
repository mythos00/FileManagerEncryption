namespace FileManagerEncryption.Forms;

partial class TextEditorForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!;
    private TextBox editor = null!;
    private Panel bottomPanel = null!;
    private Button btnSave = null!, btnCancel = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); titleLabel = new Label(); editor = new TextBox(); bottomPanel = new Panel(); btnSave = new Button(); btnCancel = new Button(); SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font; Text = "Fayla bax / redaktə et"; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(950,680); MinimumSize = new Size(650,450); BackColor = Color.FromArgb(244,247,251);
        titleLabel.Dock = DockStyle.Top; titleLabel.Height = 44; titleLabel.Padding = new Padding(14,11,0,0); titleLabel.BackColor = Color.FromArgb(25,55,85); titleLabel.ForeColor = Color.White; titleLabel.Font = new Font("Segoe UI",10F,FontStyle.Bold); titleLabel.Text = "FAYL MƏZMUNU";
        editor.Dock = DockStyle.Fill; editor.Multiline = true; editor.AcceptsReturn = true; editor.AcceptsTab = true; editor.ScrollBars = ScrollBars.Both; editor.WordWrap = false; editor.Font = new Font("Consolas",11F);
        bottomPanel.Dock = DockStyle.Bottom; bottomPanel.Height = 58; bottomPanel.BackColor = Color.White;
        btnSave.Text = "Yadda saxla"; btnSave.Size = new Size(130,36); btnSave.Location = new Point(690,10); btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnSave.FlatStyle = FlatStyle.Flat; btnSave.BackColor = Color.FromArgb(38,105,160); btnSave.ForeColor = Color.White; btnSave.Click += Save_Click;
        btnCancel.Text = "Bağla"; btnCancel.Size = new Size(100,36); btnCancel.Location = new Point(830,10); btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.Click += Cancel_Click;
        bottomPanel.Controls.AddRange(new Control[] { btnSave, btnCancel }); Controls.Add(editor); Controls.Add(bottomPanel); Controls.Add(titleLabel); ResumeLayout(true);
    }
}
