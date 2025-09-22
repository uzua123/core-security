import _axios from '@/app/shared/configs/axios';
import { PaginatedList, ResponseApi, SelectOption } from '@/app/shared/interfaces/common.interface';
import { RecursoById, RecursoPaginated, RecursoPaginatedRequest, RecursoSave, RecursoTreeNodeByAplicacion } from '../interfaces/recurso.interface';
import { RecursoAccionTreeNodeByAplicacion } from '../../acciones/interfaces/accion.interface';

export const RecursoApiService = {
    getPaginated: async ({ pageNumber, pageSize, sortField, sortOrder, textSearch = '' }: RecursoPaginatedRequest): Promise<ResponseApi<PaginatedList<RecursoPaginated>>> => {
        const response = await _axios.get<ResponseApi<PaginatedList<RecursoPaginated>>>(`/api/recurso/paginated`, {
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
    save: async (data: RecursoSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/recurso`, data);
        return response.data;
    },
    update: async (data: RecursoSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/recurso`, data);
        return response.data;
    },
    getById: async (id: number): Promise<ResponseApi<RecursoById>> => {
        const response = await _axios.get<ResponseApi<RecursoById>>(`/api/recurso/${id}`);
        return response.data;
    },
    delete: async (id: number): Promise<ResponseApi<number>> => {
        const response = await _axios.delete<ResponseApi<number>>(`/api/recurso/${id}`);
        return response.data;
    },
    getSelectByAplicacion: async (idAplicacion: number): Promise<ResponseApi<SelectOption[]>> => {
        const response = await _axios.get<ResponseApi<SelectOption[]>>(`/api/recurso/select-by-aplicacion/${idAplicacion}`);
        return response.data;
    },
    getRecursoTreeNodeByAplicacion: async (idAplicacion: number): Promise<ResponseApi<RecursoTreeNodeByAplicacion[]>> => {
        const response = await _axios.get<ResponseApi<RecursoTreeNodeByAplicacion[]>>(`/api/recurso/recurso-treenode-by-aplicacion/${idAplicacion}`);
        return response.data;
    },
    getRecursoAccionesTreeNodeByAplicacion: async (idAplicacion: number): Promise<ResponseApi<RecursoAccionTreeNodeByAplicacion[]>> => {
        const response = await _axios.get<ResponseApi<RecursoAccionTreeNodeByAplicacion[]>>(`/api/recurso/acciones-treenode-by-aplicacion/${idAplicacion}`);
        return response.data;
    },
};
