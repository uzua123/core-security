export interface RecursoImportExcelRequest {
    empresaId: number;
    aplicacionId: number;
    archivo?: File;
}

export interface RecursoImportExcel {
    codigo: string;
    tipo: string;
    nombre: string;
    descripcion: string;
    perteneceA: string;
    orden: string;
    eliminar: string;
    resultado: string;
    mensaje: string;
}

export interface RecursoImportExcelPaginated {
    nombreArchivo: string;
    base64: string;
    totalRegistro: number;
    totalCorrectos: number;
    totalConErrores: number;
    items: RecursoImportExcel[];
}

export interface RecursoExcelResponse {
  nombreArchivo: string;
  hojas: RecursoExcelHoja[];
}

export interface RecursoExcelHoja {
  nombreHoja: string;
  base64: string;
  totalRegistro: number;
  totalCorrectos: number;
  totalConErrores: number;
  etapa:string;
}