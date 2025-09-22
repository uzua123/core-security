using TsSecurity.Domain.Entities.Base;

namespace TsSecurity.Domain.Entities
{
    public class Usuario : BaseAuditableEntity
    {
        public int EmpresaId { get; set; }
        public int TipoDocumento { get; set; }
        public string Login { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string NumeroDocumento { get; set; }
        public string? Correo { get; set; }
        public string ContraseniaHash { get; set; }
        public bool UsarMFA { get; set; }
        public bool MfaHabilitado { get; set; }
        public byte TipoMFA { get; set; }
        public string? ClaveSecretaMFA { get; set; }
        public DateTime? UltimaValidacionLogin { get; set; }
        public int IntentosFallidosLogin { get; set; }
        public DateTime? UltimaValidacionMFA { get; set; }
        public int IntentosFallidosMFA { get; set; }


        public Empresa Empresa { get; set; }
        public ICollection<UsuarioRol> UsuarioRoles { get; set; }
        public ICollection<RestriccionAcceso> UsuarioRestriccionAccesos { get; set; }
        public ICollection<RecuperacionContrasenia> RecuperacionContrasenias { get; set; }
    }
}