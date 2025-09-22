using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TsSecurity.Application.Configuration;
using TsSecurity.Application.Constants;
using TsSecurity.Application.DTOs.Security;
using TsSecurity.Application.Interfaces.Services.Core;

namespace TsSecurity.Application.Services.Core
{
    public class JwtService : IJwtService
    {
        private readonly SecuritySetting _securitySetting;

        public JwtService(IOptions<SecuritySetting> jwtOptions)
        {
            _securitySetting = jwtOptions.Value ?? throw new ArgumentNullException(nameof(jwtOptions));
            if (string.IsNullOrWhiteSpace(_securitySetting.Jwt.SecretKey))
            {
                throw new ArgumentException("La clave JWT no está configurada.");
            }
        }

        public string CreateToken(LoginDto usuario, ref DateTime vigencia, ref int expiracionEnMinutos)
        {
            try
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                    new Claim(CustomClaimConst.UserId, usuario.Id.ToString()),
                    new Claim(CustomClaimConst.UserName, usuario.NombreUsuario),
                    new Claim(CustomClaimConst.FullName, usuario.NombreCompleto),
                    new Claim(CustomClaimConst.RoleId, usuario.RolId.ToString())
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_securitySetting.Jwt.SecretKey));

                //vigencia = DateTime.UtcNow.AddHours(8);
                vigencia = DateTime.UtcNow.AddMinutes(_securitySetting.Jwt.ExpirationInMinutes);
                expiracionEnMinutos = _securitySetting.Jwt.ExpirationInMinutes;
                var tokenDescription = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = vigencia,
                    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescription);
                return tokenHandler.WriteToken(token);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al generar el token JWT.", ex);
            }
        }
    }
}
