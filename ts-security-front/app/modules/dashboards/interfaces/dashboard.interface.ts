export interface DashboardResumen {
    totalEmpresas: number;
    totalAplicaciones: number;
    totalRoles: number;
    totalUsuarios: number;
}

export interface UsuariosActivosAnual {
    anio: number;
    meses: UsuariosActivosMes[];
}

export interface UsuariosActivosMes {
    mes: string;
    total: number;
}

export interface PorcentajeUsoAplicacion {
    nombreAplicacion: string;
    descripcion: string;
    porcentaje: number;
    totalUsuarios: number;
}
