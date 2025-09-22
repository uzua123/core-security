namespace TsSecurity.Application.Constants
{
    public static class ParametroConstant
    {
        public const string ESTADO = "ESTADO";
        public const string TIPO_RECURSO = "TIPO_RECURSO";
        public const string TIPO_ACCION = "TIPO_ACCION";
        public const string TIPO_MFA = "TIPO_MFA";
        public const string MOTIVO_RESTRICCION = "MOTIVO_RESTRICCION";
        public const string CONFIG_SEGURIDAD = "CONFIG_SEGURIDAD";


        public static class ConfigSeguridad
        {
            public const string MAX_INTENTOS_LOGIN = "MAX_INTENTOS_LOGIN";
            public const string MAX_INTENTOS_MFA = "MAX_INTENTOS_MFA";
            public const string CODIGO_SEGURIDAD_MINUTOS = "CODIGO_SEGURIDAD_MINUTOS";
        }

    }
}
