import _axios from '@/app/shared/configs/axios';
import { PaginatedResponse, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { EmpresaById, EmpresaPaginated, EmpresaPaginatedRequest, EmpresaSave } from '../interfaces/empresa.interface';

export const EmpresaApiService = {
    getPaginated: async (params: EmpresaPaginatedRequest): Promise<ResponseApi<PaginatedResponse<EmpresaPaginated>>> => {
        const response = await _axios.get<ResponseApi<PaginatedResponse<EmpresaPaginated>>>(`/api/empresa/paginated`, {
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
    save: async (empresa: EmpresaSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/empresa`, empresa);
        return response.data;
    },
    update: async (empresa: EmpresaSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/empresa`, empresa);
        return response.data;
    },
    getById: async (id: number): Promise<ResponseApi<EmpresaById>> => {
        const response = await _axios.get<ResponseApi<EmpresaById>>(`/api/empresa/${id}`);
        return response.data;
    },
    delete: async (id: number): Promise<ResponseApi<number>> => {
        const response = await _axios.delete<ResponseApi<number>>(`/api/empresa/${id}`);
        return response.data;
    }
};
