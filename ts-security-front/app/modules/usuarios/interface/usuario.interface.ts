export interface UsuarioPaginated {
    numeroFila: number;
    id: number;
    nombreCompleto: string;
    empresa: string;
    correo: string;
    usarMFA: boolean;
    mfaHabilitado: boolean;
    tipoMFA: string;
    estado: number;
    nombreEstado: string;
}

export interface UsuarioSave {
    id: number;
    empresaId: number;
    tipoDocumento: number;
    login: string;
    nombres: string;
    apellidoPaterno: string;
    apellidoMaterno: string;
    numeroDocumento: string;
    correo: string;
    usarMFA: boolean;
    mfaHabilitado: boolean;
    tipoMFA: number;
    estado: boolean;
}

export interface UsuarioPaginatedRequest {
    pageNumber: number;
    pageSize: number;
    sortField: string | null;
    sortOrder: number;
    textSearch: string | null;
}

export interface UsuarioById {
    id: number;
    empresaId: number;
    tipoDocumento: number;
    login: string;
    nombres: string;
    apellidoPaterno: string;
    apellidoMaterno: string;
    numeroDocumento: string;
    correo: string;
    usarMFA: boolean;
    mfaHabilitado: boolean;
    tipoMFA: number;
    estado: number;
}

export interface UsuarioCorreoBienvenidaRequest {
    usuarioId: number;
}

