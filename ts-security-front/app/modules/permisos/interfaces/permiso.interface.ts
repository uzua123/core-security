export interface PermisoRolPaginated {
    id: number;
    nombre: string;
}

export interface PermisoSave {
    id:number;
    accionId: number;
    roles: number[];
}

export interface PermisoTreeNode {
    empresaId:number;
    empresaNombre:string,
    aplicacionId:number;
    aplicacionNombre:string,
    recursoId: number;
    accionId:number;
}