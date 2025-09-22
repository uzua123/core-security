export interface EmpresaPaginatedRequest {
    pageNumber: number;
    pageSize: number;
    sortField: string | null;
    sortOrder: number;
    textSearch: string | null;
}

export interface EmpresaPaginated {
    numeroFila: number;
    id: number;
    razonSocial: string;
    estado: number;
    nombreEstado: string;
}

export interface EmpresaSave {
    id: number;
    razonSocial: string;
    estado: boolean;
}

export interface EmpresaById {
    id: number;
    codigo:string;
    razonSocial: string;
    estado: number;
}
