using Microsoft.AspNetCore.Http;
using TsSecurity.Application.Interfaces.Services.Core;

namespace TsSecurity.Application.Services.Core
{
    public class RequestContextService: IRequestContextService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;

        public RequestContextService(IHttpContextAccessor httpContextAccessor) { 
            _httpContextAccessor = httpContextAccessor;
        }


        public string GetIp()
        {
            var httpContext = _httpContextAccessor?.HttpContext;
            if (httpContext == null) return "0.0.0.0";

            var headers = httpContext.Request.Headers;

            // Prioridad: X-Forwarded-For, X-Real-IP, CF-Connecting-IP, luego IP directa
            if (headers.ContainsKey("X-Forwarded-For"))
                return headers["X-Forwarded-For"].ToString().Split(',').First().Trim();

            if (headers.ContainsKey("X-Real-IP"))
                return headers["X-Real-IP"].ToString();

            if (headers.ContainsKey("CF-Connecting-IP"))
                return headers["CF-Connecting-IP"].ToString();

            var ip = httpContext.Connection.RemoteIpAddress?.ToString();
            return !string.IsNullOrEmpty(ip) && ip != "::1" ? ip : "127.0.0.1";
        }

        
    }
}
