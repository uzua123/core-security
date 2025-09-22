export interface AplicacionPaginatedRequest {
    pageNumber: number;
    pageSize: number;
    sortField: string | null;
    sortOrder: number;
    textSearch: string | null;
}

export interface AplicacionPaginated {
    numeroFila: number;
    id: number;
    nombre: string;
    empresa: string;
    estado: number;
    nombreEstado: string;
}

export interface AplicacionSave {
    id: number;
    empresaId: number;
    nombre: string;
    descripcion: string;
    version: string;
    estado: boolean;
}

export interface AplicacionById {
    id: number;
    codigo:string;
    empresaId: number;
    nombre: string;
    descripcion: string;
    version: string;
    estado: number;
}