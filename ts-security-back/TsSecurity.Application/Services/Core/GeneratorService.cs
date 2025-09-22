using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;
using TsSecurity.Application.Interfaces.Services.Core;

namespace TsSecurity.Application.Services.Core
{
    public class GeneratorService : IGeneratorService
    {
        private readonly PasswordHasher<string> _passwordHasher = new();

        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(null, password);
        }

        public bool VerifyPassword(string hashedPassword, string plainPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(null, hashedPassword, plainPassword);
            return result == PasswordVerificationResult.Success;
        }

        public string GeneratePassword(int length = 8)
        {
            if (length < 4)
                throw new ArgumentException("Password length must be at least 4 to ensure character diversity.");

            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string symbols = "!@#$%&*()-_=+[]{}<>?";

            string allChars = uppercase + lowercase + digits + symbols;

            var passwordChars = new List<char>
            {
                GetRandomChar(uppercase),
                GetRandomChar(lowercase),
                GetRandomChar(digits),
                GetRandomChar(symbols)
            };

            for (int i = passwordChars.Count; i < length; i++)
            {
                passwordChars.Add(GetRandomChar(allChars));
            }

            return Shuffle(passwordChars);
        }


        public string GenerateCode(int length = 6)
        {
            if (length < 1)
                throw new ArgumentException("Code length must be at least 1.");

            const string digits = "0123456789";
            var codeChars = new char[length];

            using (var rng = RandomNumberGenerator.Create())
            {
                var buffer = new byte[length];
                rng.GetBytes(buffer);

                for (int i = 0; i < length; i++)
                {
                    codeChars[i] = digits[buffer[i] % digits.Length];
                }
            }

            return new string(codeChars);
        }

        public string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        public bool VerificarToken(string token, string hashAlmacenado)
        {
            var hashIngresado = HashToken(token);
            return hashIngresado == hashAlmacenado;
        }

        #region Metodo internos
        private static char GetRandomChar(string chars)
        {
            var buffer = new byte[1];
            using (var rng = RandomNumberGenerator.Create())
            {
                do
                {
                    rng.GetBytes(buffer);
                }
                while (buffer[0] >= 256 - 256 % chars.Length);
            }
            return chars[buffer[0] % chars.Length];
        }

        private static string Shuffle(List<char> chars)
        {
            var buffer = new byte[chars.Count];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(buffer);
            }

            return new string(chars
                .Select((c, i) => new { c, order = buffer[i] })
                .OrderBy(x => x.order)
                .Select(x => x.c)
                .ToArray());
        }

        #endregion


    }
}