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
        btnSave.Text = "Yadda saxla"; btnSave.Size = new Size(130,36); btnSave.Location = new Point(690,10); btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0; btnSave.Cursor = Cursors.Hand; btnSave.BackColor = Color.FromArgb(38,105,160); btnSave.ForeColor = Color.White; btnSave.Click += Save_Click;
        btnCancel.Text = "Bağla"; btnCancel.Size = new Size(100,36); btnCancel.Location = new Point(830,10); btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right; btnCancel.FlatStyle = FlatStyle.Flat; btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Cursor = Cursors.Hand; btnCancel.BackColor = Color.FromArgb(232,238,245); btnCancel.ForeColor = Color.FromArgb(45,60,78); btnCancel.Click += Cancel_Click;
        AcceptButton = btnSave; CancelButton = btnCancel; bottomPanel.Controls.AddRange(new Control[] { btnSave, btnCancel }); Controls.Add(editor); Controls.Add(bottomPanel); Controls.Add(titleLabel); // Veb tətbiqi üslubunda forma görünüşü
        BackColor = Color.FromArgb(244, 247, 252);
        Font = new Font("Segoe UI", 9.5F);
foreach (Control c in Controls)
        {
            if (c is TextBox box)
            {
                box.Font = new Font("Segoe UI", 10F);
                box.BackColor = Color.White;
                box.ForeColor = Color.FromArgb(35, 49, 69);
                box.BorderStyle = BorderStyle.FixedSingle;
            }
            if (c is Button button)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Cursor = Cursors.Hand;
                button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            }
        }
ResumeLayout(true);
    }
}
