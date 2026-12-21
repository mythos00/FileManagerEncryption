namespace FileManagerEncryption.Models;

public sealed class StoredFile
{
    public long Id { get; set; }
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
    public string FolderName { get; set; } = "Ümumi";
    public string Integrity { get; set; } = "Yoxlanmayıb";
}
