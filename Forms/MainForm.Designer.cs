namespace FileManagerEncryption.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel header = null!;
    private Label titleLabel = null!;
    private Label accountLabel = null!;
    private FlowLayoutPanel toolbar = null!;
    private Button btnAdd = null!, btnNew = null!, btnRefresh = null!, btnEdit = null!, btnDownload = null!, btnRename = null!, btnDelete = null!, btnEncrypt = null!, btnDecrypt = null!, btnExit = null!;
    private Panel dropPanel = null!;
    private Label dropLabel = null!;
    private DataGridView grid = null!;
    private Label status = null!;

    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        rootLayout = new TableLayoutPanel();
        header = new Panel();
        titleLabel = new Label();
        accountLabel = new Label();
        toolbar = new FlowLayoutPanel();
        btnAdd = new Button();
        btnNew = new Button();
        btnRefresh = new Button();
        btnEdit = new Button();
        btnDownload = new Button();
        btnEncrypt = new Button();
        btnDecrypt = new Button();
        btnRename = new Button();
        btnDelete = new Button();
        btnExit = new Button();
        dropPanel = new Panel();
        dropLabel = new Label();
        grid = new DataGridView();
        status = new Label();
        rootLayout.SuspendLayout();
        header.SuspendLayout();
        toolbar.SuspendLayout();
        dropPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(header, 0, 0);
        rootLayout.Controls.Add(toolbar, 0, 1);
        rootLayout.Controls.Add(dropPanel, 0, 2);
        rootLayout.Controls.Add(grid, 0, 3);
        rootLayout.Controls.Add(status, 0, 4);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 5;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        rootLayout.Size = new Size(1034, 641);
        rootLayout.TabIndex = 0;
        // 
        // header
        // 
        header.BackColor = Color.FromArgb(25, 55, 85);
        header.Controls.Add(titleLabel);
        header.Controls.Add(accountLabel);
        header.Dock = DockStyle.Fill;
        header.Location = new Point(3, 3);
        header.Name = "header";
        header.Size = new Size(1028, 60);
        header.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Dock = DockStyle.Left;
        titleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(0, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Padding = new Padding(24, 0, 0, 0);
        titleLabel.Size = new Size(324, 31);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "FAYL İDARƏETMƏ SİSTEMİ";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // accountLabel
        // 
        accountLabel.Dock = DockStyle.Right;
        accountLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        accountLabel.ForeColor = Color.White;
        accountLabel.Location = new Point(818, 0);
        accountLabel.Name = "accountLabel";
        accountLabel.Padding = new Padding(0, 0, 22, 0);
        accountLabel.Size = new Size(210, 60);
        accountLabel.TabIndex = 1;
        accountLabel.Text = "● username";
        accountLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // toolbar
        // 
        toolbar.AutoScroll = true;
        toolbar.BackColor = Color.FromArgb(238, 243, 248);
        toolbar.Controls.Add(btnAdd);
        toolbar.Controls.Add(btnNew);
        toolbar.Controls.Add(btnRefresh);
        toolbar.Controls.Add(btnEdit);
        toolbar.Controls.Add(btnDownload);
        toolbar.Controls.Add(btnEncrypt);
        toolbar.Controls.Add(btnDecrypt);
        toolbar.Controls.Add(btnRename);
        toolbar.Controls.Add(btnDelete);
        toolbar.Controls.Add(btnExit);
        toolbar.Dock = DockStyle.Fill;
        toolbar.Location = new Point(3, 69);
        toolbar.Name = "toolbar";
        toolbar.Padding = new Padding(12, 8, 8, 4);
        toolbar.Size = new Size(1028, 84);
        toolbar.TabIndex = 1;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(38, 105, 160);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(12, 8);
        btnAdd.Margin = new Padding(0, 0, 8, 7);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(145, 34);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "Fayl əlavə et";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += AddFiles;
        // 
        // btnNew
        // 
        btnNew.BackColor = Color.FromArgb(38, 105, 160);
        btnNew.Cursor = Cursors.Hand;
        btnNew.FlatAppearance.BorderSize = 0;
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.ForeColor = Color.White;
        btnNew.Location = new Point(165, 8);
        btnNew.Margin = new Padding(0, 0, 8, 7);
        btnNew.Name = "btnNew";
        btnNew.Size = new Size(145, 34);
        btnNew.TabIndex = 1;
        btnNew.Text = "Yeni fayl";
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += NewFile_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.BackColor = Color.FromArgb(38, 105, 160);
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(318, 8);
        btnRefresh.Margin = new Padding(0, 0, 8, 7);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(145, 34);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "Yenilə";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += RefreshButton_Click;
        // 
        // btnEdit
        // 
        btnEdit.BackColor = Color.FromArgb(38, 105, 160);
        btnEdit.Cursor = Cursors.Hand;
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.ForeColor = Color.White;
        btnEdit.Location = new Point(471, 8);
        btnEdit.Margin = new Padding(0, 0, 8, 7);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(145, 34);
        btnEdit.TabIndex = 3;
        btnEdit.Text = "Bax / Redaktə et";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += EditFile;
        // 
        // btnDownload
        // 
        btnDownload.BackColor = Color.FromArgb(38, 105, 160);
        btnDownload.Cursor = Cursors.Hand;
        btnDownload.FlatAppearance.BorderSize = 0;
        btnDownload.FlatStyle = FlatStyle.Flat;
        btnDownload.ForeColor = Color.White;
        btnDownload.Location = new Point(624, 8);
        btnDownload.Margin = new Padding(0, 0, 8, 7);
        btnDownload.Name = "btnDownload";
        btnDownload.Size = new Size(145, 34);
        btnDownload.TabIndex = 4;
        btnDownload.Text = "Yüklə";
        btnDownload.UseVisualStyleBackColor = false;
        btnDownload.Click += DownloadFile;
        // 
        // btnEncrypt
        // 
        btnEncrypt.BackColor = Color.FromArgb(34, 125, 95);
        btnEncrypt.Cursor = Cursors.Hand;
        btnEncrypt.FlatAppearance.BorderSize = 0;
        btnEncrypt.FlatStyle = FlatStyle.Flat;
        btnEncrypt.ForeColor = Color.White;
        btnEncrypt.Location = new Point(777, 8);
        btnEncrypt.Margin = new Padding(0, 0, 8, 7);
        btnEncrypt.Name = "btnEncrypt";
        btnEncrypt.Size = new Size(145, 34);
        btnEncrypt.TabIndex = 5;
        btnEncrypt.Text = "Faylı şifrələ";
        btnEncrypt.UseVisualStyleBackColor = false;
        btnEncrypt.Click += EncryptLocalFile_Click;
        // 
        // btnDecrypt
        // 
        btnDecrypt.BackColor = Color.FromArgb(160, 105, 45);
        btnDecrypt.Cursor = Cursors.Hand;
        btnDecrypt.FlatAppearance.BorderSize = 0;
        btnDecrypt.FlatStyle = FlatStyle.Flat;
        btnDecrypt.ForeColor = Color.White;
        btnDecrypt.Location = new Point(12, 49);
        btnDecrypt.Margin = new Padding(0, 0, 8, 7);
        btnDecrypt.Name = "btnDecrypt";
        btnDecrypt.Size = new Size(145, 34);
        btnDecrypt.TabIndex = 6;
        btnDecrypt.Text = "Şifrəni aç";
        btnDecrypt.UseVisualStyleBackColor = false;
        btnDecrypt.Click += DecryptLocalFile_Click;
        // 
        // btnRename
        // 
        btnRename.BackColor = Color.FromArgb(38, 105, 160);
        btnRename.Cursor = Cursors.Hand;
        btnRename.FlatAppearance.BorderSize = 0;
        btnRename.FlatStyle = FlatStyle.Flat;
        btnRename.ForeColor = Color.White;
        btnRename.Location = new Point(165, 49);
        btnRename.Margin = new Padding(0, 0, 8, 7);
        btnRename.Name = "btnRename";
        btnRename.Size = new Size(145, 34);
        btnRename.TabIndex = 7;
        btnRename.Text = "Adını dəyiş";
        btnRename.UseVisualStyleBackColor = false;
        btnRename.Click += RenameFile_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(38, 105, 160);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(318, 49);
        btnDelete.Margin = new Padding(0, 0, 8, 7);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(145, 34);
        btnDelete.TabIndex = 8;
        btnDelete.Text = "Sil";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += DeleteFile;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.FromArgb(38, 105, 160);
        btnExit.Cursor = Cursors.Hand;
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.ForeColor = Color.White;
        btnExit.Location = new Point(471, 49);
        btnExit.Margin = new Padding(0, 0, 8, 7);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(145, 34);
        btnExit.TabIndex = 9;
        btnExit.Text = "Proqramdan çıx";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += ExitApplication;
        // 
        // dropPanel
        // 
        dropPanel.AllowDrop = true;
        dropPanel.BackColor = Color.FromArgb(229, 240, 250);
        dropPanel.Controls.Add(dropLabel);
        dropPanel.Dock = DockStyle.Fill;
        dropPanel.Location = new Point(12, 161);
        dropPanel.Margin = new Padding(12, 5, 12, 5);
        dropPanel.Name = "dropPanel";
        dropPanel.Size = new Size(1010, 82);
        dropPanel.TabIndex = 2;
        dropPanel.DragDrop += DropFiles;
        dropPanel.DragEnter += DragEnterFiles;
        // 
        // dropLabel
        // 
        dropLabel.AllowDrop = true;
        dropLabel.Dock = DockStyle.Fill;
        dropLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        dropLabel.ForeColor = Color.FromArgb(35, 85, 125);
        dropLabel.Location = new Point(0, 0);
        dropLabel.Name = "dropLabel";
        dropLabel.Size = new Size(1010, 82);
        dropLabel.TabIndex = 0;
        dropLabel.Text = "Faylları buraya dartıb buraxın  (və ya ‘Fayl əlavə et’ düyməsini seçin)";
        dropLabel.TextAlign = ContentAlignment.MiddleCenter;
        dropLabel.DragDrop += DropFiles;
        dropLabel.DragEnter += DragEnterFiles;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        grid.ColumnHeadersHeight = 38;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.Location = new Point(3, 251);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1028, 357);
        grid.TabIndex = 3;
        grid.CellDoubleClick += Grid_CellDoubleClick;
        // 
        // status
        // 
        status.BackColor = Color.FromArgb(232, 237, 243);
        status.Dock = DockStyle.Fill;
        status.Location = new Point(3, 611);
        status.Name = "status";
        status.Padding = new Padding(8, 6, 0, 0);
        status.Size = new Size(1028, 30);
        status.TabIndex = 4;
        status.Text = "Hazır";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 251);
        ClientSize = new Size(1034, 641);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(1050, 680);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Fayl idarəetmə və şifrələmə sistemi";
        WindowState = FormWindowState.Maximized;
        rootLayout.ResumeLayout(false);
        header.ResumeLayout(false);
        header.PerformLayout();
        toolbar.ResumeLayout(false);
        dropPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

}
