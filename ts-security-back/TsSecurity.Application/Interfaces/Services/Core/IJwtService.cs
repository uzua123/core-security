using TsSecurity.Application.DTOs.Security;

namespace TsSecurity.Application.Interfaces.Services.Core
{
    public interface IJwtService
    {
        string CreateToken(LoginDto user, ref DateTime vigencia,ref int expiracionEnMinutos);
    }
}
