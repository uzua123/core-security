import _axios from '@/app/shared/configs/axios';
import { PaginatedResponse, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { AplicacionById, AplicacionPaginated, AplicacionPaginatedRequest, AplicacionSave } from '../interfaces/aplicacion.interface';

export const AplicacionApiService = {
    getPaginated: async (params: AplicacionPaginatedRequest): Promise<ResponseApi<PaginatedResponse<AplicacionPaginated>>> => {
        const response = await _axios.get<ResponseApi<PaginatedResponse<AplicacionPaginated>>>(`/api/aplicacion/paginated`, {
            params: {
                PageNumber: params.pageNumber,
                PageSize: params.pageSize,
                SortField: params.sortField,
                SortOrder: params.sortOrder,
                TextSearch: params.textSearch
            }
        });
        return response.data;
    },
    save: async (empresa: AplicacionSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/aplicacion`, empresa);
        return response.data;
    },
    update: async (empresa: AplicacionSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/aplicacion`, empresa);
        return response.data;
    },
    getById: async (id: number): Promise<ResponseApi<AplicacionById>> => {
        const response = await _axios.get<ResponseApi<AplicacionById>>(`/api/aplicacion/${id}`);
        return response.data;
    },
    delete: async (id: number): Promise<ResponseApi<number>> => {
        const response = await _axios.delete<ResponseApi<number>>(`/api/aplicacion/${id}`);
        return response.data;
    }
};
