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
        catch { /* Logging must not stop normal application work. */ }
    }
}
