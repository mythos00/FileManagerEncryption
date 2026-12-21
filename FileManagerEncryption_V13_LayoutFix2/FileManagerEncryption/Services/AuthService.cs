using FileManagerEncryption.Data;
using FileManagerEncryption.Models;
using Npgsql;
using System.Security.Cryptography;

namespace FileManagerEncryption.Services;

public static class AuthService
{
    public static void Register(string username,string password)
    {
        if(string.IsNullOrWhiteSpace(username)||username.Trim().Length<3)throw new ArgumentException("İstifadəçi adı ən azı 3 simvol olmalıdır.");
        if(password.Length<8)throw new ArgumentException("Parol ən azı 8 simvol olmalıdır.");
        byte[] salt=SecurityService.NewSalt();byte[] hash=SecurityService.DeriveKey(password,salt);
        using var con=Database.GetConnection();con.Open();using var cmd=new NpgsqlCommand("INSERT INTO app_users(username,password_hash,password_salt) VALUES(@u,@h,@s)",con);
        cmd.Parameters.AddWithValue("u",username.Trim());cmd.Parameters.AddWithValue("h",hash);cmd.Parameters.AddWithValue("s",salt);cmd.ExecuteNonQuery();
    }
    public static AppUser? Login(string username,string password)
    {
        using var con=Database.GetConnection();con.Open();using var cmd=new NpgsqlCommand("SELECT id,username,password_hash,password_salt FROM app_users WHERE username=@u",con);
        cmd.Parameters.AddWithValue("u",username.Trim());using var r=cmd.ExecuteReader();if(!r.Read())return null;
        int id=r.GetInt32(0);string name=r.GetString(1);byte[] saved=(byte[])r[2];byte[] salt=(byte[])r[3];byte[] key=SecurityService.DeriveKey(password,salt);
        if(!CryptographicOperations.FixedTimeEquals(saved,key))return null;return new AppUser{Id=id,Username=name,EncryptionKey=key};
    }
    public static void ChangePassword(AppUser user,string oldPassword,string newPassword)
    {
        if(newPassword.Length<8)throw new ArgumentException("Yeni parol ən azı 8 simvol olmalıdır.");
        byte[] oldKey=SecurityService.DeriveKey(oldPassword,GetSalt(user.Id));
        if(!CryptographicOperations.FixedTimeEquals(oldKey,user.EncryptionKey))throw new InvalidOperationException("Köhnə parol yanlışdır.");
        byte[] salt=SecurityService.NewSalt();byte[] newKey=SecurityService.DeriveKey(newPassword,salt);
        using var con=Database.GetConnection();con.Open();using var tx=con.BeginTransaction();
        var files=new List<(long Id,string Data)>();using(var q=new NpgsqlCommand("SELECT id,content_base64 FROM stored_files WHERE user_id=@u",con,tx)){q.Parameters.AddWithValue("u",user.Id);using var r=q.ExecuteReader();while(r.Read())files.Add((r.GetInt64(0),r.GetString(1)));}
        foreach(var f in files){byte[] plain=SecurityService.Decrypt(Convert.FromBase64String(f.Data),oldKey);string data=Convert.ToBase64String(SecurityService.Encrypt(plain,newKey));using var u=new NpgsqlCommand("UPDATE stored_files SET content_base64=@d WHERE id=@id AND user_id=@u",con,tx);u.Parameters.AddWithValue("d",data);u.Parameters.AddWithValue("id",f.Id);u.Parameters.AddWithValue("u",user.Id);u.ExecuteNonQuery();}
        var versions=new List<(long Id,string Data)>();using(var q=new NpgsqlCommand("SELECT id,content_base64 FROM file_versions WHERE user_id=@u",con,tx)){q.Parameters.AddWithValue("u",user.Id);using var r=q.ExecuteReader();while(r.Read())versions.Add((r.GetInt64(0),r.GetString(1)));}
        foreach(var v in versions){byte[] plain=SecurityService.Decrypt(Convert.FromBase64String(v.Data),oldKey);string data=Convert.ToBase64String(SecurityService.Encrypt(plain,newKey));using var u=new NpgsqlCommand("UPDATE file_versions SET content_base64=@d WHERE id=@id AND user_id=@u",con,tx);u.Parameters.AddWithValue("d",data);u.Parameters.AddWithValue("id",v.Id);u.Parameters.AddWithValue("u",user.Id);u.ExecuteNonQuery();}
        using(var u=new NpgsqlCommand("UPDATE app_users SET password_hash=@h,password_salt=@s WHERE id=@u",con,tx)){u.Parameters.AddWithValue("h",newKey);u.Parameters.AddWithValue("s",salt);u.Parameters.AddWithValue("u",user.Id);u.ExecuteNonQuery();}
        tx.Commit();user.EncryptionKey=newKey;
    }
    private static byte[] GetSalt(int userId){using var c=Database.GetConnection();c.Open();using var q=new NpgsqlCommand("SELECT password_salt FROM app_users WHERE id=@u",c);q.Parameters.AddWithValue("u",userId);return(byte[])q.ExecuteScalar()!;}
}
