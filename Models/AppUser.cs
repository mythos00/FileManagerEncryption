namespace FileManagerEncryption.Models;

public sealed class AppUser
{
    public int Id { get; init; }
    public string Username { get; init; } = "";
    // AES açarı yalnız cari sessiyada saxlanılır; bazaya yazılmır.
    public byte[] EncryptionKey { get; init; } = Array.Empty<byte>();
}
