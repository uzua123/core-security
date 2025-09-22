import _axios from '@/app/shared/configs/axios';
import { ResponseApi } from '@/app/shared/interfaces/common.interface';
import { RecursoExcelResponse } from '../interfaces/importar.interface';
import { ExportarExcelResponse } from '../interfaces/exportar.interface';

export const ExportarImportarApiService = {
    importExcel: async (data: FormData): Promise<ResponseApi<RecursoExcelResponse>> => {
        const response = await _axios.post<ResponseApi<RecursoExcelResponse>>('/api/exportar-importar/importar-excel', data, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        });
        return response.data;
    },
    exportExcel: async (data: FormData): Promise<ResponseApi<ExportarExcelResponse>> => {
        const response = await _axios.post<ResponseApi<ExportarExcelResponse>>('/api/exportar-importar/exportar-excel', data, {
            headers: {
                'Content-Type': 'multipart/form-data'
            }
        });
        return response.data;
    }
};
