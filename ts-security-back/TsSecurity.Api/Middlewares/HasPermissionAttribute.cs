using Microsoft.AspNetCore.Authorization;

namespace TsSecurity.Api.Middlewares
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string accion, string recurso)
            : base(policy: "RecursoAccion")
        {
            Accion = accion;
            Recurso = recurso;
        }

        public string Accion { get; }
        public string Recurso { get; }
    }
}
