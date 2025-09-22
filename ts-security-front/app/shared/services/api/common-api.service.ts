import _axios from '@/app/shared/configs/axios';
import { ResponseApi, SelectOption } from '@/app/shared/interfaces/common.interface';

export const CommonApiService = {
    getEmpresas: async (): Promise<ResponseApi<SelectOption[]>> => {
        const response = await _axios.get<ResponseApi<SelectOption[]>>(`/api/common/empresas`);
        return response.data;
    },
    getAplicacionesByEmpresa: async (idEmpresa:number): Promise<ResponseApi<SelectOption[]>> => {
        const response = await _axios.get<ResponseApi<SelectOption[]>>(`/api/common/aplicaciones-by-empresa/${idEmpresa}`);
        return response.data;
    },
    getRolesByEmpresa: async (idEmpresa:number): Promise<ResponseApi<SelectOption[]>> => {
        const response = await _axios.get<ResponseApi<SelectOption[]>>(`/api/common/roles-by-empresa/${idEmpresa}`);
        return response.data;
    },
    getUsuariosByEmpresa: async (idEmpresa:number): Promise<ResponseApi<SelectOption[]>> => {
        const response = await _axios.get<ResponseApi<SelectOption[]>>(`/api/common/usuarios-by-empresa/${idEmpresa}`);
        return response.data;
    },
};