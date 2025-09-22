using TsSecurity.Application.Constants;

namespace TsSecurity.Api.Middlewares
{
    public class UsuarioClaimsMiddleware
    {
        private readonly RequestDelegate _next;

        public UsuarioClaimsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var claims = context.User.Claims.ToList();

                var usuarioId = claims.FirstOrDefault(c => c.Type == CustomClaimConst.UserId)?.Value;
                var nombreUsuario = claims.FirstOrDefault(c => c.Type == CustomClaimConst.UserName)?.Value;
                var nombreCompleto = claims.FirstOrDefault(c => c.Type == CustomClaimConst.FullName)?.Value;
                var rolId = claims.FirstOrDefault(c => c.Type == CustomClaimConst.RoleId)?.Value;

                if (!string.IsNullOrEmpty(usuarioId))
                    context.Items[CustomClaimConst.UserId] = usuarioId;

                if (!string.IsNullOrEmpty(nombreUsuario))
                    context.Items[CustomClaimConst.UserName] = nombreUsuario;

                if (!string.IsNullOrEmpty(nombreCompleto))
                    context.Items[CustomClaimConst.FullName] = nombreCompleto;

                if (!string.IsNullOrEmpty(rolId))
                    context.Items[CustomClaimConst.RoleId] = rolId;
            }

            await _next(context);
        }
    }

}
