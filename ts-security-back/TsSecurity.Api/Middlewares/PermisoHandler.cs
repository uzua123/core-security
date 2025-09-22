using Microsoft.AspNetCore.Authorization;
using TsSecurity.Application.Constants;
using TsSecurity.Application.Interfaces.Repositories;

namespace TsSecurity.Api.Middlewares
{
    public class PermisoRequirement : IAuthorizationRequirement
    {
        public string Accion { get; set; }
        public string Recurso { get; set; }

        public PermisoRequirement(string accion = "", string recurso = "")
        {
            Accion = accion;
            Recurso = recurso;
        }
    }

    public class PermisoHandler : AuthorizationHandler<PermisoRequirement>
    {
        private readonly ISecurityRepository _securityRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PermisoHandler(
            ISecurityRepository permisoService,
            IHttpContextAccessor httpContextAccessor)
        {
            _securityRepository = permisoService;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermisoRequirement requirement)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null) return;

            var user = httpContext.User;
            if (!user.Identity.IsAuthenticated) return;

            var usuarioIdClaim = user.FindFirst(CustomClaimConst.UserId);
            if (!int.TryParse(usuarioIdClaim?.Value, out int usuarioId)) return;

            // Extraer información de la política desde el atributo o ruta
            var endpoint = httpContext.GetEndpoint();
            var authorizeData = endpoint?.Metadata.GetOrderedMetadata<HasPermissionAttribute>()
                                 .FirstOrDefault();

            if (authorizeData == null) return;

            var accionCodigo = authorizeData.Accion.ToLower();
            var recursoNombre = authorizeData.Recurso.ToLower();

            // Consultar directamente en la BD si tiene acceso
            var tienePermiso = await _securityRepository.TienePermiso(usuarioId, accionCodigo, recursoNombre);

            if (tienePermiso)
            {
                context.Succeed(requirement);
            }
        }



    }
}
