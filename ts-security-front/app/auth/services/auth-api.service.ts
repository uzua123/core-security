import _axios from '@/app/shared/configs/axios';
import { ResponseApi } from '@/app/shared/interfaces/common.interface';
import { LoginRequest, LoginResponse, RestablecerContraseniaRequest, SecurityMenuItem, SolicitarRecuperacionRequest } from '../interfaces/auth.interface';

export const AuthApiService = {
    login: async (usuario: LoginRequest): Promise<ResponseApi<LoginResponse>> => {
        const response = await _axios.post<ResponseApi<LoginResponse>>(`/api/security/login`, usuario);
        return response.data;
    },
    getMenuById: async (idRol: number): Promise<ResponseApi<SecurityMenuItem>> => {
        const response = await _axios.get<ResponseApi<SecurityMenuItem>>(`/api/security/menu/${idRol}`);
        return response.data;
    },
    getSolicitarRecuperacion: async (usuario: SolicitarRecuperacionRequest): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/security/solicitar-recuperacion`, usuario);
        return response.data;
    },
    getRestablecerContrasenia: async (usuario: RestablecerContraseniaRequest): Promise<ResponseApi<number>> => {
        const response = await _axios.post<ResponseApi<number>>(`/api/security/restablecer-contrasenia`, usuario);
        return response.data;
    },
    getAccionesByRecurso: async (codigoRecurso: string): Promise<ResponseApi<string[]>> => {
        const data = { codigoRecurso };
        const response = await _axios.post<ResponseApi<string[]>>(`/api/security/acciones-by-recurso`, data);
        return response.data;
    },
    logout: async (): Promise<ResponseApi<boolean>> => {
        const response = await _axios.post<ResponseApi<boolean>>(`/api/security/logout`, null);
        return response.data;
    },
};
