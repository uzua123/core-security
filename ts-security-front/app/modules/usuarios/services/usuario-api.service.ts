import _axios from '@/app/shared/configs/axios';
import { PaginatedList, ResponseApi } from '@/app/shared/interfaces/common.interface';
import { UsuarioById, UsuarioCorreoBienvenidaRequest, UsuarioPaginated, UsuarioPaginatedRequest, UsuarioSave } from '../interface/usuario.interface';

export const UsuarioApiService = {
    getPaginated: async ({ pageNumber, pageSize, sortField, sortOrder, textSearch = '' }: UsuarioPaginatedRequest): Promise<ResponseApi<PaginatedList<UsuarioPaginated>>> => {
        const response = await _axios.get<ResponseApi<PaginatedList<UsuarioPaginated>>>(`/api/usuario/paginated`, {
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
    save: async (usuario: UsuarioSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/usuario`, usuario);
        return response.data;
    },
    update: async (usuario: UsuarioSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/usuario`, usuario);
        return response.data;
    },
    getById: async (id: number): Promise<ResponseApi<UsuarioById>> => {
        const response = await _axios.get<ResponseApi<UsuarioById>>(`/api/usuario/${id}`);
        return response.data;
    },
    delete: async (id: number): Promise<ResponseApi<number>> => {
        const response = await _axios.delete<ResponseApi<number>>(`/api/usuario/${id}`);
        return response.data;
    },
    enviarCorreoBienvenida: async (correoBienvenida: UsuarioCorreoBienvenidaRequest): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/usuario/enviar-correo-bienvenida`, correoBienvenida);
        return response.data;
    },
};
