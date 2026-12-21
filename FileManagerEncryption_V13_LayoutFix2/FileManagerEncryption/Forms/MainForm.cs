using FileManagerEncryption.Models;
using FileManagerEncryption.Services;
using System.Text;
using System.Security.Cryptography;
using Microsoft.VisualBasic;
using System.Diagnostics;

namespace FileManagerEncryption.Forms;

public sealed partial class MainForm : Form
{
    private readonly AppUser _user;
    private readonly FileService _files;
    private long? _currentFolderId;
    private bool _trashMode;
    private static readonly byte[] EncryptedFileHeader = Encoding.ASCII.GetBytes("FMENC01");

    public MainForm(AppUser user)
    {
        _user=user; _files=new FileService(user); InitializeComponent();
        accountLabel.Text="●  "+_user.Username;
        BuildFolderTree(); RefreshFiles();
        AppLogger.Write("Əsas pəncərə açıldı",_user.Username);
    }

    private void BuildFolderTree()
    {
        folderTree.BeginUpdate(); folderTree.Nodes.Clear();
        var all=folderTree.Nodes.Add("all","📁  Bütün fayllar"); all.Tag="all";
        var root=folderTree.Nodes.Add("root","📂  Ümumi"); root.Tag="root";
        var trash=folderTree.Nodes.Add("trash","🗑  Zibil qutusu"); trash.Tag="trash";
        foreach(var f in _files.GetFolders()){var n=root.Nodes.Add("folder_"+f.Id,"📁  "+f.Name);n.Tag=f.Id;}
        all.Expand(); root.Expand(); folderTree.SelectedNode=all; folderTree.EndUpdate();
    }

