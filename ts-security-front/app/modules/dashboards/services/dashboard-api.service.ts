import _axios from '@/app/shared/configs/axios';
import { ResponseApi } from '@/app/shared/interfaces/common.interface';
import { DashboardResumen, PorcentajeUsoAplicacion, UsuariosActivosAnual } from '../interfaces/dashboard.interface';

export const DashboardApiService = {
    getResumen: async (): Promise<ResponseApi<DashboardResumen>> => {
        const response = await _axios.get<ResponseApi<DashboardResumen>>(`/api/dashboard/resumen`);
        return response.data;
    },
    getUsuariosActivosAnual: async (): Promise<ResponseApi<UsuariosActivosAnual>> => {
        const response = await _axios.get<ResponseApi<UsuariosActivosAnual>>(`/api/dashboard/usuarios-activos-por-mes`);
        return response.data;
    },
    getPorcentajeUsoAplicaciones: async (): Promise<ResponseApi<PorcentajeUsoAplicacion[]>> => {
        const response = await _axios.get<ResponseApi<PorcentajeUsoAplicacion[]>>(`/api/dashboard/porcentaje-uso-aplicaciones`);
        return response.data;
    }
};
