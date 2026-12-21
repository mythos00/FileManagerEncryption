namespace FileManagerEncryption.Forms;

partial class NewFileForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblName = null!, lblContent = null!;
    private TextBox txtName = null!, txtContent = null!;
    private Button btnCreate = null!, btnCancel = null!;
    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); lblName = new Label(); lblContent = new Label(); txtName = new TextBox(); txtContent = new TextBox(); btnCreate = new Button(); btnCancel = new Button(); SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font; Text = "Yeni mətn faylı yarat"; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(700,520); MinimumSize = new Size(600,420); BackColor = Color.FromArgb(244,247,251);
        lblName.AutoSize = true; lblName.Text = "Faylın adı:"; lblName.Location = new Point(18,18);
        txtName.Location = new Point(18,42); txtName.Size = new Size(650,30); txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; txtName.Text = "YeniFayl.txt";
        lblContent.AutoSize = true; lblContent.Text = "Faylın məzmunu:"; lblContent.Location = new Point(18,86);
        txtContent.Location = new Point(18,110); txtContent.Size = new Size(650,330); txtContent.Multiline = true; txtContent.AcceptsReturn = true; txtContent.AcceptsTab = true; txtContent.ScrollBars = ScrollBars.Both; txtContent.WordWrap = false; txtContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnCreate.Text = "Yarat"; btnCreate.Location = new Point(448,462); btnCreate.Size = new Size(100,36); btnCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; btnCreate.DialogResult = DialogResult.None; btnCreate.Click += Create_Click; btnCreate.BackColor = Color.FromArgb(38,105,160); btnCreate.ForeColor = Color.White;
        btnCancel.Text = "Ləğv et"; btnCancel.Location = new Point(568,462); btnCancel.Size = new Size(100,36); btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; btnCancel.DialogResult = DialogResult.Cancel;
        Controls.AddRange(new Control[] { lblName, txtName, lblContent, txtContent, btnCreate, btnCancel }); AcceptButton = btnCreate; CancelButton = btnCancel; // Veb tətbiqi üslubunda forma görünüşü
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
ResumeLayout(false); PerformLayout();
    }
}
