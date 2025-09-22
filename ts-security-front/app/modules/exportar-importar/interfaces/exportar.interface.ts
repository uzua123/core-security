
export interface ExportarExcelRequest {
    empresaId: number;
    aplicacionId: number;
}

export interface ExportarExcelResponse {
    nombreArchivo: string;
    base64: string;
}
