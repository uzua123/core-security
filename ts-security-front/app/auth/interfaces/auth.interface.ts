export interface LoginRequest {
    usuario: string;
    contrasenia: string;
    // claveDinamica:string;
}

export interface LoginResponse {
    id: number;
    rolId: number;
    nombreRol: string;
    nombreUsuario: string;
    nombreCompleto: string;
    usarMFA:boolean;
    mfaHabilitado:boolean;
    empresaId:number;
    nombreEmpresa:string;
    token: string;
    tipoToken?: string; // Opcional, por si se quiere usar el valor por defecto "Bearer"
    expira: Date;
}

export interface SecurityMenuItem {
    label: string;
    icon: string;
    to: string;
    url: string;
    target: string;
    badge: string;
    class: string;
    preventExact?: boolean;
    items: SecurityMenuItem[];
    actions: string[];
}

export interface SolicitarRecuperacionRequest {
    correo: string;
}

export interface RestablecerContraseniaRequest {
    correoUsuario: string;
    codigoReseteoContrasenia: string;
    contrasenia: string;
}