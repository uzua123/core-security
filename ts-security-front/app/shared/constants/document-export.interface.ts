export enum DOC_EXPORT_TYPE{
  PDF = "pdf",
  EXCEL = "excel",
  EXCEL_XLS = "excel_xls",
  EXCEL_XLSM = "excel_xlsm",
  NONE = ""
}

export enum DOC_ALLOWED_TYPE{
  PDF = ".pdf"
}

export enum IMG_ALLOWED_TYPE{
  IMG = ".png|.jpg|.jpeg",
  IMAGE = "image/jpeg,image/jpg,image/png"
}

export type DocumentExportType = DOC_EXPORT_TYPE;
export const DEFAULT_DOCUMENT_EXPORT_TYPE: DocumentExportType = DOC_EXPORT_TYPE.PDF;
