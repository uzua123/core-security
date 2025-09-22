export interface AccionPaginatedRequest {
    pageNumber: number;
    pageSize: number;
    sortField: string | null;
    sortOrder: number;
    textSearch: string | null;
}

export interface AccionPaginated {
    numeroFila: number;
    id: number;
    tipoAccion:string;
    codigo: string;
    nombre: string;
    estado: number;
    nombreEstado: string;
}

export interface AccionTreeNodeRequest {
    empresaId: number;
    aplicacionId: number;
}

export interface AccionTreeNode {
    empresaId:number;
    empresaNombre:string,
    aplicacionId:number;
    aplicacionNombre:string,
    recursoId: number;
    accionId:number;
}

export interface AccionSave {
    id: number;
    recursoId?:number;
    codigo: string;
    nombre: string;
    tipoAccion:number;
    orden:number;
    estado: boolean;
}

export interface AccionById {
    id: number;
    tipoAccion:number;
    codigo: string;
    nombre: string;
    orden: number;
    estado: number;
}

export interface RecursoAccionTreeNodeByAplicacion {
    key: string;
    label: string;
    data: RecursoAccionTreeNodeResponse;
    icon: string;
    children: RecursoAccionTreeNodeByAplicacion[];
}

export interface RecursoAccionTreeNodeResponse
{
    accionId: number;
    recursoId: number;
}
