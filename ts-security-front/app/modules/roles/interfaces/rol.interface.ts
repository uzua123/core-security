export interface RolPaginatedRequest {
    pageNumber: number;
    pageSize: number;
    sortField: string | null;
    sortOrder: number;
    textSearch: string | null;
}

export interface RolPaginated {
    numeroFila: number;
    id: number;
    nombre: string;
    empresa: string;
    estado: number;
    nombreEstado: string;
}

export interface RolSave {
    id: number;
    empresaId: number;
    codigo: string;
    nombre: string;
    descripcion: string;
    estado: boolean;
}

export interface RolById {
    id: number;
    empresaId: number;
    codigo: string;
    nombre: string;
    descripcion: string;
    estado: number;
}








export interface RolTreeNodeResponse{
    key: string;
    label: string;
    data: string;
    icon: string;
    children: RolTreeNodeResponse[];
}

export interface RolTreeNodeRequest {
    empresaId: number;
}

export interface RolTreeNode {
    empresaId:number;
    empresaNombre:string,
    rolId:number,
    rolNombre:string;
}