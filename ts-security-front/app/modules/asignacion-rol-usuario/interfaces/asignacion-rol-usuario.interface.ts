export interface AsignacionRolUsuarioPaginatedRequest {
    pageNumber: number;
    pageSize: number;
    sortField: string | null;
    sortOrder: number;
    textSearch: string | null;
}

export interface AsignacionRolUsuarioPaginated {
    numeroFila: number;
    id: number;
    idUsuario: number;
    usuario: string;
    idRol: number;
    rol: string;
    empresa: string;
    fechaAsignacion: string;
    fechaInicio: string;
    fechaExpiracion: string;
}

export interface AsignacionRolUsuarioSave {
    id: number;
    empresaId: number;
    rolId: number;
    usuarioId: number;
    fechaInicio: Date;
    fechaExpiracion: Date | null;
}

export interface RolUsuarioByIdRequest {
    rolId: number;
    usuarioId: number;
}

export interface AsignacionRolUsuarioById {
    id: number;
    idEmpresa: number;
    idAplicacion: number;
    idRol: number;
    idUsuario: number;
    fechaInicio: Date;
    fechaExpiracion: Date | null;
}

export interface RolUsuarioDeleteRequest {
    rolId: number;
    usuarioId: number;
}
