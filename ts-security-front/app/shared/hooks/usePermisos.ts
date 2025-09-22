import { MenuContext } from '@/layout/context/menucontext';
import { useContext, useMemo } from 'react';
import { useSecurityAccionesByRecurso } from '@/app/auth/hooks/auth.hook';


/**
 * Hook para verificar si el usuario tiene un permiso de acción específico en una ruta.
 */
export const useTienePermisoAccion = (ruta: string, accion: string): boolean => {
    const { hasAction } = useContext(MenuContext);

    if (!hasAction) {
        return false;
    }

    return hasAction(ruta, accion);
};

/**
 * Hook para obtener todas las acciones disponibles para una ruta específica.
 */
export const useAccionesPorRuta = (ruta: string): string[] => {
    const { getActions } = useContext(MenuContext);

    if (!getActions) {
        console.warn('getActions no está disponible en el contexto');
        return [];
    }

    return getActions(ruta);
};

/**
 * Hook para obtener todos los permisos de una ruta específica
 */
export const usePermisos = (ruta: string) => {
    const acciones = useAccionesPorRuta(ruta);

    // return useMemo(() => ({
    //     puedeCrear: acciones.includes(ACCIONES.CREAR),
    //     puedeEditar: acciones.includes(ACCIONES.EDITAR),
    //     puedeEliminar: acciones.includes(ACCIONES.ELIMINAR),
    //     puedeBuscar: acciones.includes(ACCIONES.BUSCAR),
    //     puedeGuardarAsignados: acciones.includes(ACCIONES.GUARDAR_ASIGNADOS),
    //     puedeVerRestriccionAcceso: acciones.includes(ACCIONES.VER_RESTRICCION_ACCESO),
    //     puedeConsultar: acciones.includes(ACCIONES.CONSULTAR),
    //     puedeImportar: acciones.includes(ACCIONES.IMPORTAR),
    //     todasLasAcciones: acciones,
    //     tienePermiso: (accion: string) => acciones.includes(accion)
    // }), [acciones]);

    
    return useMemo(() => ({
        puedeCrear: true,
        puedeEditar: true,
        puedeEliminar: true,
        puedeBuscar: true,
        puedeGuardarAsignados: true,
        puedeVerRestriccionAcceso: true,
        puedeConsultar: true,
        puedeImportar: true,
        todasLasAcciones: acciones,
        tienePermiso: (accion: string) => acciones.includes(accion)
    }), [acciones]);
};

export const usePermisosAccionesPorRecurso = (codigoRecurso: string, enabled = true) => {
    const { data: acciones = [], isLoading } = useSecurityAccionesByRecurso(codigoRecurso, enabled);

    // const permisos = useMemo(() => ({
    //     puedeCrear: acciones.includes(ACCIONES.CREAR),
    //     puedeEditar: acciones.includes(ACCIONES.EDITAR),
    //     puedeEliminar: acciones.includes(ACCIONES.ELIMINAR),
    //     puedeBuscar: acciones.includes(ACCIONES.BUSCAR),
    //     puedeGuardarAsignados: acciones.includes(ACCIONES.GUARDAR_ASIGNADOS),
    //     puedeVerRestriccionAcceso: acciones.includes(ACCIONES.VER_RESTRICCION_ACCESO),
    //     puedeConsultar: acciones.includes(ACCIONES.CONSULTAR),
    //     puedeImportar: acciones.includes(ACCIONES.IMPORTAR),
    //     todasLasAcciones: acciones,
    //     tienePermiso: (accion: string) => acciones.includes(accion)
    // }), [acciones]);

    
    const permisos = useMemo(() => ({
        puedeCrear: true,
        puedeEditar: true,
        puedeEliminar: true,
        puedeBuscar: true,
        puedeGuardarAsignados: true,
        puedeVerRestriccionAcceso: true,
        puedeConsultar: true,
        puedeImportar: true,
        todasLasAcciones: acciones,
        tienePermiso: (accion: string) => acciones.includes(accion)
    }), [acciones]);

    return { ...permisos, isLoading };
};
