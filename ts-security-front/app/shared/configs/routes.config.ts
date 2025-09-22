export const MODULE_ROUTES = {
    AUTH: {
        LOGIN: '/auth/login'
    },
    INICIO: {
        DASHBOARD: '/'
    },
    CONFIG: {
        ACCIONES: '/configuracion/acciones',
        EMPRESAS: '/configuracion/empresas',
        APLICACIONES: '/configuracion/aplicaciones',
        RECURSOS: '/configuracion/recursos',
        ROLES: '/configuracion/roles',
        USUARIOS: '/configuracion/usuarios',
        USUARIOS_RESTRICC_ACCESOS:'/configuracion/usuarios/{id}/restriccion-accesos',
        ASIGNACION_ROL_USUARIO: '/configuracion/asignacion-rol-usuario',
        EXPORTAR_IMPORTAR: '/configuracion/exportar-importar',
        EXPORTAR_IMPORTAR_DETALLE_IMPORTAR: '/configuracion/exportar-importar/detalle-importar',
        EXPORTAR_IMPORTAR_DETALLE_EXPORTAR: '/configuracion/exportar-importar/detalle-exportar'
    },
    REPORTE: {},
    SERVER: {
        E_404: '404'
    }
} as const;