    private void FolderTree_AfterSelect(object? sender,TreeViewEventArgs e)
    {
        _trashMode=Equals(e.Node.Tag,"trash");
        _currentFolderId=e.Node.Tag is long id?id:null;
        RefreshFiles();
    }
    private bool IsAllFolders => folderTree.SelectedNode?.Tag?.ToString()=="all";
    private void SearchChanged(object? sender,EventArgs e)=>RefreshFiles();
    private void RefreshButton_Click(object? sender,EventArgs e){BuildFolderTree();RefreshFiles();}
    private void RefreshFiles()
    {
        try
        {
            var data=_files.GetFiles(txtSearch.Text.Trim(),_currentFolderId,IsAllFolders,_trashMode);
            grid.DataSource=null;grid.DataSource=data;
            status.Text=$"{(_trashMode?"Zibil qutusu":"Fayllar")}: {data.Count} element  |  Hesab: {_user.Username}";
        }
        catch(Exception ex){status.Text="Məlumatları yükləmək mümkün olmadı.";AppLogger.Write("Fayl siyahısı xətası",_user.Username,ex.ToString());MessageBox.Show("Fayllar yüklənmədi:\n"+ex.Message,"Xəta",MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
    private long? SelectedId(){if(grid.CurrentRow?.Cells[0].Value==null)return null;return Convert.ToInt64(grid.CurrentRow.Cells[0].Value);}
    private List<long> SelectedIds()=>grid.SelectedRows.Cast<DataGridViewRow>().Where(r=>r.Cells[0].Value!=null).Select(r=>Convert.ToInt64(r.Cells[0].Value)).Distinct().ToList();
    private void Grid_CellDoubleClick(object? sender,DataGridViewCellEventArgs e){if(e.RowIndex>=0){if(_trashMode)RestoreFile_Click(this,EventArgs.Empty);else EditFile(this,EventArgs.Empty);}}
    private void DragEnterFiles(object? sender,DragEventArgs e)=>e.Effect=e.Data?.GetDataPresent(DataFormats.FileDrop)==true?DragDropEffects.Copy:DragDropEffects.None;
    private void DropFiles(object? sender,DragEventArgs e){if(!_trashMode&&e.Data?.GetData(DataFormats.FileDrop)is string[] paths)ProcessFiles(paths);}
    private void AddFiles(object? sender,EventArgs e){if(_trashMode)return;using var d=new OpenFileDialog{Title="Əlavə ediləcək faylları seçin",Multiselect=true,CheckFileExists=true};if(d.ShowDialog(this)==DialogResult.OK)ProcessFiles(d.FileNames);}
    private void ProcessFiles(IEnumerable<string> paths)
    {
        int count=0;foreach(string path in paths){try{if(File.Exists(path)){_files.AddFile(path,_currentFolderId);count++;}}catch(Exception ex){MessageBox.Show($"{Path.GetFileName(path)} əlavə edilmədi:\n{ex.Message}","Yükləmə xətası",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
        RefreshFiles();AppLogger.Write("Fayllar əlavə edildi",_user.Username,$"Say: {count}");
    }
    private void NewFile_Click(object? sender,EventArgs e)
    {
        if(_trashMode)return;using var f=new NewFileForm();if(f.ShowDialog(this)!=DialogResult.OK)return;
        try{_files.AddNewTextFile(f.NewFileName,f.NewFileContent,_currentFolderId);RefreshFiles();AppLogger.Write("Yeni fayl yaradıldı",_user.Username,f.NewFileName);}
        catch(Exception ex){MessageBox.Show("Fayl yaradıla bilmədi: "+ex.Message);}
    }
    private void RenameFile_Click(object? sender,EventArgs e)
    {
        var id=SelectedId();if(id==null||_trashMode){MessageBox.Show("Adını dəyişmək üçün aktiv fayl seçin.");return;}
        string old=Convert.ToString(grid.CurrentRow!.Cells[1].Value)??"";using var d=new RenameFileForm(old);if(d.ShowDialog(this)!=DialogResult.OK)return;
        try{_files.RenameFile(id.Value,d.NewFileName);RefreshFiles();AppLogger.Write("Faylın adı dəyişdirildi",_user.Username,$"{old} -> {d.NewFileName}");}catch(Exception ex){MessageBox.Show(ex.Message);}
    }
    private void EditFile(object? sender,EventArgs e)
    {
        var id=SelectedId();if(id==null||_trashMode){MessageBox.Show("Redaktə üçün aktiv fayl seçin.");return;}
        try{var data=_files.GetFileContent(id.Value);if(!TryDecodeText(data.Content,out string text)){MessageBox.Show("Bu fayl mətn formatında deyil. Preview və ya Yüklə funksiyasından istifadə edin.","Mətn redaktoru");return;}
            using var editor=new TextEditorForm(data.FileName,text);if(editor.ShowDialog(this)==DialogResult.OK){_files.UpdateTextFile(id.Value,editor.EditedText);RefreshFiles();AppLogger.Write("Fayl redaktə edildi",_user.Username,data.FileName);}}
        catch(Exception ex){MessageBox.Show("Fayl açıla bilmədi: "+ex.Message);}
    }
    private static bool TryDecodeText(byte[] bytes,out string text)
    {
        text="";try{if(bytes.Length>=4&&bytes[0]==0xFF&&bytes[1]==0xFE&&bytes[2]==0&&bytes[3]==0)text=new UTF32Encoding(false,true,true).GetString(bytes,4,bytes.Length-4);
            else if(bytes.Length>=2&&bytes[0]==0xFF&&bytes[1]==0xFE)text=new UnicodeEncoding(false,true,true).GetString(bytes,2,bytes.Length-2);
            else if(bytes.Length>=2&&bytes[0]==0xFE&&bytes[1]==0xFF)text=new UnicodeEncoding(true,true,true).GetString(bytes,2,bytes.Length-2);
            else if(bytes.Length>=3&&bytes[0]==0xEF&&bytes[1]==0xBB&&bytes[2]==0xBF)text=new UTF8Encoding(true,true).GetString(bytes,3,bytes.Length-3);
            else text=new UTF8Encoding(false,true).GetString(bytes);return !text.Contains('\0');}catch(DecoderFallbackException){text="";return false;}
    }
    private void DownloadFile(object? sender,EventArgs e)
    {
        var id=SelectedId();if(id==null){MessageBox.Show("Fayl seçin.");return;}string name=Convert.ToString(grid.CurrentRow!.Cells[1].Value)??"file";
        using var d=new SaveFileDialog{FileName=name,Title="Faylı kompüterə yüklə",OverwritePrompt=true};if(d.ShowDialog(this)!=DialogResult.OK)return;
        try{_files.SaveFile(id.Value,d.FileName);status.Text="Fayl deşifrə edilərək saxlanıldı.";AppLogger.Write("Fayl yükləndi",_user.Username,name);}catch(Exception ex){MessageBox.Show(ex.Message);}
    }
    private void PreviewFile_Click(object? sender,EventArgs e)
    {
        var id=SelectedId();if(id==null){MessageBox.Show("Fayl seçin.");return;}try{var data=_files.GetFileContent(id.Value);string ext=Path.GetExtension(data.FileName);string temp=Path.Combine(Path.GetTempPath(),"FileManagerPreview",Guid.NewGuid().ToString("N")+ext);Directory.CreateDirectory(Path.GetDirectoryName(temp)!);File.WriteAllBytes(temp,data.Content);Process.Start(new ProcessStartInfo(temp){UseShellExecute=true});AppLogger.Write("Fayl preview açıldı",_user.Username,data.FileName);}catch(Exception ex){MessageBox.Show("Preview açıla bilmədi: "+ex.Message);}
    }
    private void DeleteFile(object? sender,EventArgs e)
    {
        var ids=SelectedIds();if(ids.Count==0||_trashMode){MessageBox.Show("Zibil qutusuna göndərmək üçün aktiv fayl seçin.");return;}
        if(MessageBox.Show($"{ids.Count} fayl zibil qutusuna göndərilsin?","Təsdiq",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
        foreach(long id in ids)_files.MoveToTrash(id);RefreshFiles();AppLogger.Write("Fayllar zibil qutusuna göndərildi",_user.Username,$"Say: {ids.Count}");
    }
    private void ShowTrash_Click(object? sender,EventArgs e){var n=folderTree.Nodes.Cast<TreeNode>().FirstOrDefault(x=>Equals(x.Tag,"trash"));if(n!=null)folderTree.SelectedNode=n;}
    private void RestoreFile_Click(object? sender,EventArgs e){var ids=SelectedIds();if(!_trashMode||ids.Count==0){MessageBox.Show("Bərpa etmək üçün zibil qutusunda fayl seçin.");return;}foreach(var id in ids)_files.RestoreFile(id);RefreshFiles();AppLogger.Write("Fayllar bərpa edildi",_user.Username,$"Say: {ids.Count}");}
    private void PermanentDelete_Click(object? sender,EventArgs e){var ids=SelectedIds();if(!_trashMode||ids.Count==0){MessageBox.Show("Birdəfəlik silmək üçün zibil qutusunda fayl seçin.");return;}if(MessageBox.Show("Seçilmiş fayllar birdəfəlik silinsin? Bu əməliyyat geri qaytarılmır.","Təsdiq",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;foreach(var id in ids)_files.PermanentDelete(id);RefreshFiles();}
    private void BulkDelete_Click(object? sender,EventArgs e)=>DeleteFile(sender,e);

    private void CompressSelected_Click(object? sender,EventArgs e)
    {
        var id=SelectedId(); if(id==null){MessageBox.Show("Sıxışdırmaq üçün fayl seçin.");return;}
        string name=Convert.ToString(grid.CurrentRow!.Cells[1].Value)??"file";
        using var save=new SaveFileDialog{Filter="ZIP arxivi (*.zip)|*.zip",FileName=Path.GetFileNameWithoutExtension(name)+".zip"};
        if(save.ShowDialog(this)!=DialogResult.OK)return;
        try{var data=_files.GetFileContent(id.Value);using var fs=File.Create(save.FileName);using var zip=new System.IO.Compression.ZipArchive(fs,System.IO.Compression.ZipArchiveMode.Create);var entry=zip.CreateEntry(data.FileName,System.IO.Compression.CompressionLevel.Optimal);using var output=entry.Open();output.Write(data.Content);AppLogger.Write("Fayl ZIP formatında sıxışdırıldı",_user.Username,name);MessageBox.Show("ZIP arxivi yaradıldı.");}
        catch(Exception ex){MessageBox.Show("Sıxışdırma xətası: "+ex.Message);}
    }
    private void BulkDownload_Click(object? sender,EventArgs e)
    {
        var ids=SelectedIds();if(ids.Count==0){MessageBox.Show("Toplu yükləmə üçün faylları seçin.");return;}
        using var save=new SaveFileDialog{Filter="ZIP arxivi (*.zip)|*.zip",FileName="SelectedFiles.zip"};if(save.ShowDialog(this)!=DialogResult.OK)return;
        try{using var fs=File.Create(save.FileName);using var zip=new System.IO.Compression.ZipArchive(fs,System.IO.Compression.ZipArchiveMode.Create);foreach(long id in ids){var data=_files.GetFileContent(id);string entryName=data.FileName;int n=1;while(zip.GetEntry(entryName)!=null)entryName=$"{Path.GetFileNameWithoutExtension(data.FileName)}_{n++}{Path.GetExtension(data.FileName)}";var entry=zip.CreateEntry(entryName,System.IO.Compression.CompressionLevel.Optimal);using var output=entry.Open();output.Write(data.Content);}AppLogger.Write("Fayllar ZIP arxivinə toplu yükləndi",_user.Username,$"Say: {ids.Count}");MessageBox.Show("Seçilmiş fayllar ZIP arxivinə əlavə edildi.");}
        catch(Exception ex){MessageBox.Show("Toplu yükləmə xətası: "+ex.Message);}
    }

    private void CreateFolder_Click(object? sender,EventArgs e){string name=Interaction.InputBox("Yeni qovluğun adını daxil edin:","Qovluq yarat");if(string.IsNullOrWhiteSpace(name))return;try{_files.CreateFolder(name);BuildFolderTree();AppLogger.Write("Qovluq yaradıldı",_user.Username,name);}catch(Exception ex){MessageBox.Show("Qovluq yaradıla bilmədi: "+ex.Message);}}
    private void MoveFile_Click(object? sender,EventArgs e)
    {
        var ids=SelectedIds();if(ids.Count==0||_trashMode){MessageBox.Show("Köçürmək üçün aktiv fayl seçin.");return;}var folders=_files.GetFolders();string choices="0 - Ümumi qovluq"+Environment.NewLine+string.Join(Environment.NewLine,folders.Select(f=>$"{f.Id} - {f.Name}"));string answer=Interaction.InputBox("Qovluğun ID-sini daxil edin:\n"+choices,"Qovluğa köçür","0");if(!long.TryParse(answer,out long folderId))return;long? target=folderId==0?null:folderId;if(target!=null&&!folders.Any(f=>f.Id==target)){MessageBox.Show("Qovluq ID-si tapılmadı.");return;}foreach(var id in ids)_files.MoveFile(id,target);RefreshFiles();
    }
    private void VersionHistory_Click(object? sender,EventArgs e)
    {
        var id=SelectedId();if(id==null||_trashMode){MessageBox.Show("Versiya tarixçəsi üçün aktiv fayl seçin.");return;}var versions=_files.GetVersions(id.Value);if(versions.Count==0){MessageBox.Show("Bu fayl üçün əvvəlki versiya yoxdur.");return;}string list=string.Join(Environment.NewLine,versions.Select(v=>$"ID: {v.Id} | {v.Name} | {v.Created:dd.MM.yyyy HH:mm}"));string answer=Interaction.InputBox("Bərpa etmək istədiyiniz versiyanın ID-sini daxil edin:\n"+list,"Versiya tarixçəsi");if(!long.TryParse(answer,out long versionId))return;try{_files.RestoreVersion(versionId);RefreshFiles();AppLogger.Write("Fayl versiyası bərpa edildi",_user.Username,$"Fayl ID: {id}; Versiya ID: {versionId}");}catch(Exception ex){MessageBox.Show(ex.Message);}
    }
    private void Dashboard_Click(object? sender,EventArgs e){var d=_files.GetDashboard();MessageBox.Show($"İstifadəçi: {_user.Username}\nAktiv fayllar: {d.Count}\nYaddaş istifadəsi: {d.Bytes:N0} bayt ({d.Bytes/1024d/1024d:N2} MB)\nZibil qutusunda: {d.Deleted}","Dashboard",MessageBoxButtons.OK,MessageBoxIcon.Information);}
    private void VerifyIntegrity_Click(object? sender,EventArgs e){var ids=SelectedIds();if(ids.Count==0){MessageBox.Show("Yoxlamaq üçün fayl seçin.");return;}foreach(var id in ids){bool ok=_files.VerifyIntegrity(id);AppLogger.Write("SHA-256 bütövlük yoxlaması",_user.Username,$"ID={id}; Nəticə={(ok?"OK":"UYĞUNSUZ")}");MessageBox.Show($"Fayl ID {id}: {(ok?"Bütövlük təsdiqləndi.":"Hash uyğun gəlmir və ya hash yoxdur.")}","SHA-256 yoxlaması");}}
    private void Backup_Click(object? sender,EventArgs e){using var d=new SaveFileDialog{Filter="ZIP backup (*.zip)|*.zip",FileName=$"FileManagerBackup_{DateTime.Now:yyyyMMdd_HHmm}.zip",Title="Ehtiyat nüsxəni saxla"};if(d.ShowDialog(this)!=DialogResult.OK)return;try{_files.ExportBackup(d.FileName);AppLogger.Write("Backup yaradıldı",_user.Username,d.FileName);MessageBox.Show("Backup yaradıldı. Arxivdə fayllar şifrələnmiş Base64 məlumat kimi saxlanılır.");}catch(Exception ex){MessageBox.Show("Backup yaradıla bilmədi: "+ex.Message);}}
    private void ChangePassword_Click(object? sender,EventArgs e)
    {
        using var f=new PasswordChangeForm();if(f.ShowDialog(this)!=DialogResult.OK)return;try{AuthService.ChangePassword(_user,f.OldPassword,f.NewPassword);AppLogger.Write("Hesab parolu dəyişdirildi",_user.Username);MessageBox.Show("Parol dəyişdirildi. Fayllar yeni açarla yenidən şifrələndi.","Təhlükəsizlik",MessageBoxButtons.OK,MessageBoxIcon.Information);}catch(Exception ex){MessageBox.Show("Parol dəyişdirilə bilmədi: "+ex.Message);}
    }
    private void ShowLogs_Click(object? sender,EventArgs e){string text=_files.GetAuditLog()+Environment.NewLine+"--- Lokal TXT log ---"+Environment.NewLine+AppLogger.ReadAll();using var f=new Form{Text="Əməliyyat jurnalı",Size=new Size(900,600),StartPosition=FormStartPosition.CenterParent};var box=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,Dock=DockStyle.Fill,Font=new Font("Consolas",9),Text=text};f.Controls.Add(box);f.ShowDialog(this);}
    private void EncryptLocalFile_Click(object? sender,EventArgs e)
    {
        using var open=new OpenFileDialog{Title="Şifrələnəcək faylı seçin",CheckFileExists=true};if(open.ShowDialog(this)!=DialogResult.OK)return;using var save=new SaveFileDialog{FileName=Path.GetFileName(open.FileName)+".enc",Filter="Şifrələnmiş fayl (*.enc)|*.enc",DefaultExt="enc"};if(save.ShowDialog(this)!=DialogResult.OK)return;
        try{byte[] plain=File.ReadAllBytes(open.FileName);File.WriteAllBytes(save.FileName,EncryptedFileHeader.Concat(SecurityService.Encrypt(plain,_user.EncryptionKey)).ToArray());AppLogger.Write("Lokal fayl şifrələndi",_user.Username,open.FileName);MessageBox.Show("Fayl şifrələndi.");}catch(Exception ex){MessageBox.Show(ex.Message);}
    }
    private void DecryptLocalFile_Click(object? sender,EventArgs e)
    {
        using var open=new OpenFileDialog{Filter="Şifrələnmiş fayl (*.enc)|*.enc|Bütün fayllar (*.*)|*.*"};if(open.ShowDialog(this)!=DialogResult.OK)return;using var save=new SaveFileDialog{FileName=Path.GetFileNameWithoutExtension(open.FileName)};if(save.ShowDialog(this)!=DialogResult.OK)return;
        try{byte[] data=File.ReadAllBytes(open.FileName);if(data.Length<EncryptedFileHeader.Length||!data.AsSpan(0,EncryptedFileHeader.Length).SequenceEqual(EncryptedFileHeader))throw new InvalidDataException("Bu proqramın .enc formatı deyil.");byte[] plain=SecurityService.Decrypt(data.AsSpan(EncryptedFileHeader.Length).ToArray(),_user.EncryptionKey);File.WriteAllBytes(save.FileName,plain);AppLogger.Write("Lokal fayl deşifrə edildi",_user.Username,open.FileName);MessageBox.Show("Şifrə açıldı.");}catch(Exception ex){MessageBox.Show("Şifrə açıla bilmədi: "+ex.Message);}
    }
    private void Logout_Click(object? sender,EventArgs e)
    {
        if(MessageBox.Show("Hesabdan çıxıb başqa istifadəçi ilə daxil olmaq istəyirsiniz?","Hesabdan çıx",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
        AppLogger.Write("Hesabdan çıxış",_user.Username);Hide();using var login=new LoginForm();if(login.ShowDialog()==DialogResult.OK&&login.AuthenticatedUser!=null){using var next=new MainForm(login.AuthenticatedUser);next.ShowDialog();}Close();
    }
    private void ExitApplication(object? sender,EventArgs e){if(MessageBox.Show("Proqramdan çıxmaq istəyirsiniz?","Çıxışı təsdiqlə",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes){AppLogger.Write("Proqramdan çıxış",_user.Username);Application.Exit();}}
}
