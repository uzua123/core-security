import _axios from '@/app/shared/configs/axios';
import { PaginatedList, ResponseApi, SelectOption } from '@/app/shared/interfaces/common.interface';
import { RolById, RolPaginated, RolPaginatedRequest, RolSave, RolTreeNodeResponse } from '../interfaces/rol.interface';

export const RolApiService = {
    getPaginated: async ({ pageNumber, pageSize, sortField, sortOrder, textSearch = '' }: RolPaginatedRequest): Promise<ResponseApi<PaginatedList<RolPaginated>>> => {
        const response = await _axios.get<ResponseApi<PaginatedList<RolPaginated>>>(`/api/rol/paginated`, {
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
    save: async (empresa: RolSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/rol`, empresa);
        return response.data;
    },
    update: async (empresa: RolSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/rol`, empresa);
        return response.data;
    },
    getById: async (id: number): Promise<ResponseApi<RolById>> => {
        const response = await _axios.get<ResponseApi<RolById>>(`/api/rol/${id}`);
        return response.data;
    },
    delete: async (id: number): Promise<ResponseApi<number>> => {
        const response = await _axios.delete<ResponseApi<number>>(`/api/rol/${id}`);
        return response.data;
    },
    getTreeNodeByEmpresa: async (idEmpresa: number): Promise<ResponseApi<RolTreeNodeResponse[]>> => {
        const response = await _axios.get<ResponseApi<RolTreeNodeResponse[]>>(`/api/rol/treenode-by-empresa/${idEmpresa}`);
        return response.data;
    },
    getAplicacionesAsignadasByRol: async (idRol: number): Promise<ResponseApi<SelectOption[]>> => {
        const response = await _axios.get<ResponseApi<SelectOption[]>>(`/api/rol/${idRol}/aplicaciones-asignadas`);
        return response.data;
    }
};
