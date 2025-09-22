
import _axios from '@/app/shared/configs/axios';
import { PaginatedList, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { RestriccionAccesoById, RestriccionAccesoPaginated, RestriccionAccesoRequest, RestriccionAccesoSave } from '../interface/restriccion-acceso.interface';

export const UsuarioRestriccionAccesoApiService = {
    getPaginated: async ({ pageNumber, pageSize, sortField, sortOrder, textSearch = '',usuarioId }: RestriccionAccesoRequest): Promise<ResponseApi<PaginatedList<RestriccionAccesoPaginated>>> => {
        const response = await _axios.get<ResponseApi<PaginatedList<RestriccionAccesoPaginated>>>(`/api/restriccion-acceso/paginated`, {
            params: {
                PageNumber: pageNumber,
                PageSize: pageSize,
                SortField: sortField,
                SortOrder: sortOrder,
                TextSearch: textSearch,
                UsuarioId: usuarioId
            }
        });
        return response.data;
    },
    save: async (restriccionAcceso: RestriccionAccesoSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/restriccion-acceso`, restriccionAcceso);
        return response.data;
    },
    update: async (restriccionAcceso: RestriccionAccesoSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/restriccion-acceso`, restriccionAcceso);
        return response.data;
    },
    getById: async (id: number): Promise<ResponseApi<RestriccionAccesoById>> => {
        const response = await _axios.get<ResponseApi<RestriccionAccesoById>>(`/api/restriccion-acceso/${id}`);
        return response.data;
    },
    delete: async (id: number): Promise<ResponseApi<number>> => {
        const response = await _axios.delete<ResponseApi<number>>(`/api/restriccion-acceso/${id}`);
        return response.data;
    }
};
