namespace TsSecurity.Application.Interfaces.Services.Core
{
    public interface IEncryptionService
    {
        string Encrypt(string plainText);
        string Decrypt(string cipherText);
    }
}
