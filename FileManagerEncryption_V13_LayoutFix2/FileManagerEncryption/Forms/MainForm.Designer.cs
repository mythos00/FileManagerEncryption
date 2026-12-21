namespace FileManagerEncryption.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel header = null!;
    private Label titleLabel = null!, accountLabel = null!;
    private FlowLayoutPanel toolbar = null!, searchPanel = null!;
    private TextBox txtSearch = null!;
    private Button btnAdd = null!, btnNew = null!, btnRefresh = null!, btnEdit = null!, btnDownload = null!, btnRename = null!, btnDelete = null!, btnEncrypt = null!, btnDecrypt = null!;
    private Button btnCompress = null!, btnBulkDownload = null!;
    private Button btnFolder = null!, btnTrash = null!, btnRestore = null!, btnPermanent = null!, btnVersions = null!, btnDashboard = null!, btnVerify = null!, btnBackup = null!, btnPassword = null!, btnLogs = null!, btnPreview = null!, btnMove = null!, btnBulk = null!, btnLogout = null!, btnExit = null!;
    private SplitContainer split = null!;
    private TreeView folderTree = null!;
    private DataGridView grid = null!;
    private Label status = null!, lblSearch = null!;

    protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel(); header = new Panel(); titleLabel = new Label(); accountLabel = new Label(); toolbar = new FlowLayoutPanel();
        txtSearch = new TextBox(); searchPanel = new FlowLayoutPanel(); lblSearch = new Label();
        btnAdd=new Button(); btnNew=new Button(); btnRefresh=new Button(); btnEdit=new Button(); btnDownload=new Button(); btnRename=new Button(); btnDelete=new Button(); btnEncrypt=new Button(); btnDecrypt=new Button();
        btnCompress=new Button(); btnBulkDownload=new Button(); btnFolder=new Button(); btnTrash=new Button(); btnRestore=new Button(); btnPermanent=new Button(); btnVersions=new Button(); btnDashboard=new Button(); btnVerify=new Button(); btnBackup=new Button(); btnPassword=new Button(); btnLogs=new Button(); btnPreview=new Button(); btnMove=new Button(); btnBulk=new Button(); btnLogout=new Button(); btnExit=new Button();
        btnAdd.Text="Fayl əlavə et"; btnAdd.Size=new Size(128,34); btnAdd.FlatStyle=FlatStyle.Flat; btnAdd.BackColor=Color.FromArgb(38,105,160); btnAdd.ForeColor=Color.White; btnAdd.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnAdd.Cursor=Cursors.Hand; btnAdd.Margin=new Padding(0,0,7,6); btnAdd.UseVisualStyleBackColor=false; btnAdd.FlatAppearance.BorderSize=0; btnAdd.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnNew.Text="Yeni TXT"; btnNew.Size=new Size(128,34); btnNew.FlatStyle=FlatStyle.Flat; btnNew.BackColor=Color.FromArgb(38,105,160); btnNew.ForeColor=Color.White; btnNew.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnNew.Cursor=Cursors.Hand; btnNew.Margin=new Padding(0,0,7,6); btnNew.UseVisualStyleBackColor=false; btnNew.FlatAppearance.BorderSize=0; btnNew.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnRefresh.Text="Yenilə"; btnRefresh.Size=new Size(128,34); btnRefresh.FlatStyle=FlatStyle.Flat; btnRefresh.BackColor=Color.FromArgb(38,105,160); btnRefresh.ForeColor=Color.White; btnRefresh.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnRefresh.Cursor=Cursors.Hand; btnRefresh.Margin=new Padding(0,0,7,6); btnRefresh.UseVisualStyleBackColor=false; btnRefresh.FlatAppearance.BorderSize=0; btnRefresh.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnEdit.Text="Bax / Redaktə"; btnEdit.Size=new Size(128,34); btnEdit.FlatStyle=FlatStyle.Flat; btnEdit.BackColor=Color.FromArgb(38,105,160); btnEdit.ForeColor=Color.White; btnEdit.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnEdit.Cursor=Cursors.Hand; btnEdit.Margin=new Padding(0,0,7,6); btnEdit.UseVisualStyleBackColor=false; btnEdit.FlatAppearance.BorderSize=0; btnEdit.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnDownload.Text="Yüklə"; btnDownload.Size=new Size(128,34); btnDownload.FlatStyle=FlatStyle.Flat; btnDownload.BackColor=Color.FromArgb(38,105,160); btnDownload.ForeColor=Color.White; btnDownload.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnDownload.Cursor=Cursors.Hand; btnDownload.Margin=new Padding(0,0,7,6); btnDownload.UseVisualStyleBackColor=false; btnDownload.FlatAppearance.BorderSize=0; btnDownload.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnRename.Text="Adını dəyiş"; btnRename.Size=new Size(128,34); btnRename.FlatStyle=FlatStyle.Flat; btnRename.BackColor=Color.FromArgb(38,105,160); btnRename.ForeColor=Color.White; btnRename.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnRename.Cursor=Cursors.Hand; btnRename.Margin=new Padding(0,0,7,6); btnRename.UseVisualStyleBackColor=false; btnRename.FlatAppearance.BorderSize=0; btnRename.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnDelete.Text="Sil / Zibilə at"; btnDelete.Size=new Size(128,34); btnDelete.FlatStyle=FlatStyle.Flat; btnDelete.BackColor=Color.FromArgb(170,85,85); btnDelete.ForeColor=Color.White; btnDelete.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnDelete.Cursor=Cursors.Hand; btnDelete.Margin=new Padding(0,0,7,6); btnDelete.UseVisualStyleBackColor=false; btnDelete.FlatAppearance.BorderSize=0; btnDelete.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnEncrypt.Text="Şifrələ (.enc)"; btnEncrypt.Size=new Size(128,34); btnEncrypt.FlatStyle=FlatStyle.Flat; btnEncrypt.BackColor=Color.FromArgb(32,130,98); btnEncrypt.ForeColor=Color.White; btnEncrypt.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnEncrypt.Cursor=Cursors.Hand; btnEncrypt.Margin=new Padding(0,0,7,6); btnEncrypt.UseVisualStyleBackColor=false; btnEncrypt.FlatAppearance.BorderSize=0; btnEncrypt.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnDecrypt.Text="Şifrəni aç"; btnDecrypt.Size=new Size(128,34); btnDecrypt.FlatStyle=FlatStyle.Flat; btnDecrypt.BackColor=Color.FromArgb(160,105,45); btnDecrypt.ForeColor=Color.White; btnDecrypt.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnDecrypt.Cursor=Cursors.Hand; btnDecrypt.Margin=new Padding(0,0,7,6); btnDecrypt.UseVisualStyleBackColor=false; btnDecrypt.FlatAppearance.BorderSize=0; btnDecrypt.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178);
        btnCompress.Text="ZIP sıxışdır"; btnCompress.Size=new Size(128,34); btnCompress.FlatStyle=FlatStyle.Flat; btnCompress.BackColor=Color.FromArgb(85,105,135); btnCompress.ForeColor=Color.White; btnCompress.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnCompress.Cursor=Cursors.Hand; btnCompress.Margin=new Padding(0,0,7,6); btnCompress.UseVisualStyleBackColor=false; btnCompress.FlatAppearance.BorderSize=0; btnCompress.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnBulkDownload.Text="Toplu yüklə"; btnBulkDownload.Size=new Size(128,34); btnBulkDownload.FlatStyle=FlatStyle.Flat; btnBulkDownload.BackColor=Color.FromArgb(85,105,135); btnBulkDownload.ForeColor=Color.White; btnBulkDownload.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnBulkDownload.Cursor=Cursors.Hand; btnBulkDownload.Margin=new Padding(0,0,7,6); btnBulkDownload.UseVisualStyleBackColor=false; btnBulkDownload.FlatAppearance.BorderSize=0; btnBulkDownload.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnFolder.Text="+ Qovluq"; btnFolder.Size=new Size(128,34); btnFolder.FlatStyle=FlatStyle.Flat; btnFolder.BackColor=Color.FromArgb(38,105,160); btnFolder.ForeColor=Color.White; btnFolder.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnFolder.Cursor=Cursors.Hand; btnFolder.Margin=new Padding(0,0,7,6); btnFolder.UseVisualStyleBackColor=false; btnFolder.FlatAppearance.BorderSize=0; btnFolder.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnTrash.Text="Zibil qutusu"; btnTrash.Size=new Size(128,34); btnTrash.FlatStyle=FlatStyle.Flat; btnTrash.BackColor=Color.FromArgb(38,105,160); btnTrash.ForeColor=Color.White; btnTrash.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnTrash.Cursor=Cursors.Hand; btnTrash.Margin=new Padding(0,0,7,6); btnTrash.UseVisualStyleBackColor=false; btnTrash.FlatAppearance.BorderSize=0; btnTrash.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnRestore.Text="Bərpa et"; btnRestore.Size=new Size(128,34); btnRestore.FlatStyle=FlatStyle.Flat; btnRestore.BackColor=Color.FromArgb(38,105,160); btnRestore.ForeColor=Color.White; btnRestore.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnRestore.Cursor=Cursors.Hand; btnRestore.Margin=new Padding(0,0,7,6); btnRestore.UseVisualStyleBackColor=false; btnRestore.FlatAppearance.BorderSize=0; btnRestore.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnPermanent.Text="Birdəfəlik sil"; btnPermanent.Size=new Size(128,34); btnPermanent.FlatStyle=FlatStyle.Flat; btnPermanent.BackColor=Color.FromArgb(170,65,65); btnPermanent.ForeColor=Color.White; btnPermanent.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnPermanent.Cursor=Cursors.Hand; btnPermanent.Margin=new Padding(0,0,7,6); btnPermanent.UseVisualStyleBackColor=false; btnPermanent.FlatAppearance.BorderSize=0; btnPermanent.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnVersions.Text="Versiyalar"; btnVersions.Size=new Size(128,34); btnVersions.FlatStyle=FlatStyle.Flat; btnVersions.BackColor=Color.FromArgb(38,105,160); btnVersions.ForeColor=Color.White; btnVersions.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnVersions.Cursor=Cursors.Hand; btnVersions.Margin=new Padding(0,0,7,6); btnVersions.UseVisualStyleBackColor=false; btnVersions.FlatAppearance.BorderSize=0; btnVersions.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnDashboard.Text="Dashboard"; btnDashboard.Size=new Size(128,34); btnDashboard.FlatStyle=FlatStyle.Flat; btnDashboard.BackColor=Color.FromArgb(38,105,160); btnDashboard.ForeColor=Color.White; btnDashboard.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnDashboard.Cursor=Cursors.Hand; btnDashboard.Margin=new Padding(0,0,7,6); btnDashboard.UseVisualStyleBackColor=false; btnDashboard.FlatAppearance.BorderSize=0; btnDashboard.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnVerify.Text="SHA-256 yoxla"; btnVerify.Size=new Size(128,34); btnVerify.FlatStyle=FlatStyle.Flat; btnVerify.BackColor=Color.FromArgb(38,105,160); btnVerify.ForeColor=Color.White; btnVerify.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnVerify.Cursor=Cursors.Hand; btnVerify.Margin=new Padding(0,0,7,6); btnVerify.UseVisualStyleBackColor=false; btnVerify.FlatAppearance.BorderSize=0; btnVerify.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnBackup.Text="Backup"; btnBackup.Size=new Size(128,34); btnBackup.FlatStyle=FlatStyle.Flat; btnBackup.BackColor=Color.FromArgb(38,105,160); btnBackup.ForeColor=Color.White; btnBackup.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnBackup.Cursor=Cursors.Hand; btnBackup.Margin=new Padding(0,0,7,6); btnBackup.UseVisualStyleBackColor=false; btnBackup.FlatAppearance.BorderSize=0; btnBackup.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnPassword.Text="Parolu dəyiş"; btnPassword.Size=new Size(128,34); btnPassword.FlatStyle=FlatStyle.Flat; btnPassword.BackColor=Color.FromArgb(38,105,160); btnPassword.ForeColor=Color.White; btnPassword.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnPassword.Cursor=Cursors.Hand; btnPassword.Margin=new Padding(0,0,7,6); btnPassword.UseVisualStyleBackColor=false; btnPassword.FlatAppearance.BorderSize=0; btnPassword.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnLogs.Text="Loglar"; btnLogs.Size=new Size(128,34); btnLogs.FlatStyle=FlatStyle.Flat; btnLogs.BackColor=Color.FromArgb(38,105,160); btnLogs.ForeColor=Color.White; btnLogs.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnLogs.Cursor=Cursors.Hand; btnLogs.Margin=new Padding(0,0,7,6); btnLogs.UseVisualStyleBackColor=false; btnLogs.FlatAppearance.BorderSize=0; btnLogs.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnPreview.Text="Preview"; btnPreview.Size=new Size(128,34); btnPreview.FlatStyle=FlatStyle.Flat; btnPreview.BackColor=Color.FromArgb(38,105,160); btnPreview.ForeColor=Color.White; btnPreview.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnPreview.Cursor=Cursors.Hand; btnPreview.Margin=new Padding(0,0,7,6); btnPreview.UseVisualStyleBackColor=false; btnPreview.FlatAppearance.BorderSize=0; btnPreview.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnMove.Text="Qovluğa köçür"; btnMove.Size=new Size(128,34); btnMove.FlatStyle=FlatStyle.Flat; btnMove.BackColor=Color.FromArgb(38,105,160); btnMove.ForeColor=Color.White; btnMove.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnMove.Cursor=Cursors.Hand; btnMove.Margin=new Padding(0,0,7,6); btnMove.UseVisualStyleBackColor=false; btnMove.FlatAppearance.BorderSize=0; btnMove.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnBulk.Text="Seçilənləri sil"; btnBulk.Size=new Size(128,34); btnBulk.FlatStyle=FlatStyle.Flat; btnBulk.BackColor=Color.FromArgb(38,105,160); btnBulk.ForeColor=Color.White; btnBulk.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnBulk.Cursor=Cursors.Hand; btnBulk.Margin=new Padding(0,0,7,6); btnBulk.UseVisualStyleBackColor=false; btnBulk.FlatAppearance.BorderSize=0; btnBulk.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnLogout.Text="Hesabdan çıx"; btnLogout.Size=new Size(128,34); btnLogout.FlatStyle=FlatStyle.Flat; btnLogout.BackColor=Color.FromArgb(38,105,160); btnLogout.ForeColor=Color.White; btnLogout.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnLogout.Cursor=Cursors.Hand; btnLogout.Margin=new Padding(0,0,7,6); btnLogout.UseVisualStyleBackColor=false; btnLogout.FlatAppearance.BorderSize=0; btnLogout.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178); btnExit.Text="Proqramdan çıx"; btnExit.Size=new Size(128,34); btnExit.FlatStyle=FlatStyle.Flat; btnExit.BackColor=Color.FromArgb(75,85,100); btnExit.ForeColor=Color.White; btnExit.Font=new Font("Segoe UI",8.5F,FontStyle.Bold); btnExit.Cursor=Cursors.Hand; btnExit.Margin=new Padding(0,0,7,6); btnExit.UseVisualStyleBackColor=false; btnExit.FlatAppearance.BorderSize=0; btnExit.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,125,178);
        split = new SplitContainer(); folderTree = new TreeView(); grid = new DataGridView(); status = new Label();
        SuspendLayout();
        AutoScaleMode = AutoScaleMode.Font; Text = "Secure File Manager | Fayl idarəetmə və şifrələmə sistemi"; WindowState = FormWindowState.Maximized; MinimumSize = new Size(1180,760); StartPosition = FormStartPosition.CenterScreen; BackColor = Color.FromArgb(244,247,251); Font = new Font("Segoe UI",9.5F);
        rootLayout.Dock=DockStyle.Fill; rootLayout.ColumnCount=1; rootLayout.RowCount=4; rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute,68)); rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute,190)); rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent,100)); rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute,30));
        header.Dock=DockStyle.Fill; header.BackColor=Color.FromArgb(20,48,76); titleLabel.Dock=DockStyle.Left; titleLabel.Width=560; titleLabel.Text="SECURE FILE MANAGER"; titleLabel.Font=new Font("Segoe UI",18,FontStyle.Bold); titleLabel.ForeColor=Color.White; titleLabel.TextAlign=ContentAlignment.MiddleLeft; titleLabel.Padding=new Padding(24,0,0,0);
        accountLabel.Dock=DockStyle.Right; accountLabel.Width=280; accountLabel.Text="● username"; accountLabel.ForeColor=Color.White; accountLabel.Font=new Font("Segoe UI",10,FontStyle.Bold); accountLabel.TextAlign=ContentAlignment.MiddleRight; accountLabel.Padding=new Padding(0,0,24,0); header.Controls.Add(titleLabel); header.Controls.Add(accountLabel);
        toolbar.Dock=DockStyle.Fill; toolbar.BackColor=Color.FromArgb(235,241,248); toolbar.Padding=new Padding(12,7,8,4); toolbar.WrapContents=true; toolbar.AutoScroll=true;
        searchPanel.AutoSize=true; searchPanel.WrapContents=false; searchPanel.Margin=new Padding(0,0,8,5); lblSearch.Text="Axtarış:"; lblSearch.AutoSize=true; lblSearch.TextAlign=ContentAlignment.MiddleLeft; lblSearch.Padding=new Padding(0,8,5,0); txtSearch.Width=220; txtSearch.Height=32; txtSearch.Margin=new Padding(0,1,12,0); txtSearch.PlaceholderText="Fayl adına görə axtar...";
        searchPanel.Controls.Add(lblSearch); searchPanel.Controls.Add(txtSearch);
        toolbar.Controls.Add(searchPanel);
        toolbar.Controls.AddRange(new Control[]{btnAdd,btnNew,btnRefresh,btnEdit,btnDownload,btnPreview,btnRename,btnDelete,btnCompress,btnBulkDownload,btnFolder,btnMove,btnTrash,btnRestore,btnPermanent,btnVersions,btnDashboard,btnVerify,btnBackup,btnPassword,btnLogs,btnEncrypt,btnDecrypt,btnBulk,btnLogout,btnExit});
        split.Dock=DockStyle.Fill; split.Orientation=Orientation.Vertical; split.SplitterWidth=6; split.BackColor=Color.FromArgb(225,232,240); split.Panel1.BackColor=Color.White; split.Panel2.BackColor=Color.White;
        folderTree.Dock=DockStyle.Fill; folderTree.BorderStyle=BorderStyle.None; folderTree.Font=new Font("Segoe UI",10); folderTree.HideSelection=false; folderTree.FullRowSelect=true; folderTree.ShowLines=true; folderTree.ShowRootLines=true; split.Panel1.Controls.Add(folderTree);
        grid.Dock=DockStyle.Fill; grid.ReadOnly=true; grid.AllowUserToAddRows=false; grid.AllowUserToDeleteRows=false; grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect=true; grid.AutoGenerateColumns=false; grid.BackgroundColor=Color.White; grid.BorderStyle=BorderStyle.None; grid.RowHeadersVisible=false; grid.ColumnHeadersHeight=42; grid.EnableHeadersVisualStyles=false; grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        grid.MinimumSize = new Size(500, 300);
        grid.ScrollBars = ScrollBars.Both; grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(247,250,253);
        grid.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle{BackColor=Color.FromArgb(25,55,85),ForeColor=Color.White,Font=new Font("Segoe UI",9.5F,FontStyle.Bold)}; grid.DefaultCellStyle=new DataGridViewCellStyle{Font=new Font("Segoe UI",9.5F),SelectionBackColor=Color.FromArgb(205,226,243),SelectionForeColor=Color.Black};
        grid.Columns.AddRange(new DataGridViewColumn[]{new DataGridViewTextBoxColumn{HeaderText="ID",DataPropertyName="Id",FillWeight=8},new DataGridViewTextBoxColumn{HeaderText="Faylın adı",DataPropertyName="FileName",FillWeight=34},new DataGridViewTextBoxColumn{HeaderText="Format",DataPropertyName="ContentType",FillWeight=12},new DataGridViewTextBoxColumn{HeaderText="Ölçü (bayt)",DataPropertyName="FileSize",FillWeight=13},new DataGridViewTextBoxColumn{HeaderText="Qovluq",DataPropertyName="FolderName",FillWeight=14},new DataGridViewTextBoxColumn{HeaderText="Yüklənmə tarixi",DataPropertyName="CreatedAt",FillWeight=19,DefaultCellStyle={Format="dd.MM.yyyy HH:mm"}}}); split.Panel2.Controls.Add(grid);
        status.Dock=DockStyle.Fill; status.Padding=new Padding(12,6,0,0); status.BackColor=Color.FromArgb(229,235,242); status.ForeColor=Color.FromArgb(45,60,75); status.Text="Hazır";
        rootLayout.Controls.Add(header,0,0); rootLayout.Controls.Add(toolbar,0,1); rootLayout.Controls.Add(split,0,2); rootLayout.Controls.Add(status,0,3); Controls.Add(rootLayout);
        btnAdd.Click+=AddFiles; btnNew.Click+=NewFile_Click; btnRefresh.Click+=RefreshButton_Click; btnEdit.Click+=EditFile; btnDownload.Click+=DownloadFile; btnPreview.Click+=PreviewFile_Click; btnRename.Click+=RenameFile_Click; btnDelete.Click+=DeleteFile; btnEncrypt.Click+=EncryptLocalFile_Click; btnDecrypt.Click+=DecryptLocalFile_Click; btnExit.Click+=ExitApplication;
        btnCompress.Click+=CompressSelected_Click; btnBulkDownload.Click+=BulkDownload_Click; btnFolder.Click+=CreateFolder_Click; btnMove.Click+=MoveFile_Click; btnTrash.Click+=ShowTrash_Click; btnRestore.Click+=RestoreFile_Click; btnPermanent.Click+=PermanentDelete_Click; btnVersions.Click+=VersionHistory_Click; btnDashboard.Click+=Dashboard_Click; btnVerify.Click+=VerifyIntegrity_Click; btnBackup.Click+=Backup_Click; btnPassword.Click+=ChangePassword_Click; btnLogs.Click+=ShowLogs_Click; btnBulk.Click+=BulkDelete_Click; btnLogout.Click+=Logout_Click;
        txtSearch.TextChanged+=SearchChanged; folderTree.AfterSelect+=FolderTree_AfterSelect; grid.CellDoubleClick+=Grid_CellDoubleClick; grid.DragEnter+=DragEnterFiles; grid.DragDrop+=DropFiles; grid.AllowDrop=true;

        // Web tətbiqi üslubunda vizual dizayn
        BackColor = Color.FromArgb(243, 246, 251);
        Font = new Font("Segoe UI", 9.5F);
        header.BackColor = Color.FromArgb(24, 38, 62);
        titleLabel.Text = "  VaultDrive";
        titleLabel.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Padding = new Padding(25, 0, 0, 0);
        accountLabel.BackColor = Color.FromArgb(34, 52, 81);
        accountLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        accountLabel.Padding = new Padding(0, 0, 24, 0);

        toolbar.BackColor = Color.FromArgb(248, 250, 253);
        toolbar.Padding = new Padding(18, 12, 12, 8);
        toolbar.WrapContents = true;
        toolbar.AutoScroll = true;
        searchPanel.BackColor = Color.FromArgb(248, 250, 253);
        searchPanel.Padding = new Padding(0, 5, 8, 0);
        lblSearch.Text = "Axtarış";
        lblSearch.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblSearch.ForeColor = Color.FromArgb(76, 91, 112);
        txtSearch.Width = 245;
        txtSearch.Height = 34;
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.BackColor = Color.White;
        txtSearch.ForeColor = Color.FromArgb(35, 49, 69);
        txtSearch.BorderStyle = BorderStyle.FixedSingle;

        split.BackColor = Color.FromArgb(226, 232, 241);
        split.SplitterWidth = 5;
        split.Panel1.BackColor = Color.FromArgb(29, 43, 67);
        split.Panel1.Padding = new Padding(10, 14, 8, 10);
        split.Panel2.BackColor = Color.FromArgb(243, 246, 251);
        split.Panel2.Padding = new Padding(14, 14, 14, 12);
        folderTree.BackColor = Color.FromArgb(29, 43, 67);
        folderTree.ForeColor = Color.FromArgb(226, 234, 246);
        folderTree.Font = new Font("Segoe UI", 10F);
        folderTree.BorderStyle = BorderStyle.None;
        folderTree.FullRowSelect = true;
        folderTree.HotTracking = true;
        folderTree.Indent = 22;

        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Color.FromArgb(232, 237, 244);
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersHeight = 48;
        grid.RowTemplate.Height = 43;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 241, 249);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(45, 62, 86);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 241, 249);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        grid.DefaultCellStyle.Padding = new Padding(9, 4, 9, 4);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 237, 253);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(27, 48, 75);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 254);
        status.BackColor = Color.FromArgb(232, 238, 247);
        status.ForeColor = Color.FromArgb(70, 86, 108);
        status.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        status.Padding = new Padding(16, 6, 0, 0);

        void StyleButton(Button button, Color back, Color hover)
        {
            button.Size = new Size(108, 34);
            button.Margin = new Padding(0, 0, 6, 7);
            button.Font = new Font("Segoe UI Semibold", 8.2F, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hover;
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back);
            button.BackColor = back;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        Color primary = Color.FromArgb(54, 105, 174);
        Color primaryHover = Color.FromArgb(69, 124, 197);
        Color success = Color.FromArgb(30, 139, 116);
        Color successHover = Color.FromArgb(43, 159, 135);
        Color accent = Color.FromArgb(111, 91, 174);
        Color accentHover = Color.FromArgb(130, 109, 194);
        Color neutral = Color.FromArgb(91, 108, 132);
        Color neutralHover = Color.FromArgb(110, 128, 153);
        Color danger = Color.FromArgb(184, 73, 83);
        Color dangerHover = Color.FromArgb(204, 88, 98);

        foreach (var b in new[] { btnAdd, btnNew, btnRefresh, btnEdit, btnDownload, btnRename, btnFolder, btnTrash, btnRestore, btnPreview, btnMove })
            StyleButton(b, primary, primaryHover);
        foreach (var b in new[] { btnEncrypt, btnDecrypt, btnVerify, btnBackup, btnBulkDownload, btnCompress })
            StyleButton(b, success, successHover);
        foreach (var b in new[] { btnVersions, btnDashboard, btnPassword, btnLogs })
            StyleButton(b, accent, accentHover);
        foreach (var b in new[] { btnDelete, btnPermanent, btnBulk })
            StyleButton(b, danger, dangerHover);
        foreach (var b in new[] { btnLogout, btnExit })
            StyleButton(b, neutral, neutralHover);

        Shown += (_, _) =>
        {
            int target = Math.Max(220, Math.Min(285, split.ClientSize.Width / 4));
            int maxDistance = split.ClientSize.Width - 500 - split.SplitterWidth;
            if (maxDistance >= 220)
                split.SplitterDistance = Math.Min(target, maxDistance);
        };
        ResumeLayout(true);
    }

}
