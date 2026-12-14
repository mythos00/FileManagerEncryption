using Npgsql;
using System.Text.Json;

namespace FileManagerEncryption.Data;

public static class Database
{
    private static string _connectionString = "";
    public static NpgsqlConnection GetConnection() => new(_connectionString);

    public static void Initialize()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path)) throw new FileNotFoundException("appsettings.json tapılmadı.");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        _connectionString = doc.RootElement.GetProperty("ConnectionString").GetString() ?? "";
        using var con = GetConnection();
        con.Open();
        using var cmd = new NpgsqlCommand(@"
            CREATE TABLE IF NOT EXISTS app_users (
                id SERIAL PRIMARY KEY,
                username VARCHAR(80) NOT NULL UNIQUE,
                password_hash BYTEA NOT NULL,
                password_salt BYTEA NOT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );
            CREATE TABLE IF NOT EXISTS stored_files (
                id BIGSERIAL PRIMARY KEY,
                user_id INTEGER NOT NULL REFERENCES app_users(id) ON DELETE CASCADE,
                file_name TEXT NOT NULL,
                content_type TEXT,
                file_size BIGINT NOT NULL,
                content_base64 TEXT NOT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );", con);
        cmd.ExecuteNonQuery();
    }
}
