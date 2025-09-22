import { DOC_EXPORT_TYPE } from '../../constants/document-export.interface';

export function downloadFile(type: DOC_EXPORT_TYPE, nombre: string, base64file: string): void {
    let mediaType = '';
    let extension = '';

    switch (type) {
        case DOC_EXPORT_TYPE.EXCEL:
            mediaType = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';
            extension = 'xlsx';
            break;
        case DOC_EXPORT_TYPE.EXCEL_XLS:
            mediaType = 'application/vnd.ms-excel';
            extension = 'xls';
            break;
        case DOC_EXPORT_TYPE.EXCEL_XLSM:
            mediaType = 'application/vnd.ms-excel';
            extension = 'xlsm';
            break;
        case DOC_EXPORT_TYPE.PDF:
            mediaType = 'application/pdf';
            extension = 'pdf';
            break;
        default:
            throw new Error('Tipo de archivo no soportado');
    }

    const fileUrl = `data:${mediaType};base64,${base64file}`;
    const link = document.createElement('a');
    link.href = fileUrl;
    link.download = `${nombre}.${extension}`;
    link.click();
}
