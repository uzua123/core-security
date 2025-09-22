using Microsoft.AspNetCore.Http;
using TsSecurity.Application.Constants;
using TsSecurity.Application.Interfaces.Services.Core;

namespace TsSecurity.Application.Services.Core
{
    public class UsuarioContextService : IUsuarioContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuarioContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpContext? HttpContext => _httpContextAccessor.HttpContext;

        public int? UsuarioId =>
            TryParseIntItem(CustomClaimConst.UserId);

        public string? NombreUsuario =>
            HttpContext?.Items[CustomClaimConst.UserName]?.ToString();

        public string? NombreCompleto =>
            HttpContext?.Items[CustomClaimConst.FullName]?.ToString();

        public int? RolId =>
            TryParseIntItem(CustomClaimConst.RoleId);

        public bool IsAuthenticated =>
            HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        // Métodos privados para parseo
        private int? TryParseIntItem(string key)
        {
            var value = HttpContext?.Items[key]?.ToString();
            return int.TryParse(value, out var result) ? result : null;
        }
    }
}