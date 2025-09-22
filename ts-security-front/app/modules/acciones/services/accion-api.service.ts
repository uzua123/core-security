import _axios from "@/app/shared/configs/axios";
import { PaginatedList, ResponseApi } from "@/app/shared/interfaces/common.interface";
import { AccionById, AccionPaginated, AccionPaginatedRequest, AccionSave } from "../interfaces/accion.interface";

export const AccionApiService = {
    getPaginated: async ({ pageNumber, pageSize, sortField, sortOrder, textSearch = '' }: AccionPaginatedRequest): Promise<ResponseApi<PaginatedList<AccionPaginated>>> => {
        const response = await _axios.get<ResponseApi<PaginatedList<AccionPaginated>>>(`/api/accion/paginated`, {
            params: {
                PageNumber: pageNumber,
                PageSize: pageSize,
                SortField: sortField,
                SortOrder: sortOrder,
                TextSearch: textSearch
            }
        });
        return response.data;
    },
    save: async (accion: AccionSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/accion`, accion);
        return response.data;
    },
    update: async (accion: AccionSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/accion`, accion);
        return response.data;
    },
    getById: async (id: number): Promise<ResponseApi<AccionById>> => {
        const response = await _axios.get<ResponseApi<AccionById>>(`/api/accion/${id}`);
        return response.data;
    },
    delete: async (id: number): Promise<ResponseApi<number>> => {
        const response = await _axios.delete<ResponseApi<number>>(`/api/accion/${id}`);
        return response.data;
    }
};