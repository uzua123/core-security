namespace TsSecurity.Application.Configuration
{
    public class SecuritySetting
    {
        public Encryption Encryption { get; set; }
        public Jwt Jwt { get; set; }
    }
    public class Encryption
    {
        public string Key { get; set; }
    }
    public class Jwt
    {
        public string SecretKey { get; set; }
        public int ExpirationInMinutes { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}