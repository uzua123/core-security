using Microsoft.Extensions.Configuration;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using TsSecurity.Application.Configuration;
using TsSecurity.Application.Interfaces.Services;

namespace TsSecurity.Application.Services.Core
{
    //public class EncryptionService : IEncryptionService
    //{
    //    private readonly IConfiguration _configuration;

    //    public EncryptionService(IConfiguration configuration)
    //    {
    //        _configuration = configuration;
    //    }

    //    private byte[] GetKeyFromConfiguration()
    //    {
    //        var securitySetting = new SecuritySetting();
    //        _configuration.GetSection("SecuritySetting").Bind(securitySetting);

    //        var keyString = securitySetting.Encryption.Key;
    //        var keyBytes = Encoding.UTF8.GetBytes(keyString);

    //        if (keyBytes.Length != 32)
    //            throw new ArgumentException("Encryption key must be exactly 32 bytes (256 bits).");

    //        return keyBytes;
    //    }

    //    public string Encrypt(string plaintext)
    //    {
    //        var keyBytes = GetKeyFromConfiguration();

    //        byte[] iv = RandomNumberGenerator.GetBytes(12); // 12-byte IV
    //        byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
    //        byte[] ciphertext = new byte[plaintextBytes.Length];
    //        byte[] tag = new byte[16];

    //        using var aesGcm = new AesGcm(keyBytes);
    //        aesGcm.Encrypt(iv, plaintextBytes, ciphertext, tag);

    //        byte[] result = new byte[iv.Length + tag.Length + ciphertext.Length];
    //        Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
    //        Buffer.BlockCopy(tag, 0, result, iv.Length, tag.Length);
    //        Buffer.BlockCopy(ciphertext, 0, result, iv.Length + tag.Length, ciphertext.Length);

    //        return Convert.ToBase64String(result);
    //    }

    //    public string Decrypt(string encryptedText)
    //    {
    //        if (string.IsNullOrEmpty(encryptedText))
    //            throw new ArgumentException("Encrypted text cannot be null or empty.");

    //        byte[] fullCipher = Convert.FromBase64String(encryptedText);

    //        if (fullCipher.Length < 28)
    //            throw new ArgumentException("Invalid cipher data size.");

    //        byte[] iv = new byte[12];
    //        byte[] tag = new byte[16];
    //        int cipherLength = fullCipher.Length - iv.Length - tag.Length;
    //        byte[] ciphertext = new byte[cipherLength];

    //        Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
    //        Buffer.BlockCopy(fullCipher, iv.Length, tag, 0, tag.Length);
    //        Buffer.BlockCopy(fullCipher, iv.Length + tag.Length, ciphertext, 0, cipherLength);

    //        byte[] plaintext = new byte[ciphertext.Length];

    //        var keyBytes = GetKeyFromConfiguration();

    //        try
    //        {
    //            using var aesGcm = new AesGcm(keyBytes);
    //            aesGcm.Decrypt(iv, ciphertext, tag, plaintext);
    //        }
    //        catch (CryptographicException ex)
    //        {
    //            throw new SecurityException("Failed to decrypt data. The data may have been tampered with.", ex);
    //        }

    //        return Encoding.UTF8.GetString(plaintext);
    //    }
    //}


}