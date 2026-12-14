using System.Security.Cryptography;

namespace FileManagerEncryption.Services;

public static class SecurityService
{
    private const int Iterations = 600_000;
    public static byte[] NewSalt() => RandomNumberGenerator.GetBytes(16);
    public static byte[] DeriveKey(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);

    public static byte[] Encrypt(byte[] plain, byte[] key)
    {
        byte[] nonce = RandomNumberGenerator.GetBytes(12);
        byte[] cipher = new byte[plain.Length];
        byte[] tag = new byte[16];
        using var aes = new AesGcm(key, 16);
        aes.Encrypt(nonce, plain, cipher, tag);
        return nonce.Concat(tag).Concat(cipher).ToArray();
    }

    public static byte[] Decrypt(byte[] packed, byte[] key)
    {
        if (packed.Length < 28) throw new CryptographicException("Şifrələnmiş məlumat yanlışdır.");
        byte[] nonce = packed[..12];
        byte[] tag = packed[12..28];
        byte[] cipher = packed[28..];
        byte[] plain = new byte[cipher.Length];
        using var aes = new AesGcm(key, 16);
        aes.Decrypt(nonce, cipher, tag, plain);
        return plain;
    }
}
