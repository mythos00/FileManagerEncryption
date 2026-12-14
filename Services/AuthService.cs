using FileManagerEncryption.Data;
using FileManagerEncryption.Models;
using Npgsql;
using System.Security.Cryptography;

namespace FileManagerEncryption.Services;

public static class AuthService
{
    public static void Register(string username, string password)
    {
        byte[] salt = SecurityService.NewSalt();
        byte[] hash = SecurityService.DeriveKey(password, salt);
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("INSERT INTO app_users(username,password_hash,password_salt) VALUES(@u,@h,@s)", con);
        cmd.Parameters.AddWithValue("u", username);
        cmd.Parameters.AddWithValue("h", hash);
        cmd.Parameters.AddWithValue("s", salt);
        cmd.ExecuteNonQuery();
    }

    public static AppUser? Login(string username, string password)
    {
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new NpgsqlCommand("SELECT id,username,password_hash,password_salt FROM app_users WHERE username=@u", con);
        cmd.Parameters.AddWithValue("u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        int id = r.GetInt32(0); string name = r.GetString(1);
        byte[] savedHash = (byte[])r[2]; byte[] salt = (byte[])r[3];
        byte[] key = SecurityService.DeriveKey(password, salt);
        if (!CryptographicOperations.FixedTimeEquals(savedHash, key)) return null;
        return new AppUser { Id = id, Username = name, EncryptionKey = key };
    }
}
