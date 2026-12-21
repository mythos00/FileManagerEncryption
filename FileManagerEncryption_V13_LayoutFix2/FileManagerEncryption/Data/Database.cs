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
        if (!File.Exists(path))
            throw new FileNotFoundException("appsettings.json tapılmadı.");

        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        _connectionString = doc.RootElement.GetProperty("ConnectionString").GetString() ?? "";

        if (string.IsNullOrWhiteSpace(_connectionString))
            throw new InvalidOperationException("ConnectionString boşdur.");

        using var con = GetConnection();
        con.Open();

        // Mövcud cədvəllər və məlumatlar saxlanılır. Yalnız çatışmayan struktur əlavə edilir.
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
            );

            ALTER TABLE stored_files ADD COLUMN IF NOT EXISTS folder_id BIGINT NULL;
            ALTER TABLE stored_files ADD COLUMN IF NOT EXISTS folder_name TEXT;
            ALTER TABLE stored_files ADD COLUMN IF NOT EXISTS is_deleted BOOLEAN NOT NULL DEFAULT FALSE;
            ALTER TABLE stored_files ADD COLUMN IF NOT EXISTS deleted_at TIMESTAMPTZ NULL;
            ALTER TABLE stored_files ADD COLUMN IF NOT EXISTS updated_at TIMESTAMPTZ NULL;
            ALTER TABLE stored_files ADD COLUMN IF NOT EXISTS sha256 TEXT NULL;

            CREATE TABLE IF NOT EXISTS user_folders (
                id BIGSERIAL PRIMARY KEY,
                user_id INTEGER NOT NULL REFERENCES app_users(id) ON DELETE CASCADE,
                folder_name TEXT NOT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                UNIQUE(user_id, folder_name)
            );

            CREATE TABLE IF NOT EXISTS file_versions (
                id BIGSERIAL PRIMARY KEY,
                file_id BIGINT NOT NULL REFERENCES stored_files(id) ON DELETE CASCADE,
                user_id INTEGER NOT NULL REFERENCES app_users(id) ON DELETE CASCADE,
                content_base64 TEXT NOT NULL,
                file_size BIGINT NOT NULL,
                saved_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );

            ALTER TABLE file_versions ADD COLUMN IF NOT EXISTS file_name TEXT;
            ALTER TABLE file_versions ADD COLUMN IF NOT EXISTS content_type TEXT;
            ALTER TABLE file_versions ADD COLUMN IF NOT EXISTS sha256 TEXT NULL;
            ALTER TABLE file_versions ADD COLUMN IF NOT EXISTS saved_at TIMESTAMPTZ NOT NULL DEFAULT NOW();

            CREATE TABLE IF NOT EXISTS audit_logs (
                id BIGSERIAL PRIMARY KEY,
                user_id INTEGER NULL REFERENCES app_users(id) ON DELETE SET NULL,
                action TEXT NOT NULL,
                details TEXT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );

            CREATE INDEX IF NOT EXISTS ix_stored_files_user_created
                ON stored_files(user_id, created_at DESC);
            CREATE INDEX IF NOT EXISTS ix_file_versions_file_saved
                ON file_versions(file_id, saved_at DESC);
            CREATE INDEX IF NOT EXISTS ix_audit_logs_user
                ON audit_logs(user_id, created_at DESC);
        ", con);

        cmd.ExecuteNonQuery();
    }
}
