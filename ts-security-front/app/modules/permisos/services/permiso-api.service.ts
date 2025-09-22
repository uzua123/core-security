import { ResponseApi } from "@/app/shared/interfaces/common.interface";
import { PermisoSave } from "../interfaces/permiso.interface";
import _axios from "@/app/shared/configs/axios";

export const PermisoApiService = {
    save: async (accion: PermisoSave): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/permiso`, accion);
        return response.data;
    },
    update: async (accion: PermisoSave): Promise<ResponseApi<number>> => {
        const response = await _axios.put<ResponseApi<number>>(`/api/permiso`, accion);
        return response.data;
    },
    getRolesByAccion: async (accionId: number): Promise<ResponseApi<number[]>> => {
        const response = await _axios.get<ResponseApi<number[]>>(`/api/permiso/roles-by-accion/${accionId}`);
        return response.data;
    },
};