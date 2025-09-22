export interface MfaConfiguraResponse {
    cuenta: string;
    claveManual: string;
    qrBase64: string;
}

export interface MfaHabilitarRequest {
    codigo: string;
}

export interface MfaDeshabilitarRequest {
    codigo: string;
}

export interface MfaValidarRequest {
    codigo: string;
}

export interface MfaResponse {
    recoveryCodes?: string[];
}
