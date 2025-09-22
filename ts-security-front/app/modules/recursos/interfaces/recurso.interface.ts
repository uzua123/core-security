export interface RecursoPaginatedRequest {
    pageNumber: number;
    pageSize: number;
    sortField: string | null;
    sortOrder: number;
    textSearch: string | null;
}

export interface RecursoPaginated {
    numeroFila: number;
    id: number;
    nombre: string;
    tipo: string;
    aplicacion: string;
    recursoPadre: string;
    orden: number;
    estado: number;
    nombreEstado: string;
}

export interface RecursoSave {
    id: number;
    empresaId?: number;
    aplicacionId: number;
    recursoPadreId: number | null;
    nombre: string;
    descripcion: string | null;
    tipoRecurso: number;
    enlaceEnrutador: string | null;
    orden: number;
    estado: boolean;
}

export interface RecursoById {
    id: number;
    empresaId: number;
    aplicacionId: number;
    recursoPadreId: number | null;
    nombre: string;
    descripcion: string | null;
    tipoRecurso: number;
    enlaceEnrutador: string | null;
    orden: number;
    estado: number;
}

export interface RecursoTreeNodeRequest {
    empresaId: number;
    aplicacionId: number;
}

export interface RecursoTreeNode {
    empresaId:number;
    empresaNombre:string,
    aplicacionId:number;
    aplicacionNombre:string,
    recursoId: number;
    recursoPadreId: number | null;
}


export interface RecursoTreeNodeByAplicacion {
    key: string;
    label: string;
    data: RecursoTreeNodeResponse;
    icon: string;
    children: RecursoTreeNodeByAplicacion[];
}

export interface RecursoTreeNodeResponse
{
    accionId: number;
    recursoId: number;
}

