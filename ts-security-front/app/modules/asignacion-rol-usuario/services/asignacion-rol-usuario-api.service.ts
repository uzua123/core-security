import _axios from '@/app/shared/configs/axios';
import { PaginatedResponse, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { AsignacionRolUsuarioById, AsignacionRolUsuarioPaginated, AsignacionRolUsuarioPaginatedRequest, AsignacionRolUsuarioSave } from '../interfaces/asignacion-rol-usuario.interface';

export const AsignacionRolUsuarioApiService = {
    getPaginated: async (params: AsignacionRolUsuarioPaginatedRequest): Promise<ResponseApi<PaginatedResponse<AsignacionRolUsuarioPaginated>>> => {
        const response = await _axios.get<ResponseApi<PaginatedResponse<AsignacionRolUsuarioPaginated>>>(`/api/usuario-rol/paginated`, {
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
    save: async (rolUsuario: AsignacionRolUsuarioSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/usuario-rol`, rolUsuario);
        return response.data;
    },
    update: async (rolUsuario: AsignacionRolUsuarioSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/usuario-rol`, rolUsuario);
        return response.data;
    },
    getById: async (id:number): Promise<ResponseApi<AsignacionRolUsuarioById>> => {
        const response = await _axios.get<ResponseApi<AsignacionRolUsuarioById>>(`/api/usuario-rol/${id}`);
        return response.data;
    },
    delete: async (id: number): Promise<ResponseApi<number>> => {
        const response = await _axios.delete<ResponseApi<number>>(`/api/usuario-rol/${id}`);
        return response.data;
    }
};