namespace FileManagerEncryption.Models;

public sealed class AppUser
{
    public int Id { get; init; }
    public string Username { get; init; } = "";
    public byte[] EncryptionKey { get; set; } = Array.Empty<byte>();
}
