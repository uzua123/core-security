namespace TsSecurity.Application.Interfaces.Services.Core
{
    public interface IGeneratorService
    {
        string HashPassword(string password);
        bool VerifyPassword(string hashedPassword, string plainPassword);
        string GeneratePassword(int length = 8);
        string GenerateCode(int length = 6);

        string HashToken(string token);
        bool VerificarToken(string token, string hashAlmacenado);
    }
}
