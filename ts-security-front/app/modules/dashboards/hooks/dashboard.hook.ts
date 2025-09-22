import { useQuery } from '@tanstack/react-query';
import { DashboardApiService } from '../services/dashboard-api.service';

export const useDashboardResumen = (enabled = false) => {
    return useQuery({
        queryKey: ['keyDashResumen'],
        queryFn: () => DashboardApiService.getResumen(),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

export const useDashboardUsuariosActivosAnual = (enabled = false) => {
    return useQuery({
        queryKey: ['keyDashUsuariosActivosPorMes'],
        queryFn: () => DashboardApiService.getUsuariosActivosAnual(),
        staleTime: 0,
        retry: 1,
        enabled
    });
};



export const useDashboardPorcentajeUsoAplicaciones = (enabled = false) => {
    return useQuery({
        queryKey: ['keyPorcentajeUsoAplicaciones'],
        queryFn: () => DashboardApiService.getPorcentajeUsoAplicaciones(),
        staleTime: 0,
        retry: 1,
        enabled
    });
};

