using FileManagerEncryption.Models;
using FileManagerEncryption.Services;
using System.Text;
using System.Security.Cryptography;

namespace FileManagerEncryption.Forms;

public sealed partial class MainForm : Form
{
    private readonly AppUser _user;
    private readonly FileService _files;

    public MainForm(AppUser user)
    {
        _user = user;
        _files = new FileService(user);
        InitializeComponent();
        accountLabel.Text = "●  " + _user.Username;
        RefreshFiles();
        AppLogger.Write("Proqrama daxil oldu", _user.Username);
    }

    private void RefreshButton_Click(object? sender, EventArgs e)
    {
        RefreshFiles();
    }

    private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) EditFile(this, EventArgs.Empty);
    }

    private void ExitApplication(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Proqramdan çıxmaq istəyirsiniz?", "Çıxışı təsdiqlə",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            AppLogger.Write("Proqramdan çıxış", _user.Username);
            Application.Exit();
        }
    }

    private void DragEnterFiles(object? sender, DragEventArgs e) =>
        e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;

    private void DropFiles(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] paths) ProcessFiles(paths);
    }

    private void AddFiles(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Title = "Əlavə ediləcək faylları seçin", Multiselect = true, CheckFileExists = true };
        if (dlg.ShowDialog(this) == DialogResult.OK) ProcessFiles(dlg.FileNames);
    }

    private void ProcessFiles(IEnumerable<string> paths)
    {
        int count = 0;
        foreach (string path in paths)
        {
            try { if (File.Exists(path)) { _files.AddFile(path); count++; } }
            catch (Exception ex) { MessageBox.Show($"{Path.GetFileName(path)} əlavə edilə bilmədi:\n{ex.Message}", "Yükləmə xətası", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        RefreshFiles();
        status.Text = $"{count} fayl bazaya şifrələnərək əlavə edildi.";
        AppLogger.Write("Fayl əlavə edildi", _user.Username, $"Say: {count}");
    }

    private long? SelectedId()
    {
        if (grid.CurrentRow?.Cells[0].Value == null) return null;
        return Convert.ToInt64(grid.CurrentRow.Cells[0].Value);
    }

    private void NewFile_Click(object? sender, EventArgs e)
    {
        using var form = new NewFileForm();
        if (form.ShowDialog(this) != DialogResult.OK) return;
        try { _files.AddNewTextFile(form.NewFileName, form.NewFileContent); RefreshFiles(); status.Text = "Yeni fayl yaradıldı və şifrələnərək bazaya yazıldı."; AppLogger.Write("Yeni fayl yaradıldı", _user.Username, form.NewFileName); }
        catch (Exception ex) { AppLogger.Write("Yeni fayl yaratma xətası", _user.Username, ex.Message); MessageBox.Show("Fayl yaradıla bilmədi: " + ex.Message); }
    }

    private void RenameFile_Click(object? sender, EventArgs e)
    {
        var id = SelectedId(); if (id is null) { MessageBox.Show("Adını dəyişmək üçün fayl seçin."); return; }
        string oldName = Convert.ToString(grid.CurrentRow!.Cells[1].Value) ?? "";
        using var dialog = new RenameFileForm(oldName);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { _files.RenameFile(id.Value, dialog.NewFileName); RefreshFiles(); status.Text = "Faylın adı dəyişdirildi."; AppLogger.Write("Faylın adı dəyişdirildi", _user.Username, $"{oldName} -> {dialog.NewFileName}"); }
        catch (Exception ex) { AppLogger.Write("Ad dəyişmə xətası", _user.Username, ex.Message); MessageBox.Show("Ad dəyişdirilə bilmədi: " + ex.Message); }
    }

    // Lokal faylı istifadəçinin hesab açarı ilə AES-256-GCM formatında .enc faylına çevirir.
    private static readonly byte[] EncryptedFileHeader = Encoding.ASCII.GetBytes("FMENC01");

    private void EncryptLocalFile_Click(object? sender, EventArgs e)
    {
        using var open = new OpenFileDialog
        {
            Title = "Şifrələnəcək faylı seçin",
            CheckFileExists = true,
            Multiselect = false
        };
        if (open.ShowDialog(this) != DialogResult.OK) return;

        string suggestedName = Path.GetFileName(open.FileName) + ".enc";
        using var save = new SaveFileDialog
        {
            Title = "Şifrələnmiş faylı saxla",
            FileName = suggestedName,
            Filter = "Şifrələnmiş fayl (*.enc)|*.enc|Bütün fayllar (*.*)|*.*",
            AddExtension = true,
            DefaultExt = "enc",
            OverwritePrompt = true
        };
        if (save.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            byte[] plain = File.ReadAllBytes(open.FileName);
            byte[] encrypted = SecurityService.Encrypt(plain, _user.EncryptionKey);
            byte[] output = EncryptedFileHeader.Concat(encrypted).ToArray();
            File.WriteAllBytes(save.FileName, output);
            status.Text = $"Fayl AES-256-GCM ilə şifrələndi: {Path.GetFileName(save.FileName)}";
            AppLogger.Write("Lokal fayl şifrələndi", _user.Username,
                $"{open.FileName} -> {save.FileName}; Ölçü: {plain.Length} bayt");
            MessageBox.Show("Fayl uğurla şifrələndi. Şifrəni açmaq üçün eyni istifadəçi hesabı ilə daxil olun.",
                "Şifrələmə tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            AppLogger.Write("Lokal fayl şifrələmə xətası", _user.Username, ex.ToString());
            MessageBox.Show("Fayl şifrələnə bilmədi:\n" + ex.Message, "Şifrələmə xətası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DecryptLocalFile_Click(object? sender, EventArgs e)
    {
        using var open = new OpenFileDialog
        {
            Title = "Şifrələnmiş .enc faylını seçin",
            Filter = "Şifrələnmiş fayl (*.enc)|*.enc|Bütün fayllar (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };
        if (open.ShowDialog(this) != DialogResult.OK) return;

        string originalName = Path.GetFileNameWithoutExtension(open.FileName);
        using var save = new SaveFileDialog
        {
            Title = "Deşifrələnmiş faylı saxla",
            FileName = originalName,
            OverwritePrompt = true,
            Filter = "Bütün fayllar (*.*)|*.*"
        };
        if (save.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            byte[] encryptedFile = File.ReadAllBytes(open.FileName);
            if (encryptedFile.Length < EncryptedFileHeader.Length ||
                !encryptedFile.AsSpan(0, EncryptedFileHeader.Length).SequenceEqual(EncryptedFileHeader))
                throw new InvalidDataException("Bu fayl proqramın .enc formatında şifrələnmiş faylı deyil.");

            byte[] packedCipher = encryptedFile.AsSpan(EncryptedFileHeader.Length).ToArray();
            byte[] plain = SecurityService.Decrypt(packedCipher, _user.EncryptionKey);
            File.WriteAllBytes(save.FileName, plain);
            status.Text = $"Faylın şifrəsi açıldı: {Path.GetFileName(save.FileName)}";
            AppLogger.Write("Lokal faylın şifrəsi açıldı", _user.Username,
                $"{open.FileName} -> {save.FileName}; Ölçü: {plain.Length} bayt");
            MessageBox.Show("Faylın şifrəsi uğurla açıldı.", "Deşifrələmə tamamlandı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (CryptographicException)
        {
            AppLogger.Write("Lokal fayl deşifrələmə xətası", _user.Username, open.FileName);
            MessageBox.Show("Şifrə açılmadı. Fayl başqa istifadəçi hesabı ilə şifrələnmiş ola bilər və ya fayl zədələnib.",
                "Deşifrələmə xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            AppLogger.Write("Lokal fayl deşifrələmə xətası", _user.Username, ex.ToString());
            MessageBox.Show("Faylın şifrəsi açıla bilmədi:\n" + ex.Message, "Deşifrələmə xətası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DownloadFile(object? sender, EventArgs e)
    {
        var id = SelectedId();
        if (id is null) { MessageBox.Show("Əvvəlcə siyahıdan fayl seçin."); return; }
        string name = Convert.ToString(grid.CurrentRow!.Cells[1].Value) ?? "file";
        using var dlg = new SaveFileDialog { FileName = name, Title = "Faylı kompüterə yüklə", OverwritePrompt = true };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            try { _files.SaveFile(id.Value, dlg.FileName); status.Text = "Fayl deşifrə edilərək yadda saxlanıldı."; AppLogger.Write("Fayl kompüterə yükləndi", _user.Username, name); }
            catch (Exception ex) { MessageBox.Show("Fayl yüklənmədi: " + ex.Message); }
        }
    }

    private void EditFile(object? sender, EventArgs e)
    {
        var id = SelectedId();
        if (id is null) { MessageBox.Show("Əvvəlcə siyahıdan fayl seçin."); return; }
        try
        {
            var data = _files.GetFileContent(id.Value);
            // Extension is not authoritative: text content can have any filename extension.
            if (!TryDecodeText(data.Content, out string text))
            {
                MessageBox.Show(
                    "Seçilmiş fayl mətn faylı deyil (məsələn, PDF, şəkil və ya DOCX). Bu redaktor yalnız mətn fayllarını dəyişə bilir. Faylı kompüterə çıxarmaq üçün ‘Yüklə’ düyməsindən istifadə edin.",
                    "Mətn redaktoru", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var editor = new TextEditorForm(data.FileName, text);
            if (editor.ShowDialog(this) == DialogResult.OK)
            {
                _files.UpdateTextFile(id.Value, editor.EditedText);
                RefreshFiles();
                status.Text = "Dəyişikliklər şifrələnərək bazada yadda saxlanıldı.";
                AppLogger.Write("Fayl məzmunu redaktə edildi", _user.Username, data.FileName);
            }
        }
        catch (Exception ex) { MessageBox.Show("Fayl açıla bilmədi: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private static bool TryDecodeText(byte[] bytes, out string text)
    {
        text = string.Empty;
        if (bytes.Length == 0) return true;

        // TXT faylları UTF-8, UTF-8 BOM, UTF-16 LE/BE və UTF-32 ola bilər.
        // UTF-16 mətnində sıfır baytları normaldır; onları avtomatik binary saymaq olmaz.
        try
        {
            if (bytes.Length >= 4 && bytes[0] == 0xFF && bytes[1] == 0xFE && bytes[2] == 0x00 && bytes[3] == 0x00)
                text = new UTF32Encoding(false, true, true).GetString(bytes, 4, bytes.Length - 4);
            else if (bytes.Length >= 4 && bytes[0] == 0x00 && bytes[1] == 0x00 && bytes[2] == 0xFE && bytes[3] == 0xFF)
                text = new UTF32Encoding(true, true, true).GetString(bytes, 4, bytes.Length - 4);
            else if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
                text = new UnicodeEncoding(false, true, true).GetString(bytes, 2, bytes.Length - 2);
            else if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
                text = new UnicodeEncoding(true, true, true).GetString(bytes, 2, bytes.Length - 2);
            else if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                text = new UTF8Encoding(true, true).GetString(bytes, 3, bytes.Length - 3);
            else
            {
                // BOM olmayan UTF-16 fayllarını da müəyyən et.
                int evenZeros = 0, oddZeros = 0;
                for (int i = 0; i < bytes.Length; i++)
                    if (bytes[i] == 0) { if (i % 2 == 0) evenZeros++; else oddZeros++; }

                if (oddZeros > bytes.Length / 5 && evenZeros == 0)
                    text = new UnicodeEncoding(false, false, true).GetString(bytes);
                else if (evenZeros > bytes.Length / 5 && oddZeros == 0)
                    text = new UnicodeEncoding(true, false, true).GetString(bytes);
                else
                    text = new UTF8Encoding(false, true).GetString(bytes);
            }

            // İdarəedici NUL simvolları olan fayl böyük ehtimalla binary formatdır.
            // UTF-16/32 artıq düzgün decode olunduğu üçün burada NUL yoxlamırıq.
            return true;
        }
        catch (DecoderFallbackException)
        {
            text = string.Empty;
            return false;
        }
    }

    private void DeleteFile(object? sender, EventArgs e)
    {
        var id = SelectedId();
        if (id is null) { MessageBox.Show("Silmək üçün fayl seçin."); return; }
        if (MessageBox.Show("Seçilmiş fayl bazadan silinsin?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            try { string deletedName = Convert.ToString(grid.CurrentRow!.Cells[1].Value) ?? ""; _files.DeleteFile(id.Value); RefreshFiles(); status.Text = "Fayl silindi."; AppLogger.Write("Fayl silindi", _user.Username, deletedName); }
            catch (Exception ex) { MessageBox.Show("Fayl silinmədi: " + ex.Message); }
        }
    }

    private void RefreshFiles()
    {
        try
        {
            var items = _files.GetFiles();
            grid.DataSource = null;
            grid.DataSource = items;
            status.Text = items.Count == 0 ? "Bazaya əlavə edilmiş fayl yoxdur." : $"Sistemdəki fayllar: {items.Count}";
        }
        catch (Exception ex)
        {
            status.Text = "Fayllar yüklənərkən xəta baş verdi.";
            AppLogger.Write("Fayl siyahısı xətası", _user.Username, ex.Message);
            MessageBox.Show("Fayllar yüklənmədi. PostgreSQL bağlantısını və istifadəçi məlumatlarını yoxlayın:\n" + ex.Message, "Verilənlər bazası xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
