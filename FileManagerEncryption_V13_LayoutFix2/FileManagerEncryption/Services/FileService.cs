using FileManagerEncryption.Data;
using FileManagerEncryption.Models;
using Npgsql;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FileManagerEncryption.Services;

public sealed class FileService
{
    private readonly AppUser _user;
    public FileService(AppUser user) => _user = user;

    private static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data));
    private static string ToBase64(byte[] plain, byte[] key) => Convert.ToBase64String(SecurityService.Encrypt(plain, key));
    private static byte[] FromBase64(string value, byte[] key) => SecurityService.Decrypt(Convert.FromBase64String(value), key);

    public void AddFile(string path, long? folderId = null)
    {
        byte[] plain = File.ReadAllBytes(path);
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand(@"INSERT INTO stored_files(user_id,folder_id,file_name,content_type,file_size,content_base64,sha256)
            VALUES(@uid,@folder,@name,@type,@size,@data,@hash)", con);
        cmd.Parameters.AddWithValue("uid", _user.Id); cmd.Parameters.AddWithValue("folder", (object?)folderId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("name", Path.GetFileName(path)); cmd.Parameters.AddWithValue("type", Path.GetExtension(path));
        cmd.Parameters.AddWithValue("size", (long)plain.Length); cmd.Parameters.AddWithValue("data", ToBase64(plain, _user.EncryptionKey));
        cmd.Parameters.AddWithValue("hash", Hash(plain)); cmd.ExecuteNonQuery();
    }

    public List<StoredFile> GetFiles(string? search = null, long? folderId = null, bool includeAllFolders = false, bool deleted = false)
    {
        var files = new List<StoredFile>();
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand(@"SELECT f.id,f.file_name,COALESCE(f.content_type,''),f.file_size,f.created_at,
            COALESCE(d.folder_name,'Ümumi'),CASE WHEN f.sha256 IS NULL THEN 'Yoxlanmayıb' ELSE 'Hazırdır' END
            FROM stored_files f LEFT JOIN user_folders d ON d.id=f.folder_id AND d.user_id=f.user_id
            WHERE f.user_id=@uid AND f.is_deleted=@deleted
              AND (@search='' OR f.file_name ILIKE '%'||@search||'%')
              AND (@deleted OR @allfolders OR f.folder_id IS NOT DISTINCT FROM @folder)
            ORDER BY f.created_at DESC", con);
        cmd.Parameters.AddWithValue("uid", _user.Id); cmd.Parameters.AddWithValue("deleted", deleted);
        cmd.Parameters.AddWithValue("search", search ?? ""); cmd.Parameters.AddWithValue("allfolders", includeAllFolders);
        cmd.Parameters.AddWithValue("folder", (object?)folderId ?? DBNull.Value);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            DateTime dt = r.GetDateTime(4);
            if (dt.Kind == DateTimeKind.Utc) dt = dt.ToLocalTime();
            else if (dt.Kind == DateTimeKind.Unspecified) dt = DateTime.SpecifyKind(dt, DateTimeKind.Local);
            files.Add(new StoredFile { Id=r.GetInt64(0), FileName=r.GetString(1), ContentType=r.GetString(2), FileSize=r.GetInt64(3), CreatedAt=dt, FolderName=r.GetString(5), Integrity=r.GetString(6) });
        }
        return files;
    }

    public (string FileName, byte[] Content) GetFileContent(long id)
    {
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("SELECT file_name,content_base64 FROM stored_files WHERE id=@id AND user_id=@uid AND is_deleted=FALSE", con);
        cmd.Parameters.AddWithValue("id", id); cmd.Parameters.AddWithValue("uid", _user.Id);
        using var r = cmd.ExecuteReader(); if (!r.Read()) throw new InvalidOperationException("Fayl tapılmadı.");
        return (r.GetString(0), FromBase64(r.GetString(1), _user.EncryptionKey));
    }

    public void SaveFile(long id, string destination) => File.WriteAllBytes(destination, GetFileContent(id).Content);

    public void UpdateTextFile(long id, string text)
    {
        byte[] plain = new UTF8Encoding(true).GetBytes(text ?? "");

        using var con = Database.GetConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        // Əvvəlki məzmunu versiya tarixçəsinə yazırıq.
        using (var exists = new NpgsqlCommand(
            "SELECT COUNT(*) FROM stored_files WHERE id=@id AND user_id=@uid AND is_deleted=FALSE",
            con, tx))
        {
            exists.Parameters.AddWithValue("id", id);
            exists.Parameters.AddWithValue("uid", _user.Id);
            if (Convert.ToInt64(exists.ExecuteScalar()) == 0)
                throw new InvalidOperationException("Fayl tapılmadı və ya zibil qutusundadır.");
        }

        SaveVersion(con, tx, id);

        using var cmd = new NpgsqlCommand(@"
            UPDATE stored_files
            SET content_base64=@data,
                file_size=@size,
                sha256=@hash,
                updated_at=NOW()
            WHERE id=@id AND user_id=@uid AND is_deleted=FALSE",
            con, tx);

        cmd.Parameters.AddWithValue("data", ToBase64(plain, _user.EncryptionKey));
        cmd.Parameters.AddWithValue("size", (long)plain.Length);
        cmd.Parameters.AddWithValue("hash", Hash(plain));
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("uid", _user.Id);

        if (cmd.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Dəyişiklik yadda saxlanmadı.");

        tx.Commit();
    }

    private void SaveVersion(NpgsqlConnection con, NpgsqlTransaction tx, long id)
    {
        using var cmd = new NpgsqlCommand(@"INSERT INTO file_versions(file_id,user_id,file_name,content_type,file_size,content_base64,sha256)
            SELECT id,user_id,file_name,content_type,file_size,content_base64,sha256 FROM stored_files WHERE id=@id AND user_id=@uid", con, tx);
        cmd.Parameters.AddWithValue("id", id); cmd.Parameters.AddWithValue("uid", _user.Id); cmd.ExecuteNonQuery();
    }

    public void AddNewTextFile(string fileName, string content, long? folderId = null)
    {
        if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("Fayl adı boş ola bilməz.");
        fileName=Path.GetFileName(fileName.Trim()); if(!Path.HasExtension(fileName)) fileName += ".txt";
        byte[] plain=new UTF8Encoding(true).GetBytes(content ?? "");
        using var con=Database.GetConnection(); con.Open();
        using var cmd=new NpgsqlCommand(@"INSERT INTO stored_files(user_id,folder_id,file_name,content_type,file_size,content_base64,sha256)
            VALUES(@uid,@folder,@name,@type,@size,@data,@hash)",con);
        cmd.Parameters.AddWithValue("uid",_user.Id); cmd.Parameters.AddWithValue("folder",(object?)folderId??DBNull.Value);
        cmd.Parameters.AddWithValue("name",fileName); cmd.Parameters.AddWithValue("type",Path.GetExtension(fileName));
        cmd.Parameters.AddWithValue("size",(long)plain.Length); cmd.Parameters.AddWithValue("data",ToBase64(plain,_user.EncryptionKey)); cmd.Parameters.AddWithValue("hash",Hash(plain)); cmd.ExecuteNonQuery();
    }

    public void RenameFile(long id,string newName)
    {
        if(string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Yeni fayl adı boş ola bilməz.");
        newName=Path.GetFileName(newName.Trim()); using var con=Database.GetConnection(); con.Open();
        using var cmd=new NpgsqlCommand("UPDATE stored_files SET file_name=@n,content_type=@t,updated_at=NOW() WHERE id=@id AND user_id=@uid AND is_deleted=FALSE",con);
        cmd.Parameters.AddWithValue("n",newName); cmd.Parameters.AddWithValue("t",Path.GetExtension(newName)); cmd.Parameters.AddWithValue("id",id); cmd.Parameters.AddWithValue("uid",_user.Id);
        if(cmd.ExecuteNonQuery()==0) throw new InvalidOperationException("Fayl tapılmadı.");
    }

    public void MoveToTrash(long id)
    {
        using var con=Database.GetConnection(); con.Open(); using var cmd=new NpgsqlCommand("UPDATE stored_files SET is_deleted=TRUE,deleted_at=NOW() WHERE id=@id AND user_id=@uid",con);
        cmd.Parameters.AddWithValue("id",id); cmd.Parameters.AddWithValue("uid",_user.Id); cmd.ExecuteNonQuery();
    }
    public void RestoreFile(long id)
    {
        using var con=Database.GetConnection(); con.Open(); using var cmd=new NpgsqlCommand("UPDATE stored_files SET is_deleted=FALSE,deleted_at=NULL WHERE id=@id AND user_id=@uid",con);
        cmd.Parameters.AddWithValue("id",id); cmd.Parameters.AddWithValue("uid",_user.Id); cmd.ExecuteNonQuery();
    }
    public void PermanentDelete(long id)
    {
        using var con=Database.GetConnection(); con.Open(); using var cmd=new NpgsqlCommand("DELETE FROM stored_files WHERE id=@id AND user_id=@uid AND is_deleted=TRUE",con);
        cmd.Parameters.AddWithValue("id",id); cmd.Parameters.AddWithValue("uid",_user.Id); cmd.ExecuteNonQuery();
    }
    public void DeleteFile(long id) => MoveToTrash(id);

    public long CreateFolder(string name)
    {
        name=Path.GetFileName(name.Trim()); if(string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Qovluq adı boş ola bilməz.");
        using var con=Database.GetConnection(); con.Open(); using var cmd=new NpgsqlCommand("INSERT INTO user_folders(user_id,folder_name) VALUES(@u,@n) RETURNING id",con);
        cmd.Parameters.AddWithValue("u",_user.Id); cmd.Parameters.AddWithValue("n",name); return (long)cmd.ExecuteScalar()!;
    }
    public List<(long Id,string Name)> GetFolders()
    {
        var result=new List<(long,string)>(); using var con=Database.GetConnection(); con.Open(); using var cmd=new NpgsqlCommand("SELECT id,folder_name FROM user_folders WHERE user_id=@u ORDER BY folder_name",con);
        cmd.Parameters.AddWithValue("u",_user.Id); using var r=cmd.ExecuteReader(); while(r.Read()) result.Add((r.GetInt64(0),r.GetString(1))); return result;
    }
    public void MoveFile(long fileId,long? folderId)
    {
        using var con=Database.GetConnection(); con.Open(); using var cmd=new NpgsqlCommand("UPDATE stored_files SET folder_id=@f,updated_at=NOW() WHERE id=@id AND user_id=@u AND is_deleted=FALSE",con);
        cmd.Parameters.AddWithValue("f",(object?)folderId??DBNull.Value); cmd.Parameters.AddWithValue("id",fileId); cmd.Parameters.AddWithValue("u",_user.Id); cmd.ExecuteNonQuery();
    }

    public List<(long Id,string Name,DateTime Created)> GetVersions(long fileId)
    {
        var a=new List<(long,string,DateTime)>(); using var con=Database.GetConnection(); con.Open(); using var cmd=new NpgsqlCommand("SELECT id,COALESCE(file_name,'Versiya'),saved_at FROM file_versions WHERE file_id=@f AND user_id=@u ORDER BY saved_at DESC",con);
        cmd.Parameters.AddWithValue("f",fileId); cmd.Parameters.AddWithValue("u",_user.Id); using var r=cmd.ExecuteReader(); while(r.Read()) a.Add((r.GetInt64(0),r.GetString(1),r.GetDateTime(2).ToLocalTime())); return a;
    }
    public void RestoreVersion(long versionId)
    {
        using var con=Database.GetConnection(); con.Open(); using var tx=con.BeginTransaction();
        long fileId; using(var q=new NpgsqlCommand("SELECT file_id FROM file_versions WHERE id=@v AND user_id=@u",con,tx)){q.Parameters.AddWithValue("v",versionId);q.Parameters.AddWithValue("u",_user.Id);fileId=(long?)q.ExecuteScalar()??throw new InvalidOperationException("Versiya tapılmadı.");}
        SaveVersion(con,tx,fileId);
        using var cmd=new NpgsqlCommand(@"UPDATE stored_files f SET file_name=v.file_name,content_type=v.content_type,file_size=v.file_size,content_base64=v.content_base64,sha256=v.sha256
            FROM file_versions v WHERE v.id=@v AND v.file_id=f.id AND f.user_id=@u",con,tx);
        cmd.Parameters.AddWithValue("v",versionId);cmd.Parameters.AddWithValue("u",_user.Id);cmd.ExecuteNonQuery();tx.Commit();
    }

    public bool VerifyIntegrity(long id)
    {
        string encoded; string saved;
        using (var con = Database.GetConnection())
        {
            con.Open();
            using var cmd = new NpgsqlCommand("SELECT content_base64,sha256 FROM stored_files WHERE id=@id AND user_id=@u", con);
            cmd.Parameters.AddWithValue("id", id); cmd.Parameters.AddWithValue("u", _user.Id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) throw new InvalidOperationException("Fayl tapılmadı.");
            encoded = r.GetString(0); saved = r.IsDBNull(1) ? "" : r.GetString(1);
        }
        var plain = FromBase64(encoded, _user.EncryptionKey);
        var actual = SHA256.HashData(plain);
        if (saved == "")
        {
            using var con = Database.GetConnection(); con.Open();
            using var update = new NpgsqlCommand("UPDATE stored_files SET sha256=@h WHERE id=@id AND user_id=@u", con);
            update.Parameters.AddWithValue("h", Convert.ToHexString(actual)); update.Parameters.AddWithValue("id", id); update.Parameters.AddWithValue("u", _user.Id); update.ExecuteNonQuery();
            return true;
        }
        return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(saved), actual);
    }

    public (int Count,long Bytes,int Deleted) GetDashboard()
    {
        using var con=Database.GetConnection();con.Open();using var cmd=new NpgsqlCommand("SELECT COUNT(*) FILTER(WHERE NOT is_deleted),COALESCE(SUM(file_size) FILTER(WHERE NOT is_deleted),0),COUNT(*) FILTER(WHERE is_deleted) FROM stored_files WHERE user_id=@u",con);
        cmd.Parameters.AddWithValue("u",_user.Id);using var r=cmd.ExecuteReader();r.Read();return(checked((int)r.GetInt64(0)),r.GetInt64(1),checked((int)r.GetInt64(2)));
    }

    public void ExportBackup(string destination)
    {
        using var con=Database.GetConnection();con.Open();using var cmd=new NpgsqlCommand("SELECT id,file_name,COALESCE(content_type,''),file_size,content_base64,created_at,COALESCE(sha256,'') FROM stored_files WHERE user_id=@u ORDER BY id",con);
        cmd.Parameters.AddWithValue("u",_user.Id);var rows=new List<object>();using(var r=cmd.ExecuteReader())while(r.Read())rows.Add(new { Id=r.GetInt64(0),Name=r.GetString(1),Type=r.GetString(2),Size=r.GetInt64(3),EncryptedBase64=r.GetString(4),CreatedAt=r.GetDateTime(5),Sha256=r.GetString(6) });
        using var fs=File.Create(destination);using var zip=new ZipArchive(fs,ZipArchiveMode.Create);var entry=zip.CreateEntry("backup.json");using var writer=new StreamWriter(entry.Open(),Encoding.UTF8);writer.Write(JsonSerializer.Serialize(new { Username=_user.Username,ExportedAt=DateTimeOffset.Now,Files=rows },new JsonSerializerOptions{WriteIndented=true}));
    }

    public string GetAuditLog()
    {
        using var con=Database.GetConnection();con.Open();using var cmd=new NpgsqlCommand("SELECT to_char(created_at AT TIME ZONE 'Asia/Baku','DD.MM.YYYY HH24:MI:SS')||' | '||action||' | '||COALESCE(details,'') FROM audit_logs WHERE user_id=@u ORDER BY created_at DESC LIMIT 500",con);
        cmd.Parameters.AddWithValue("u",_user.Id);using var r=cmd.ExecuteReader();var sb=new StringBuilder();while(r.Read())sb.AppendLine(r.GetString(0));return sb.Length==0?"Əməliyyat yoxdur.":sb.ToString();
    }
}
