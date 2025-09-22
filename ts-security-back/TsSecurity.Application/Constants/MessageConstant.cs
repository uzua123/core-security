namespace TsSecurity.Application.Constants
{
    public static class MessageConstant
    {
        public const string MESSAGE_SUCCESS = "Operación exitosa.";
        public const string MESSAGE_FAILED = "Operación fallida.";
        public const string MESSAGE_ERROR = "Ocurrió un error, intente más tarde.";
        public const string MESSAGE_UNAUTHORIZED = "Acceso denegado: usuario no autenticado.";
        public const string MESSAGE_VALIDATION_ERROR = "Algunos campos contienen errores.";
        public const string MESSAGE_QUERY_SUCCESS = "Consulta exitosa.";
        public const string MESSAGE_SAVE_SUCCESS = "Se registró correctamente.";
        public const string MESSAGE_SAVE_ERROR = "No se pudo registrar.";
        public const string MESSAGE_UPDATE_SUCCESS = "Se actualizó correctamente.";
        public const string MESSAGE_DELETE_SUCCESS = "Se eliminó correctamente.";
        public const string MESSAGE_DELETE_ERROR = "No se pudo eliminar.";
        public const string MESSAGE_QUERY_EMPTY = "No se encontraron registros.";
        public const string MESSAGE_EXISTS = "El registro ya existe";
        public const string MESSAGE_EXIST_EMAIL = "Ya existe un registro con ese correo.";
        public const string MESSAGE_EXIST_NAME = "Ya existe un registro con ese nombre."; 
        public const string MESSAGE_EXIST_DOCUMENT = "Ya existe un registro con ese número de documento.";
        public const string MESSAGE_NOT_EXISTS = "El registro no existe.";

        // Seguridad
        public const string MESSAGE_CREDENCIALES_INVALIDAS = "Usuario y/o contraseña no son correctos.";
        public const string MESSAGE_LOGIN_SUCCESS = "Inicio de sesión exitoso. Bienvenido.";
        public const string MESSAGE_RESTRICCION_RANGO_FECHAS = "Tu acceso está restringido del {0} al {1}.";
        public const string MESSAGE_RESTRICCION_RANGO_FECHAS2 = "Tu acceso está restringido entre el [FECHAINICIO] y el [FECHAFIN].";
        public const string MESSAGE_LOGIN_USUARIO_EXIST = "Ya existe un registro con ese usuario.";
        public const string MESSAGE_DYNAMIC_KEY_REQUIRED = "La clave dinámica es requerida.";
        public const string MESSAGE_DYNAMIC_KEY_VALID = "La clave dinámica es válida.";
        public const string MESSAGE_DYNAMIC_KEY_INVALID = "La clave dinámica es inválida.";
        public const string MESSAGE_MFA_ENABLED = "MFA habilitado correctamente.";
        public const string MESSAGE_INVALID_CREDENTIALS_WITH_ATTEMPTS = "Usuario y/o contraseña inválidos. Te quedan {0} intento(s).";
        public const string MESSAGE_DYNAMIC_KEY_INVALID_WITH_ATTEMPTS = "La clave dinámica es inválida. Te quedan {0} intento(s).";
        public const string MESSAGE_BLOCKED_BY_LOGIN_ATTEMPTS =
            "Tu cuenta ha sido bloqueada por múltiples intentos fallidos de inicio de sesión. Contacta al administrador para restablecer el acceso.";
        public const string MESSAGE_BLOCKED_BY_MFA_ATTEMPTS =
            "Tu cuenta ha sido bloqueada por demasiados intentos incorrectos del código de autenticación. Contacta al administrador para restablecer el acceso.";

        // Importacion
        public const string MESSAGE_IMPORT_SUCCESS = "La importación se procesó correctamente.";
        public const string MESSAGE_IMPORT_PARTIAL = "La importación se completó con observaciones.";
        public const string MESSAGE_IMPORT_FAILED = "La importación no se pudo completar.";

        // Exportación
        public const string MESSAGE_EXPORT_SUCCESS = "La exportación se procesó correctamente.";
        public const string MESSAGE_EXPORT_FAILED = "La exportación no se pudo completar.";
    }

    public static class MessageRecuperacion
    {
        public const string CODE_SENT = "El código de recuperación ha sido enviado a tu correo.";
        public const string CODE_INVALID = "El código no es válido o ha expirado.";
        public const string PASSWORD_CHANGED = "Tu contraseña ha sido restablecida correctamente.";
    }

    public static class MessageEmpresa
    {
        public const string NOT_EXISTS = "La empresa no existe.";
        public const string EXISTS = "La empresa ya existe.";
    }

    public static class MessageAplicacion
    {
        public const string NOT_EXISTS = "La aplicación no existe.";
        public const string EXISTS = "La aplicación ya existe.";
    }

    public static class MessageMenu
    {
        public const string NOT_EXISTS = "El menú no existe.";
        public const string EXISTS = "El menú ya existe.";
    }

    public static class MessageRol
    {
        public const string NOT_EXISTS = "El rol no existe.";
        public const string ROLE_IS_PARENT_OF_OTHERS = "No se puede eliminar el rol porque está asignado como padre de otro(s) rol(es).";
        public const string EXISTS = "El rol ya existe.";
    }
    public static class MessageRecurso
    {
        public const string NOT_EXISTS = "El recurso no existe.";
        public const string HAS_CHILDREN = "No se puede eliminar el recurso porque tiene subrecursos.";
        public const string HAS_DEPENDENCIES = "No se puede eliminar el recurso porque tiene dependencias asociadas.";
    }

    public static class MessageUsuario
    {
        public const string NOT_EXISTS = "El usuario no existe.";
        public const string EXISTS = "El usuario ya existe.";
        public const string INACTIVE = "El usuario se encuentra inactivo.";
        public const string BLOCKED = "Tu cuenta ha sido bloqueada por motivos de seguridad. Contacta al administrador para restablecer el acceso.";


        public const string EMAIL_SENT = "Correo de bienvenida enviado exitosamente.";
        public const string EMAIL_FAILED = "No se pudo enviar el correo de bienvenida."; 
        public const string CREATED_BUT_EMAIL_FAILED = "Usuario creado, pero no se pudo enviar el correo de bienvenida.";
    }

    public static class MessageUsuarioRol
    {
        public const string NOT_EXISTS = "No existe una asignación del mismo rol para el usuario.";
        public const string EXISTS = "Ya existe una asignación del mismo rol para el usuario.";
        public const string EXISTS_ASSIGNED = "El usuario ya tiene una asignación registrada.";
        public const string NOT_ASSIGNED = "El usuario no tiene un rol asignado.";
    }

    public static class MessageTipoMotivo
    {
        public const string NOT_EXISTS = "No existe el tipo de motivo";
        public const string EXISTS = "Ya existe el tipo de motivo.";
    }

    public static class MessagePermiso
    {
        public const string ROLE_REQUIRED_FOR_PERMISSION = "Se requiere al menos un rol para asociar permisos.";
        public const string NO_CHANGES = "No se realizaron cambios en los permisos.";
        public const string CONFIGURED_SUCCESS = "El permiso ha sido configurado correctamente.";

    }

}