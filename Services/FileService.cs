using FileManagerEncryption.Data;
using FileManagerEncryption.Models;
using Npgsql;

namespace FileManagerEncryption.Services;

public sealed class FileService
{
    private readonly AppUser _user;
    public FileService(AppUser user) => _user = user;

    public void AddFile(string path)
    {
        byte[] plain = File.ReadAllBytes(path);
        byte[] encrypted = SecurityService.Encrypt(plain, _user.EncryptionKey);
        string base64 = Convert.ToBase64String(encrypted);
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand(@"INSERT INTO stored_files(user_id,file_name,content_type,file_size,content_base64)
            VALUES(@uid,@name,@type,@size,@data)", con);
        cmd.Parameters.AddWithValue("uid", _user.Id);
        cmd.Parameters.AddWithValue("name", Path.GetFileName(path));
        cmd.Parameters.AddWithValue("type", Path.GetExtension(path));
        cmd.Parameters.AddWithValue("size", (long)plain.Length);
        cmd.Parameters.AddWithValue("data", base64);
        cmd.ExecuteNonQuery();
    }

    public List<StoredFile> GetFiles()
    {
        var files = new List<StoredFile>();
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("SELECT id,file_name,COALESCE(content_type,''),file_size,created_at FROM stored_files WHERE user_id=@uid ORDER BY created_at DESC", con);
        cmd.Parameters.AddWithValue("uid", _user.Id);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            DateTime databaseTime = r.GetDateTime(4);
            DateTime localTime = databaseTime.Kind switch
            {
                DateTimeKind.Utc => databaseTime.ToLocalTime(),
                DateTimeKind.Local => databaseTime,
                // Köhnə timestamp-without-time-zone sütunları Npgsql tərəfindən Unspecified qaytarılır.
                // Belə dəyərləri olduğu kimi lokal vaxt kimi göstəririk.
                _ => DateTime.SpecifyKind(databaseTime, DateTimeKind.Local)
            };

            files.Add(new StoredFile
            {
                Id = r.GetInt64(0),
                FileName = r.GetString(1),
                ContentType = r.GetString(2),
                FileSize = r.GetInt64(3),
                CreatedAt = localTime
            });
        }
        return files;
    }

    public void SaveFile(long id, string destination)
    {
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("SELECT content_base64,file_name FROM stored_files WHERE id=@id AND user_id=@uid", con);
        cmd.Parameters.AddWithValue("id", id); cmd.Parameters.AddWithValue("uid", _user.Id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) throw new InvalidOperationException("Fayl tapılmadı.");
        string base64 = r.GetString(0);
        byte[] encrypted = Convert.FromBase64String(base64);
        byte[] plain = SecurityService.Decrypt(encrypted, _user.EncryptionKey);
        File.WriteAllBytes(destination, plain);
    }


    public (string FileName, byte[] Content) GetFileContent(long id)
    {
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("SELECT file_name,content_base64 FROM stored_files WHERE id=@id AND user_id=@uid", con);
        cmd.Parameters.AddWithValue("id", id); cmd.Parameters.AddWithValue("uid", _user.Id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) throw new InvalidOperationException("Fayl tapılmadı.");
        var name = r.GetString(0);
        var encrypted = Convert.FromBase64String(r.GetString(1));
        return (name, SecurityService.Decrypt(encrypted, _user.EncryptionKey));
    }

    public void UpdateTextFile(long id, string text)
    {
        byte[] plain = new System.Text.UTF8Encoding(true).GetBytes(text);
        string base64 = Convert.ToBase64String(SecurityService.Encrypt(plain, _user.EncryptionKey));
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("UPDATE stored_files SET content_base64=@data,file_size=@size WHERE id=@id AND user_id=@uid", con);
        cmd.Parameters.AddWithValue("data", base64); cmd.Parameters.AddWithValue("size", (long)plain.Length);
        cmd.Parameters.AddWithValue("id", id); cmd.Parameters.AddWithValue("uid", _user.Id);
        if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("Fayl tapılmadı.");
    }


    public void AddNewTextFile(string fileName, string content)
    {
        if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("Fayl adı boş ola bilməz.");
        if (!Path.HasExtension(fileName)) fileName += ".txt";
        byte[] plain = new System.Text.UTF8Encoding(true).GetBytes(content ?? string.Empty);
        string base64 = Convert.ToBase64String(SecurityService.Encrypt(plain, _user.EncryptionKey));
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand(@"INSERT INTO stored_files(user_id,file_name,content_type,file_size,content_base64)
            VALUES(@uid,@name,@type,@size,@data)", con);
        cmd.Parameters.AddWithValue("uid", _user.Id); cmd.Parameters.AddWithValue("name", fileName);
        cmd.Parameters.AddWithValue("type", Path.GetExtension(fileName)); cmd.Parameters.AddWithValue("size", (long)plain.Length);
        cmd.Parameters.AddWithValue("data", base64); cmd.ExecuteNonQuery();
    }

    public void RenameFile(long id, string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Yeni fayl adı boş ola bilməz.");
        newName = Path.GetFileName(newName.Trim());
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("UPDATE stored_files SET file_name=@name, content_type=@type WHERE id=@id AND user_id=@uid", con);
        cmd.Parameters.AddWithValue("name", newName); cmd.Parameters.AddWithValue("type", Path.GetExtension(newName));
        cmd.Parameters.AddWithValue("id", id); cmd.Parameters.AddWithValue("uid", _user.Id);
        if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("Fayl tapılmadı.");
    }

    public void DeleteFile(long id)
    {
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("DELETE FROM stored_files WHERE id=@id AND user_id=@uid", con);
        cmd.Parameters.AddWithValue("id", id); cmd.Parameters.AddWithValue("uid", _user.Id);
        cmd.ExecuteNonQuery();
    }
}
