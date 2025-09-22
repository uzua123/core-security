export interface RestriccionAccesoRequest {
    pageNumber: number;
    pageSize: number;
    sortField: string | null;
    sortOrder: number;
    textSearch: string | null;
    usuarioId: number;
}

export interface RestriccionAccesoPaginated {
    numeroFila: number;
    id: number;
    tipoMotivo: string;
    fechaInicio: string;
    fechaFin: string;
    estado: number;
    nombreEstado: string;
}

export interface RestriccionAccesoSave {
    id: number;
    usuarioId:number;
    tipoMotivoId: number;
    fechaInicio: Date;
    fechaFin: Date;
}

export interface RestriccionAccesoById {
    id: number;
    usuarioId:number;
    tipoMotivoId: number;
    fechaInicio: Date;
    fechaFin: Date;
}

