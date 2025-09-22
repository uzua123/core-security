import _axios from "@/app/shared/configs/axios";
import { ResponseApi } from "@/app/shared/interfaces/common.interface";
import { MfaConfiguraResponse, MfaValidarRequest, MfaHabilitarRequest, MfaDeshabilitarRequest } from "../interfaces/mfa.interface";

export const MfaApiService = {
    getConfigurar: async (): Promise<ResponseApi<MfaConfiguraResponse>> => {
        const response = await _axios.get<ResponseApi<MfaConfiguraResponse>>(`/api/mfa/configurar`);
        return response.data;
    },
    Habilitar: async (data: MfaHabilitarRequest): Promise<ResponseApi<boolean>> => {
        const response = await _axios.post<ResponseApi<boolean>>(`/api/mfa/habilitar`, data);
        return response.data;
    },
    Deshabilitar: async (data: MfaDeshabilitarRequest): Promise<ResponseApi<boolean>> => {
        const response = await _axios.post<ResponseApi<boolean>>(`/api/mfa/deshabilitar`, data);
        return response.data;
    },
    Validar: async (data: MfaValidarRequest): Promise<ResponseApi<boolean>> => {
        const response = await _axios.post<ResponseApi<boolean>>(`/api/mfa/validar`, data);
        return response.data;
    },
};
