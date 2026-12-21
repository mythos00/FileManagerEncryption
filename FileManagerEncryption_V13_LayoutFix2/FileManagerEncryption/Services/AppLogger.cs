using FileManagerEncryption.Data;
using Npgsql;

namespace FileManagerEncryption.Services;

public static class AppLogger
{
    private static readonly object Sync = new();
    private static readonly string LogDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
    private static readonly string LogPath = Path.Combine(LogDirectory, "system-log.txt");

    public static void Write(string action, string? username = null, string? details = null)
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);
            string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] User={username ?? "system"} | {action}" +
                          (string.IsNullOrWhiteSpace(details) ? "" : $" | {details.Replace(Environment.NewLine, " ")}");
            lock (Sync) File.AppendAllText(LogPath, line + Environment.NewLine, new System.Text.UTF8Encoding(true));
        }
        catch { }
        try
        {
            using var con = Database.GetConnection(); con.Open();
            using var cmd = new NpgsqlCommand(@"INSERT INTO audit_events(user_id,action,details)
                SELECT id,@a,@d FROM app_users WHERE username=@u
                UNION ALL SELECT NULL,@a,@d WHERE @u='system'", con);
            cmd.Parameters.AddWithValue("a", action);
            cmd.Parameters.AddWithValue("d", (object?)details ?? DBNull.Value);
            cmd.Parameters.AddWithValue("u", username ?? "system");
            cmd.ExecuteNonQuery();
        }
        catch { }
    }

    public static string ReadAll()
    {
        Directory.CreateDirectory(LogDirectory);
        return File.Exists(LogPath) ? File.ReadAllText(LogPath) : "Log hələ yaradılmayıb.";
    }
}
